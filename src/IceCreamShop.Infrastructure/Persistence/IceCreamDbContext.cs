using IceCreamShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace IceCreamShop.Infrastructure.Persistence;

/// <summary>
/// Contexto de Entity Framework. Traduce el modelo de dominio a tablas.
/// Las clases abstractas se guardan con discriminador (herencia TPH).
/// </summary>
public class IceCreamDbContext : DbContext
{
    public IceCreamDbContext(DbContextOptions<IceCreamDbContext> options) : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<Employee> Employees => Set<Employee>();

    public DbSet<Flavor> Flavors => Set<Flavor>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<Sale> Sales => Set<Sale>();

    public DbSet<SaleItem> SaleItems => Set<SaleItem>();

    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ---------- Personas (Customer y Employee) ----------
        modelBuilder.Entity<Person>(entity =>
        {
            entity.ToTable("People");
            entity.HasKey(person => person.Id);
            entity.Property(person => person.FirstName).HasMaxLength(60).IsRequired();
            entity.Property(person => person.LastName).HasMaxLength(60).IsRequired();
            entity.Property(person => person.Code).HasMaxLength(20).IsRequired();
            entity.Property(person => person.Phone).HasMaxLength(20);
            entity.Property(person => person.Email).HasMaxLength(120);
            entity.HasIndex(person => person.Code).IsUnique();

            // Herencia: una sola tabla con columna discriminadora.
            entity.HasDiscriminator<string>("PersonType")
                .HasValue<Customer>("Customer")
                .HasValue<Employee>("Employee");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.Property(customer => customer.CustomerType).HasConversion<string>().HasMaxLength(20);
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.Property(employee => employee.Username).HasMaxLength(40).IsRequired();
            entity.Property(employee => employee.PasswordHash).HasMaxLength(200).IsRequired();
            entity.Property(employee => employee.Position).HasConversion<string>().HasMaxLength(20);
            entity.HasIndex(employee => employee.Username).IsUnique();
        });

        // ---------- Sabores ----------
        modelBuilder.Entity<Flavor>(entity =>
        {
            entity.ToTable("Flavors");
            entity.Property(flavor => flavor.Name).HasMaxLength(60).IsRequired();
            entity.Property(flavor => flavor.Category).HasConversion<string>().HasMaxLength(20);
            entity.Property(flavor => flavor.ExtraCost).HasPrecision(18, 2);
            entity.HasIndex(flavor => flavor.Name).IsUnique();
        });

        // ---------- Productos (IceCreamProduct y Beverage) ----------
        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Products");
            entity.Property(product => product.Code).HasMaxLength(20).IsRequired();
            entity.Property(product => product.Name).HasMaxLength(80).IsRequired();
            entity.Property(product => product.BasePrice).HasPrecision(18, 2);
            entity.HasIndex(product => product.Code).IsUnique();

            entity.HasDiscriminator<string>("ProductType")
                .HasValue<IceCreamProduct>("IceCream")
                .HasValue<Beverage>("Beverage");
        });

        modelBuilder.Entity<IceCreamProduct>(entity =>
        {
            entity.Property(iceCream => iceCream.Presentation).HasConversion<string>().HasMaxLength(20);
            entity.HasOne(iceCream => iceCream.Flavor)
                .WithMany()
                .HasForeignKey(iceCream => iceCream.FlavorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ---------- Ventas ----------
        modelBuilder.Entity<Sale>(entity =>
        {
            entity.ToTable("Sales");
            entity.Property(sale => sale.Number).HasMaxLength(40).IsRequired();
            entity.Property(sale => sale.Status).HasConversion<string>().HasMaxLength(20);
            entity.Property(sale => sale.Subtotal).HasPrecision(18, 2);
            entity.Property(sale => sale.DiscountRate).HasPrecision(5, 4);
            entity.Property(sale => sale.DiscountAmount).HasPrecision(18, 2);
            entity.Property(sale => sale.Tax).HasPrecision(18, 2);
            entity.Property(sale => sale.Total).HasPrecision(18, 2);

            // Indice para los reportes por fecha.
            entity.HasIndex(sale => sale.SaleDate);

            entity.HasMany(sale => sale.Items)
                .WithOne()
                .HasForeignKey(item => item.SaleId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(sale => sale.Customer)
                .WithMany()
                .HasForeignKey(sale => sale.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(sale => sale.Employee)
                .WithMany()
                .HasForeignKey(sale => sale.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Un pago por venta.
            entity.HasOne(sale => sale.Payment)
                .WithOne()
                .HasForeignKey<Payment>(payment => payment.SaleId);
        });

        modelBuilder.Entity<SaleItem>(entity =>
        {
            entity.ToTable("SaleItems");
            entity.Property(item => item.ProductName).HasMaxLength(80).IsRequired();
            entity.Property(item => item.UnitPrice).HasPrecision(18, 2);

            entity.HasOne(item => item.Product)
                .WithMany()
                .HasForeignKey(item => item.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(item => item.SaleId);
        });

        // ---------- Pagos (CashPayment y CardPayment) ----------
        modelBuilder.Entity<Payment>(entity =>
        {
            entity.ToTable("Payments");
            entity.Property(payment => payment.Amount).HasPrecision(18, 2);

            entity.HasDiscriminator<string>("PaymentType")
                .HasValue<CashPayment>("Cash")
                .HasValue<CardPayment>("Card");
        });

        modelBuilder.Entity<CashPayment>(entity =>
        {
            entity.Property(payment => payment.ReceivedAmount).HasPrecision(18, 2);
        });

        modelBuilder.Entity<CardPayment>(entity =>
        {
            entity.Property(payment => payment.Last4).HasMaxLength(4);
            entity.Property(payment => payment.AuthorizationCode).HasMaxLength(30);
        });
    }
}
