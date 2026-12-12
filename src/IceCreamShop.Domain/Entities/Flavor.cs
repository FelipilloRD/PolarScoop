using IceCreamShop.Domain.Enums;
using IceCreamShop.Domain.Exceptions;

namespace IceCreamShop.Domain.Entities;

/// <summary>
/// Sabor de helado. Controla su existencia en bolas y su costo extra.
/// </summary>
public class Flavor : Common.Entity
{
    // EF necesita el constructor vacio.
    protected Flavor()
    {
    }

    // Sobrecarga 1: sabor basico sin costo extra.
    public Flavor(string name, FlavorCategory category, int stockInScoops)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ValidationException("El nombre del sabor es obligatorio.");
        }

        if (stockInScoops < 0)
        {
            throw new ValidationException("La existencia no puede ser negativa.");
        }

        Name = name.Trim();
        Category = category;
        StockInScoops = stockInScoops;
        ExtraCost = 0m;
        IsAvailable = stockInScoops > 0;
    }

    // Sobrecarga 2: sabor premium con costo adicional.
    public Flavor(string name, FlavorCategory category, int stockInScoops, decimal extraCost)
        : this(name, category, stockInScoops)
    {
        if (extraCost < 0)
        {
            throw new ValidationException("El costo extra no puede ser negativo.");
        }

        ExtraCost = extraCost;
    }

    public string Name { get; private set; } = string.Empty;

    public FlavorCategory Category { get; private set; }

    public int StockInScoops { get; private set; }

    public decimal ExtraCost { get; private set; }

    public bool IsAvailable { get; private set; }

    // Consume bolas al vender y apaga el sabor cuando se agota.
    public void Consume(int scoops)
    {
        if (scoops <= 0)
        {
            throw new ValidationException("La cantidad de bolas debe ser mayor que cero.");
        }

        if (scoops > StockInScoops)
        {
            throw new BusinessRuleException($"No hay suficiente '{Name}': quedan {StockInScoops} bolas.");
        }

        StockInScoops -= scoops;
        IsAvailable = StockInScoops > 0;
    }

    public void Restock(int scoops)
    {
        if (scoops <= 0)
        {
            throw new ValidationException("La cantidad a reponer debe ser mayor que cero.");
        }

        StockInScoops += scoops;
        IsAvailable = true;
    }

    public void ToggleAvailability(bool available)
    {
        IsAvailable = available && StockInScoops > 0;
    }

    public void UpdatePrice(decimal extraCost)
    {
        if (extraCost < 0)
        {
            throw new ValidationException("El costo extra no puede ser negativo.");
        }

        ExtraCost = extraCost;
    }
}
