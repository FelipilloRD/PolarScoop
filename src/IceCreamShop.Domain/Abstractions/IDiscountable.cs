namespace IceCreamShop.Domain.Abstractions;

/// <summary>
/// Contrato de cualquier entidad que aplique descuento por perfil.
/// El servicio no necesita saber si es cliente, empleado o promocion.
/// </summary>
public interface IDiscountable
{
    decimal DiscountRate { get; }
}
