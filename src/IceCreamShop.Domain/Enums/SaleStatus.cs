namespace IceCreamShop.Domain.Enums;

/// <summary>
/// Estado de una venta mientras se arma y despues de cobrarla.
/// </summary>
public enum SaleStatus
{
    Open = 1,
    Paid = 2,
    Cancelled = 3
}
