namespace IceCreamShop.Domain.Common;

/// <summary>
/// Base comun de las entidades: identidad y fecha de creacion.
/// </summary>
public abstract class Entity
{
    public int Id { get; protected set; }

    public DateTime CreatedAt { get; protected set; } = DateTime.Now;
}
