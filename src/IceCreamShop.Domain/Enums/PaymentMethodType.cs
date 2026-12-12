namespace IceCreamShop.Domain.Enums;

/// <summary>
/// Forma de pago que llega desde el cliente. El dominio la traduce a una clase de pago.
/// </summary>
public enum PaymentMethodType
{
    Cash = 1,
    Card = 2
}
