using IceCreamShop.Application.Abstractions;
using IceCreamShop.Domain.Entities;
using IceCreamShop.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace IceCreamShop.Infrastructure.Repositories;

/// <summary>
/// Implementacion del repositorio de sabores sobre Entity Framework.
/// </summary>
public sealed class FlavorRepository : IFlavorRepository
{
    private readonly IceCreamDbContext _context;

    public FlavorRepository(IceCreamDbContext context)
    {
        _context = context;
    }

    public async Task<List<Flavor>> GetAllAsync(bool onlyAvailable)
    {
        // AsNoTracking: lectura sin cache de cambios, mas rapida y liviana.
        var query = _context.Flavors.AsNoTracking();

        if (onlyAvailable)
        {
            query = query.Where(flavor => flavor.IsAvailable);
        }

        return await query.OrderBy(flavor => flavor.Name).ToListAsync();
    }

    public Task<Flavor?> GetByIdAsync(int id)
    {
        return _context.Flavors.FirstOrDefaultAsync(flavor => flavor.Id == id);
    }

    public Task<int> CountLowStockAsync(int threshold)
    {
        return _context.Flavors.CountAsync(flavor => flavor.StockInScoops <= threshold);
    }

    public async Task AddAsync(Flavor flavor)
    {
        await _context.Flavors.AddAsync(flavor);
    }

    public Task UpdateAsync(Flavor flavor)
    {
        _context.Flavors.Update(flavor);

        return Task.CompletedTask;
    }

    public Task SaveAsync()
    {
        return _context.SaveChangesAsync();
    }
}
