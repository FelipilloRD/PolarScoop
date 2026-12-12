namespace IceCreamShop.Domain.Entities;

/// <summary>
/// Clase abstracta de pago. Cada forma de pago calcula su comision a su manera.
/// </summary>
public abstract class Payment : Common.Entity
{
    // EF necesita el constructor vacio.
    protected Payment()
    {
    }

    protected Payment(decimal amount)
    {
        Amount = Math.Round(amount, 2);
    }

    public void AttachToSale(int saleId)
    {
        SaleId = saleId;
    }

    public decimal Amount { get; protected set; }

    public int SaleId { get; private set; }

    // Nombre de la forma de pago, definido por cada hija.
    public abstract string Method { get; }

    // Comision del medio de pago. Efectivo no cobra, tarjeta si.
    public abstract decimal Fee { get; }

    public decimal NetAmount => Math.Round(Amount - Fee, 2);
}
