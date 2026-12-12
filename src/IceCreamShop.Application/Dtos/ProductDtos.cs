namespace IceCreamShop.Application.Dtos;

/// <summary>
/// Producto vendible con su precio final ya calculado por el dominio.
/// </summary>
public sealed record ProductDto(
    int Id,
    string Code,
    string Name,
    string Kind,
    string Detail,
    decimal BasePrice,
    decimal UnitPrice,
    int Stock,
    bool IsActive,
    int FlavorId,
    int Scoops,
    string Presentation);

/// <summary>
/// Alta de helado.
/// </summary>
public sealed record CreateIceCreamRequest(
    string Code,
    string Name,
    decimal BasePrice,
    int Stock,
    int Scoops,
    string Presentation,
    int FlavorId);

/// <summary>
/// Alta de bebida.
/// </summary>
public sealed record CreateBeverageRequest(
    string Code,
    string Name,
    decimal BasePrice,
    int Stock,
    string Brand,
    int VolumeMl);

/// <summary>
/// Reposicion de existencia de un producto.
/// </summary>
public sealed record RestockProductRequest(int Quantity);

/// <summary>
/// Cambio de precio de venta.
/// </summary>
public sealed record UpdatePriceRequest(decimal BasePrice);
