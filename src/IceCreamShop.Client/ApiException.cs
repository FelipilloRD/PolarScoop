namespace IceCreamShop.Client;

/// <summary>
/// Error devuelto por el servidor con un mensaje ya listo para mostrar al cajero.
/// </summary>
public sealed class ApiException : Exception
{
    public ApiException(string message) : base(message)
    {
    }
}
