namespace IceCreamShop.Domain.Exceptions;

/// <summary>
/// El registro pedido no existe en la base de datos.
/// </summary>
public sealed class NotFoundException : ShopException
{
    public NotFoundException(string entity, object key)
        : base($"No se encontro {entity} con identificador {key}.")
    {
    }
}
