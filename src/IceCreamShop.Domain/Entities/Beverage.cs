using IceCreamShop.Domain.Exceptions;

namespace IceCreamShop.Domain.Entities;

/// <summary>
/// Bebida vendida en la heladeria, con marca y volumen.
/// </summary>
public class Beverage : Product
{
    // EF necesita el constructor vacio.
    protected Beverage()
    {
    }

    // Sobrecarga 1: bebida de 500 mililitros por defecto.
    public Beverage(string code, string name, decimal basePrice, int stock, string brand)
        : base(code, name, basePrice, stock)
    {
        Brand = string.IsNullOrWhiteSpace(brand) ? "Generic" : brand.Trim();
        VolumeMl = 500;
    }

    // Sobrecarga 2: bebida con volumen propio.
    public Beverage(string code, string name, decimal basePrice, int stock, string brand, int volumeMl)
        : this(code, name, basePrice, stock, brand)
    {
        if (volumeMl < 100)
        {
            throw new ValidationException("El volumen debe ser de al menos 100 ml.");
        }

        VolumeMl = volumeMl;
    }

    public string Brand { get; private set; } = "Generic";

    public int VolumeMl { get; private set; } = 500;

    public override string ProductKind => "Beverage";

    public override decimal UnitPrice => Math.Round(BasePrice, 2);
}
