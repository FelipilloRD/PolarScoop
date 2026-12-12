using IceCreamShop.Domain.Exceptions;

namespace IceCreamShop.Domain.Entities;

/// <summary>
/// Linea de una venta: producto, cantidad y precio congelado al momento de vender.
/// </summary>
public class SaleItem : Common.Entity
{
    // EF necesita el constructor vacio.
    protected SaleItem()
    {
    }

    public SaleItem(int productId, string productName, int quantity, decimal unitPrice)
    {
        if (quantity <= 0)
        {
            throw new ValidationException("La cantidad de la linea debe ser mayor que cero.");
        }

        if (unitPrice < 0)
        {
            throw new ValidationException("El precio de la linea no puede ser negativo.");
        }

        ProductId = productId;
        ProductName = productName;
        Quantity = quantity;
        UnitPrice = Math.Round(unitPrice, 2);
    }

    public int SaleId { get; private set; }

    public int ProductId { get; private set; }

    public Product? Product { get; private set; }

    // Se guarda el nombre como foto del momento: si el producto cambia de nombre, la factura no.
    public string ProductName { get; private set; } = string.Empty;

    public int Quantity { get; private set; }

    public decimal UnitPrice { get; private set; }

    public decimal LineTotal => Math.Round(Quantity * UnitPrice, 2);
}
