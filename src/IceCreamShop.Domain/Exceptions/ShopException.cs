namespace IceCreamShop.Domain.Exceptions;

/// <summary>
/// Raiz de los errores de negocio, separados de las fallas tecnicas.
/// </summary>
public abstract class ShopException : Exception
{
    protected ShopException(string message) : base(message)
    {
    }
}
