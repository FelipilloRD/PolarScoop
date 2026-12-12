namespace IceCreamShop.Domain.Exceptions;

/// <summary>
/// Los datos de entrada no pasan las validaciones minimas.
/// </summary>
public sealed class ValidationException : ShopException
{
    public ValidationException(string message) : base(message)
    {
    }
}
