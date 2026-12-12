namespace IceCreamShop.Domain.Exceptions;

/// <summary>
/// Regla de negocio rota: stock insuficiente, venta cerrada, cupo de descuento.
/// </summary>
public sealed class BusinessRuleException : ShopException
{
    public BusinessRuleException(string message) : base(message)
    {
    }
}
