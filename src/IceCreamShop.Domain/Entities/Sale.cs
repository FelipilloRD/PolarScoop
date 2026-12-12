using IceCreamShop.Domain.Abstractions;
using IceCreamShop.Domain.Enums;
using IceCreamShop.Domain.Exceptions;

namespace IceCreamShop.Domain.Entities;

/// <summary>
/// Venta de la heladeria. Arma el carrito, aplica descuento, calcula ITBIS y cobra.
/// Los totales se guardan calculados para que los reportes no tengan que sumar lineas.
/// </summary>
public class Sale : Common.Entity
{
    // Tarifa de ITBIS aplicada al subtotal con descuento.
    public const decimal TaxRate = 0.18m;

    private readonly List<SaleItem> _items = new();

    // EF necesita el constructor vacio.
    protected Sale()
    {
    }

    // Sobrecarga 1: venta anonima, sin cliente registrado.
    public Sale(int employeeId)
    {
        EmployeeId = employeeId;
        SaleDate = DateTime.Now;
        Status = SaleStatus.Open;
        Number = $"TMP-{SaleDate:HHmmssfff}";
    }

    // Sobrecarga 2: venta con cliente identificado.
    public Sale(int employeeId, int customerId)
        : this(employeeId)
    {
        CustomerId = customerId;
    }

    public string Number { get; private set; } = string.Empty;

    public DateTime SaleDate { get; private set; }

    public SaleStatus Status { get; private set; }

    public decimal DiscountRate { get; private set; }

    public decimal Subtotal { get; private set; }

    public decimal DiscountAmount { get; private set; }

    public decimal Tax { get; private set; }

    public decimal Total { get; private set; }

    public int? CustomerId { get; private set; }

    public Customer? Customer { get; private set; }

    public int EmployeeId { get; private set; }

    public Employee? Employee { get; private set; }

    public Payment? Payment { get; private set; }

    public IReadOnlyCollection<SaleItem> Items => _items;

    // Sobrecarga 1: subtotal bruto de las lineas.
    public decimal CalculateSubtotal()
    {
        return CalculateSubtotal(false);
    }

    // Sobrecarga 2: subtotal con o sin descuento aplicado.
    public decimal CalculateSubtotal(bool afterDiscount)
    {
        var gross = Math.Round(_items.Sum(item => item.LineTotal), 2);

        return afterDiscount ? Math.Round(gross - Math.Round(gross * DiscountRate, 2), 2) : gross;
    }

    // Sobrecarga 1: agrega un producto con su precio de catalogo.
    public void AddItem(Product product, int quantity)
    {
        AddItem(product, quantity, product.UnitPrice);
    }

    // Sobrecarga 2: agrega un producto con precio manual (promocion o ajuste en caja).
    public void AddItem(Product product, int quantity, decimal unitPrice)
    {
        EnsureOpen();

        if (!product.IsActive)
        {
            throw new BusinessRuleException($"El producto '{product.Name}' esta inactivo.");
        }

        if (quantity > product.Stock)
        {
            throw new BusinessRuleException($"Solo quedan {product.Stock} unidades de '{product.Name}'.");
        }

        _items.Add(new SaleItem(product.Id, product.Name, quantity, unitPrice));
        Recalculate();
    }

    public void RemoveItem(int productId)
    {
        EnsureOpen();

        var item = _items.FirstOrDefault(line => line.ProductId == productId)
            ?? throw new NotFoundException("la linea del producto", productId);

        _items.Remove(item);
        Recalculate();
    }

    // Sobrecarga 1: aplica el descuento que trae el perfil.
    public void ApplyDiscount(IDiscountable profile)
    {
        ApplyDiscount(profile.DiscountRate);
    }

    // Sobrecarga 2: aplica un descuento manual entre 0 y 100 por ciento.
    public void ApplyDiscount(decimal rate)
    {
        if (rate < 0m || rate > 1m)
        {
            throw new ValidationException("El descuento debe estar entre 0 y 1.");
        }

        DiscountRate = rate;
        Recalculate();
    }

    public void SetNumber(string number)
    {
        Number = string.IsNullOrWhiteSpace(number) ? Number : number;
    }

    // Devuelve el total vigente sin cobrar: la caja lo usa para mostrar el monto a pagar.
    public decimal QuoteTotal()
    {
        Recalculate();

        return Total;
    }

    // Cobra la venta y valida que el pago cubra el total.
    public void Pay(Payment payment)
    {
        EnsureOpen();

        if (_items.Count == 0)
        {
            throw new BusinessRuleException("No se puede cobrar una venta sin productos.");
        }

        Recalculate();

        if (payment.Amount < Total)
        {
            throw new BusinessRuleException(
                $"El pago de RD$ {payment.Amount:N2} no cubre el total de RD$ {Total:N2}.");
        }

        payment.AttachToSale(Id);
        Payment = payment;
        Status = SaleStatus.Paid;

        // El cliente suma puntos solo cuando la venta queda pagada.
        Customer?.AccumulatePoints(Total);
    }

    public void Cancel()
    {
        if (Status == SaleStatus.Paid)
        {
            throw new BusinessRuleException("Una venta pagada no se cancela automaticamente.");
        }

        Status = SaleStatus.Cancelled;
    }

    // Recalcula y congela los totales cada vez que el carrito cambia.
    private void Recalculate()
    {
        Subtotal = Math.Round(_items.Sum(item => item.LineTotal), 2);
        DiscountAmount = Math.Round(Subtotal * DiscountRate, 2);
        Tax = Math.Round((Subtotal - DiscountAmount) * TaxRate, 2);
        Total = Math.Round(Subtotal - DiscountAmount + Tax, 2);
    }

    private void EnsureOpen()
    {
        if (Status != SaleStatus.Open)
        {
            throw new BusinessRuleException($"La venta esta en estado {Status} y ya no admite cambios.");
        }
    }
}
