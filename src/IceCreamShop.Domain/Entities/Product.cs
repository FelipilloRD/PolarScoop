using IceCreamShop.Domain.Exceptions;

namespace IceCreamShop.Domain.Entities;

/// <summary>
/// Clase abstracta de todo producto vendible.
/// Guarda precio base, existencia y obliga a cada producto a calcular su precio final.
/// </summary>
public abstract class Product : Common.Entity
{
    // EF necesita el constructor vacio.
    protected Product()
    {
    }

    protected Product(string code, string name, decimal basePrice, int stock)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ValidationException("El codigo del producto es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ValidationException("El nombre del producto es obligatorio.");
        }

        if (basePrice < 0)
        {
            throw new ValidationException("El precio base no puede ser negativo.");
        }

        if (stock < 0)
        {
            throw new ValidationException("La existencia no puede ser negativa.");
        }

        Code = code.Trim().ToUpperInvariant();
        Name = name.Trim();
        BasePrice = basePrice;
        Stock = stock;
        IsActive = true;
    }

    public string Code { get; protected set; } = string.Empty;

    public string Name { get; protected set; } = string.Empty;

    public decimal BasePrice { get; protected set; }

    public int Stock { get; private set; }

    public bool IsActive { get; private set; }

    // Cada producto concreto define su tipo y su precio de venta.
    public abstract string ProductKind { get; }

    public abstract decimal UnitPrice { get; }

    // Sobrecarga 1: total de la linea sin descuento.
    public decimal CalculateLineTotal(int quantity)
    {
        return CalculateLineTotal(quantity, 0m);
    }

    // Sobrecarga 2: total de la linea con descuento porcentual.
    public decimal CalculateLineTotal(int quantity, decimal discountRate)
    {
        if (quantity <= 0)
        {
            throw new ValidationException("La cantidad debe ser mayor que cero.");
        }

        var gross = quantity * UnitPrice;
        var discount = gross * discountRate;

        return Math.Round(gross - discount, 2);
    }

    public virtual void DecreaseStock(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ValidationException("La cantidad debe ser mayor que cero.");
        }

        if (quantity > Stock)
        {
            throw new BusinessRuleException($"Existencia insuficiente de '{Name}': quedan {Stock} unidades.");
        }

        Stock -= quantity;
    }

    public void Restock(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ValidationException("La cantidad a reponer debe ser mayor que cero.");
        }

        Stock += quantity;
    }

    public void UpdatePrice(decimal basePrice)
    {
        if (basePrice < 0)
        {
            throw new ValidationException("El precio no puede ser negativo.");
        }

        BasePrice = basePrice;
    }

    public void SetActive(bool active)
    {
        IsActive = active;
    }
}
