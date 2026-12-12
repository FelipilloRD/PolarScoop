using IceCreamShop.Domain.Entities;

namespace IceCreamShop.Application.Abstractions;

/// <summary>
/// Acceso a sabores. La implementacion vive en Infrastructure.
/// </summary>
public interface IFlavorRepository
{
    Task<List<Flavor>> GetAllAsync(bool onlyAvailable);

    Task<Flavor?> GetByIdAsync(int id);

    Task<int> CountLowStockAsync(int threshold);

    Task AddAsync(Flavor flavor);

    Task UpdateAsync(Flavor flavor);

    Task SaveAsync();
}
