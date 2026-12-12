using IceCreamShop.Application.Abstractions;
using IceCreamShop.Application.Dtos;
using IceCreamShop.Application.Mapping;
using IceCreamShop.Domain.Entities;
using IceCreamShop.Domain.Exceptions;

namespace IceCreamShop.Application.Services;

/// <summary>
/// Servicio de productos: busqueda, alta de helados y bebidas, reposicion y precio.
/// </summary>
public sealed class ProductService
{
    private readonly IProductRepository _products;
    private readonly IFlavorRepository _flavors;

    public ProductService(IProductRepository products, IFlavorRepository flavors)
    {
        _products = products;
        _flavors = flavors;
    }

    // Sobrecarga 1: solo texto.
    public Task<List<ProductDto>> SearchProductsAsync(string? term)
    {
        return SearchProductsAsync(term, null, 100);
    }

    // Sobrecarga 2: texto y tipo de producto.
    public Task<List<ProductDto>> SearchProductsAsync(string? term, string? kind)
    {
        return SearchProductsAsync(term, kind, 100);
    }

    // Sobrecarga 3: texto, tipo y limite de resultados.
    public async Task<List<ProductDto>> SearchProductsAsync(string? term, string? kind, int take)
    {
        var limit = Math.Clamp(take, 1, 200);
        var products = await _products.SearchAsync(term, kind, limit);

        return products.Select(product => product.ToDto()).ToList();
    }

    public async Task<ProductDto> GetProductAsync(int id)
    {
        var product = await _products.GetByIdAsync(id) ?? throw new NotFoundException("el producto", id);

        return product.ToDto();
    }

    public async Task<ProductDto> CreateIceCreamAsync(CreateIceCreamRequest request)
    {
        var flavor = await _flavors.GetByIdAsync(request.FlavorId)
            ?? throw new NotFoundException("el sabor", request.FlavorId);

        var iceCream = new IceCreamProduct(
            request.Code,
            request.Name,
            request.BasePrice,
            request.Stock,
            request.Scoops,
            DtoMapper.ParsePresentation(request.Presentation),
            flavor.Id);

        await _products.AddAsync(iceCream);
        await _products.SaveAsync();

        return iceCream.ToDto();
    }

    public async Task<ProductDto> CreateBeverageAsync(CreateBeverageRequest request)
    {
        var beverage = new Beverage(
            request.Code,
            request.Name,
            request.BasePrice,
            request.Stock,
            request.Brand,
            request.VolumeMl);

        await _products.AddAsync(beverage);
        await _products.SaveAsync();

        return beverage.ToDto();
    }

    public async Task<ProductDto> RestockAsync(int id, int quantity)
    {
        var product = await _products.GetByIdAsync(id) ?? throw new NotFoundException("el producto", id);

        product.Restock(quantity);
        await _products.UpdateAsync(product);
        await _products.SaveAsync();

        return product.ToDto();
    }

    public async Task<ProductDto> UpdatePriceAsync(int id, decimal basePrice)
    {
        var product = await _products.GetByIdAsync(id) ?? throw new NotFoundException("el producto", id);

        product.UpdatePrice(basePrice);
        await _products.UpdateAsync(product);
        await _products.SaveAsync();

        return product.ToDto();
    }

    public async Task<ProductDto> SetActiveAsync(int id, bool active)
    {
        var product = await _products.GetByIdAsync(id) ?? throw new NotFoundException("el producto", id);

        product.SetActive(active);
        await _products.UpdateAsync(product);
        await _products.SaveAsync();

        return product.ToDto();
    }

    // Solo se borra un producto que nunca se vendio: la venta guarda su historia.
    public async Task<ProductDto> DeleteProductAsync(int id)
    {
        var product = await _products.GetByIdAsync(id) ?? throw new NotFoundException("el producto", id);

        if (await _products.HasSaleItemsAsync(id))
        {
            throw new BusinessRuleException(
                $"No se puede eliminar: '{product.Name}' tiene ventas registradas. Desactivalo en vez de borrarlo.");
        }

        var deleted = product.ToDto();

        await _products.DeleteAsync(product);
        await _products.SaveAsync();

        return deleted;
    }
}
