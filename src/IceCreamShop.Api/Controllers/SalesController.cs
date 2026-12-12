using IceCreamShop.Application.Dtos;
using IceCreamShop.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace IceCreamShop.Api.Controllers;

/// <summary>
/// Ventas: registrar el cobro y consultar el historial.
/// </summary>
[ApiController]
[Route("api/sales")]
public sealed class SalesController : ControllerBase
{
    private readonly SaleService _saleService;

    public SalesController(SaleService saleService)
    {
        _saleService = saleService;
    }

    [HttpPost]
    public async Task<ActionResult<SaleDto>> Create([FromBody] CreateSaleRequest request)
    {
        var sale = await _saleService.RegisterSaleAsync(request);

        return CreatedAtAction(nameof(GetById), new { id = sale.Id }, sale);
    }

    [HttpGet]
    public async Task<ActionResult<List<SaleDto>>> GetByDate([FromQuery] DateTime? date)
    {
        return Ok(await _saleService.GetSalesAsync(date ?? DateTime.Today));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SaleDto>> GetById(int id)
    {
        return Ok(await _saleService.GetSaleAsync(id));
    }
}
