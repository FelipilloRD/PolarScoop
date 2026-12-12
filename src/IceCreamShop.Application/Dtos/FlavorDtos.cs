namespace IceCreamShop.Application.Dtos;

/// <summary>
/// Sabor con su existencia y costo extra.
/// </summary>
public sealed record FlavorDto(
    int Id,
    string Name,
    string Category,
    decimal ExtraCost,
    int StockInScoops,
    bool IsAvailable);

/// <summary>
/// Alta de sabor desde cualquier cliente.
/// </summary>
public sealed record CreateFlavorRequest(string Name, string Category, int StockInScoops, decimal ExtraCost);

/// <summary>
/// Reposicion de bolas de un sabor.
/// </summary>
public sealed record RestockFlavorRequest(int Scoops);
