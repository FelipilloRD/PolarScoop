using IceCreamShop.Application.Security;
using IceCreamShop.Domain.Entities;
using IceCreamShop.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace IceCreamShop.Infrastructure.Persistence;

/// <summary>
/// Crea la base de datos y carga los datos iniciales la primera vez que arranca el servidor.
/// </summary>
public sealed class DatabaseInitializer
{
    private readonly IceCreamDbContext _context;

    public DatabaseInitializer(IceCreamDbContext context)
    {
        _context = context;
    }

    public async Task InitializeAsync()
    {
        // EnsureCreated crea el esquema si no existe; no borra nada si ya existe.
        await _context.Database.EnsureCreatedAsync();

        if (await _context.Flavors.AnyAsync() && await _context.Products.AnyAsync())
        {
            return;
        }

        // Todo el sembrado va en una transaccion: o queda completo o no queda nada.
        // La estrategia de reintento de SQL Server envuelve la transaccion completa.
        var strategy = _context.Database.CreateExecutionStrategy();

        await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            await SeedFlavorsAsync();
            await SeedProductsAsync();
            await SeedPeopleAsync();
            await SeedSalesAsync();

            await transaction.CommitAsync();
        });
    }

    private async Task SeedFlavorsAsync()
    {
        var flavors = new[]
        {
            new Flavor("Vanilla", FlavorCategory.Cream, 120, 0m),
            new Flavor("Chocolate", FlavorCategory.Cream, 110, 0m),
            new Flavor("Strawberry", FlavorCategory.Fruit, 90, 0m),
            new Flavor("Mango", FlavorCategory.Fruit, 80, 10m),
            new Flavor("Passion Fruit", FlavorCategory.Fruit, 70, 10m),
            new Flavor("Cookies & Cream", FlavorCategory.Special, 60, 20m),
            new Flavor("Pistachio", FlavorCategory.Special, 40, 35m),
            new Flavor("Salted Caramel", FlavorCategory.Special, 8, 25m)
        };

        await _context.Flavors.AddRangeAsync(flavors);
        await _context.SaveChangesAsync();
    }

    private async Task SeedProductsAsync()
    {
        var flavors = await _context.Flavors.ToListAsync();
        var vanilla = flavors.First(flavor => flavor.Name == "Vanilla");
        var chocolate = flavors.First(flavor => flavor.Name == "Chocolate");
        var strawberry = flavors.First(flavor => flavor.Name == "Strawberry");
        var cookies = flavors.First(flavor => flavor.Name == "Cookies & Cream");

        var products = new List<Product>
        {
            new IceCreamProduct("HEL-001", "Vanilla Cup", 90m, 50, 2, Presentation.Cup, vanilla.Id),
            new IceCreamProduct("HEL-002", "Chocolate Cone", 100m, 40, 2, Presentation.Cone, chocolate.Id),
            new IceCreamProduct("HEL-003", "Strawberry Waffle", 130m, 30, 3, Presentation.Waffle, strawberry.Id),
            new IceCreamProduct("HEL-004", "Cookies Cream Cup", 140m, 25, 3, Presentation.Cup, cookies.Id),
            new Beverage("BEB-001", "Bottled Water", 45m, 60, "Agua Planeta", 500),
            new Beverage("BEB-002", "Cola", 70m, 45, "Coca-Cola", 355),
            new Beverage("BEB-003", "Orange Juice", 85m, 20, "Tropicana", 400)
        };

        await _context.Products.AddRangeAsync(products);
        await _context.SaveChangesAsync();
    }

    private async Task SeedPeopleAsync()
    {
        // Codigos internos: EMP-001 para empleados, CLI-0001 para clientes. Sin cedulas.
        var manager = new Employee(
            "Luis",
            "Del Rosario",
            "EMP-001",
            "809-555-0101",
            "admin@heladeria.do",
            "admin",
            EmployeePosition.Manager,
            "Morning");
        manager.SetPasswordHash(PasswordHasher.Hash("admin123"));

        var cashier = new Employee(
            "Ana",
            "Martinez",
            "EMP-002",
            "809-555-0102",
            "cajero@heladeria.do",
            "cajero",
            EmployeePosition.Cashier,
            "Afternoon");
        cashier.SetPasswordHash(PasswordHasher.Hash("cajero123"));

        var customers = new List<Customer>
        {
            new Customer("Juan", "Perez", "CLI-0001", "809-555-1111", "juan@mail.com"),
            new Customer("Maria", "Lopez", "CLI-0002", "829-555-2222", "maria@mail.com", CustomerType.Frequent, 35),
            new Customer("Carlos", "Santana", "CLI-0003", "849-555-3333", "carlos@mail.com", CustomerType.Vip, 120),
            new Customer("Pedro", "Martinez", "CLI-0004", "809-123-4567", "pedro@mail.com")
        };

        await _context.Employees.AddRangeAsync(manager, cashier);
        await _context.Customers.AddRangeAsync(customers);
        await _context.SaveChangesAsync();
    }

    private async Task SeedSalesAsync()
    {
        var employee = await _context.Employees.FirstAsync(record => record.Username == "cajero");
        var vipCustomer = await _context.Customers.FirstAsync(record => record.Code == "CLI-0003");
        var products = await _context.Products
            .Include(product => (product as IceCreamProduct)!.Flavor)
            .ToListAsync();

        var vanillaCup = products.First(product => product.Code == "HEL-001");
        var cola = products.First(product => product.Code == "BEB-002");
        var cookiesCup = products.First(product => product.Code == "HEL-004");

        // Venta 1: cliente VIP con descuento.
        var firstSale = new Sale(employee.Id, vipCustomer.Id);
        firstSale.ApplyDiscount(vipCustomer);
        firstSale.AddItem(cookiesCup, 2);
        firstSale.AddItem(cola, 1);
        firstSale.Pay(new CashPayment(firstSale.QuoteTotal(), 1000m));
        firstSale.SetNumber("T-SEED-0001");

        // Venta 2: cliente anonimo.
        var secondSale = new Sale(employee.Id);
        secondSale.AddItem(vanillaCup, 1);
        secondSale.Pay(new CashPayment(secondSale.QuoteTotal(), 200m));
        secondSale.SetNumber("T-SEED-0002");

        // Venta 3: pago con tarjeta.
        var thirdSale = new Sale(employee.Id);
        thirdSale.AddItem(vanillaCup, 3);
        thirdSale.AddItem(cola, 2);
        thirdSale.Pay(new CardPayment(thirdSale.QuoteTotal(), "4242"));
        thirdSale.SetNumber("T-SEED-0003");

        await _context.Sales.AddRangeAsync(firstSale, secondSale, thirdSale);

        // El inventario inicial se descuenta igual que en una venta real.
        cookiesCup.DecreaseStock(2);
        cola.DecreaseStock(3);
        vanillaCup.DecreaseStock(4);

        await _context.SaveChangesAsync();
    }
}
