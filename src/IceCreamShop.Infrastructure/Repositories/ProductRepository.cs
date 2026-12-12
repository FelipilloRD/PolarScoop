using IceCreamShop.Application.Abstractions;
using IceCreamShop.Domain.Entities;
using IceCreamShop.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace IceCreamShop.Infrastructure.Repositories;

/// <summary>
/// Implementacion del repositorio de productos sobre Entity Framework.
/// </summary>
public sealed class ProductRepository : IProductRepository
{
    private readonly IceCreamDbContext _context;

    public ProductRepository(IceCreamDbContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> SearchAsync(string? term, string? kind, int take)
    {
        var query = _context.Products
            .AsNoTracking()
            .Include(product => (product as IceCreamProduct)!.Flavor)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(term))
        {
            var value = term.Trim().ToLower();
            query = query.Where(product =>
                product.Name.ToLower().Contains(value) ||
                product.Code.ToLower().Contains(value));
        }

        if (!string.IsNullOrWhiteSpace(kind))
        {
            query = kind.Equals("Beverage", StringComparison.OrdinalIgnoreCase)
                ? query.Where(product => product is Beverage)
                : query.Where(product => product is IceCreamProduct);
        }

        return await query
            .OrderBy(product => product.Name)
            .Take(take)
            .ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products
            .Include(product => (product as IceCreamProduct)!.Flavor)
            .FirstOrDefaultAsync(product => product.Id == id);
    }

    public Task<int> CountActiveAsync()
    {
        return _context.Products.CountAsync(product => product.IsActive);
    }

    public Task<int> CountLowStockAsync(int threshold)
    {
        return _context.Products.CountAsync(product => product.Stock <= threshold);
    }

    public async Task AddAsync(Product product)
    {
        await _context.Products.AddAsync(product);
    }

    public Task UpdateAsync(Product product)
    {
        _context.Products.Update(product);

        return Task.CompletedTask;
    }

    public Task<bool> HasSaleItemsAsync(int productId)
    {
        return _context.SaleItems.AnyAsync(item => item.ProductId == productId);
    }

    public Task DeleteAsync(Product product)
    {
        _context.Products.Remove(product);

        return Task.CompletedTask;
    }

    public Task SaveAsync()
    {
        return _context.SaveChangesAsync();
    }
}
