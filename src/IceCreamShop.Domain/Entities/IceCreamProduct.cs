using IceCreamShop.Domain.Enums;
using IceCreamShop.Domain.Exceptions;

namespace IceCreamShop.Domain.Entities;

/// <summary>
/// Helado vendido por bolas. Su precio final depende del sabor, de las bolas y de la presentacion.
/// </summary>
public class IceCreamProduct : Product
{
    // Precio extra por cada bola adicional a la primera.
    public const decimal ExtraScoopPrice = 25m;

    // EF necesita el constructor vacio.
    protected IceCreamProduct()
    {
    }

    // Sobrecarga 1: producto sin sabor ligado (se asigna despues).
    public IceCreamProduct(string code, string name, decimal basePrice, int stock, int scoops, Presentation presentation)
        : base(code, name, basePrice, stock)
    {
        ValidateScoops(scoops);
        Scoops = scoops;
        Presentation = presentation;
    }

    // Sobrecarga 2: producto con sabor y codigo ya definidos.
    public IceCreamProduct(
        string code,
        string name,
        decimal basePrice,
        int stock,
        int scoops,
        Presentation presentation,
        int flavorId)
        : this(code, name, basePrice, stock, scoops, presentation)
    {
        FlavorId = flavorId;
    }

    public int FlavorId { get; private set; }

    public Flavor? Flavor { get; private set; }

    public int Scoops { get; private set; }

    public Presentation Presentation { get; private set; }

    public override string ProductKind => "IceCream";

    // Precio final: base + bolas extra + costo extra del sabor.
    public override decimal UnitPrice
    {
        get
        {
            var extraScoops = (Scoops - 1) * ExtraScoopPrice;
            var flavorExtra = Flavor?.ExtraCost ?? 0m;

            return Math.Round(BasePrice + extraScoops + flavorExtra, 2);
        }
    }

    public void AssignFlavor(int flavorId)
    {
        if (flavorId <= 0)
        {
            throw new ValidationException("El sabor es obligatorio.");
        }

        FlavorId = flavorId;
    }

    // Redefinicion: ademas de descontar el producto, descuenta las bolas del sabor.
    public override void DecreaseStock(int quantity)
    {
        base.DecreaseStock(quantity);
        Flavor?.Consume(Scoops * quantity);
    }

    private static void ValidateScoops(int scoops)
    {
        if (scoops < 1 || scoops > 4)
        {
            throw new ValidationException("Un helado debe tener entre 1 y 4 bolas.");
        }
    }
}
