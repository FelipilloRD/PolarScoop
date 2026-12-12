using IceCreamShop.Application.Abstractions;
using IceCreamShop.Application.Dtos;
using IceCreamShop.Application.Mapping;
using IceCreamShop.Domain.Entities;
using IceCreamShop.Domain.Enums;
using IceCreamShop.Domain.Exceptions;

namespace IceCreamShop.Application.Services;

/// <summary>
/// Servicio de ventas: valida stock, arma la venta, cobra y descuenta inventario.
/// El servidor recalcula todo; el cliente solo manda productos y cantidades.
/// </summary>
public sealed class SaleService
{
    private readonly ISaleRepository _sales;
    private readonly IProductRepository _products;
    private readonly ICustomerRepository _customers;
    private readonly IEmployeeRepository _employees;

    public SaleService(
        ISaleRepository sales,
        IProductRepository products,
        ICustomerRepository customers,
        IEmployeeRepository employees)
    {
        _sales = sales;
        _products = products;
        _customers = customers;
        _employees = employees;
    }

    public async Task<SaleDto> RegisterSaleAsync(CreateSaleRequest request)
    {
        if (request.Lines is null || request.Lines.Count == 0)
        {
            throw new ValidationException("La venta debe tener al menos un producto.");
        }

        var employee = await _employees.GetByIdAsync(request.EmployeeId)
            ?? throw new NotFoundException("el empleado", request.EmployeeId);

        Customer? customer = null;
        if (request.CustomerId is > 0)
        {
            customer = await _customers.GetByIdAsync(request.CustomerId.Value)
                ?? throw new NotFoundException("el cliente", request.CustomerId.Value);
        }

        // Se elige la sobrecarga del constructor segun haya cliente o no.
        var sale = customer is null ? new Sale(employee.Id) : new Sale(employee.Id, customer.Id);

        // Descuento automatico por perfil; el manual solo entra si viene mayor que cero.
        if (customer is not null)
        {
            sale.ApplyDiscount(customer);
        }

        if (request.ManualDiscountRate > 0m)
        {
            sale.ApplyDiscount(request.ManualDiscountRate);
        }

        // Se cargan los productos una sola vez y se guardan para descontar despues.
        var stockToDiscount = new Dictionary<int, int>();

        foreach (var line in request.Lines)
        {
            var product = await _products.GetByIdAsync(line.ProductId)
                ?? throw new NotFoundException("el producto", line.ProductId);

            sale.AddItem(product, line.Quantity);
            stockToDiscount[product.Id] = stockToDiscount.GetValueOrDefault(product.Id) + line.Quantity;
        }

        var payment = BuildPayment(request, sale.Total);
        sale.Pay(payment);

        // El inventario baja solo cuando el pago ya fue validado.
        foreach (var entry in stockToDiscount)
        {
            var product = await _products.GetByIdAsync(entry.Key)
                ?? throw new NotFoundException("el producto", entry.Key);

            product.DecreaseStock(entry.Value);
            await _products.UpdateAsync(product);
        }

        sale.SetNumber($"T-{DateTime.Now:yyyyMMddHHmmss}-{Random.Shared.Next(1000, 9999)}");

        await _sales.AddAsync(sale);
        await _sales.SaveAsync();

        var saved = await _sales.GetByIdAsync(sale.Id) ?? sale;

        return saved.ToDto();
    }

    // Sobrecarga 1: ventas del dia de hoy.
    public Task<List<SaleDto>> GetSalesAsync()
    {
        return GetSalesAsync(DateTime.Today);
    }

    // Sobrecarga 2: ventas de una fecha concreta.
    public async Task<List<SaleDto>> GetSalesAsync(DateTime date)
    {
        var sales = await _sales.GetByDateAsync(date);

        return sales.Select(sale => sale.ToDto()).ToList();
    }

    public async Task<SaleDto> GetSaleAsync(int id)
    {
        var sale = await _sales.GetByIdAsync(id) ?? throw new NotFoundException("la venta", id);

        return sale.ToDto();
    }

    // Traduce la forma de pago que manda el cliente a la clase de dominio correcta.
    private static Payment BuildPayment(CreateSaleRequest request, decimal total)
    {
        return Enum.TryParse<PaymentMethodType>(request.PaymentMethod, true, out var method) && method == PaymentMethodType.Card
            ? new CardPayment(total, request.CardLast4 ?? string.Empty)
            : new CashPayment(total, request.AmountReceived <= 0m ? total : request.AmountReceived);
    }
}
