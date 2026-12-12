using IceCreamShop.Domain.Entities;

namespace IceCreamShop.Application.Abstractions;

/// <summary>
/// Acceso al catalogo de productos vendibles.
/// </summary>
public interface IProductRepository
{
    Task<List<Product>> SearchAsync(string? term, string? kind, int take);

    Task<Product?> GetByIdAsync(int id);

    Task<int> CountActiveAsync();

    Task<int> CountLowStockAsync(int threshold);

    Task AddAsync(Product product);

    Task UpdateAsync(Product product);

    // Indica si el producto aparece en alguna linea de venta ya registrada.
    Task<bool> HasSaleItemsAsync(int productId);

    Task DeleteAsync(Product product);

    Task SaveAsync();
}
