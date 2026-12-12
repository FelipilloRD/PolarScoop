using IceCreamShop.Api.Security;
using IceCreamShop.Application.Dtos;
using IceCreamShop.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace IceCreamShop.Api.Controllers;

/// <summary>
/// Catalogo de productos vendibles: helados y bebidas.
/// </summary>
[ApiController]
[Route("api/products")]
public sealed class ProductsController : ControllerBase
{
    private readonly ProductService _productService;

    public ProductsController(ProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ProductDto>>> Search(
        [FromQuery] string? term,
        [FromQuery] string? kind,
        [FromQuery] int take = 100)
    {
        return Ok(await _productService.SearchProductsAsync(term, kind, take));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> GetById(int id)
    {
        return Ok(await _productService.GetProductAsync(id));
    }

    [ManagerOnly]
    [HttpPost("icecreams")]
    public async Task<ActionResult<ProductDto>> CreateIceCream([FromBody] CreateIceCreamRequest request)
    {
        return Ok(await _productService.CreateIceCreamAsync(request));
    }

    [ManagerOnly]
    [HttpPost("beverages")]
    public async Task<ActionResult<ProductDto>> CreateBeverage([FromBody] CreateBeverageRequest request)
    {
        return Ok(await _productService.CreateBeverageAsync(request));
    }

    [ManagerOnly]
    [HttpPost("{id:int}/restock")]
    public async Task<ActionResult<ProductDto>> Restock(int id, [FromBody] RestockProductRequest request)
    {
        return Ok(await _productService.RestockAsync(id, request.Quantity));
    }

    [ManagerOnly]
    [HttpPut("{id:int}/price")]
    public async Task<ActionResult<ProductDto>> UpdatePrice(int id, [FromBody] UpdatePriceRequest request)
    {
        return Ok(await _productService.UpdatePriceAsync(id, request.BasePrice));
    }

    [ManagerOnly]
    [HttpPatch("{id:int}/active")]
    public async Task<ActionResult<ProductDto>> SetActive(int id, [FromQuery] bool active)
    {
        return Ok(await _productService.SetActiveAsync(id, active));
    }

    [ManagerOnly]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ProductDto>> Delete(int id)
    {
        return Ok(await _productService.DeleteProductAsync(id));
    }
}
