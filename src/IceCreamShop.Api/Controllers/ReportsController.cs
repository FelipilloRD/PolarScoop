using IceCreamShop.Application.Dtos;
using IceCreamShop.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace IceCreamShop.Api.Controllers;

/// <summary>
/// Reportes: tablero del dia y ventas por fecha.
/// </summary>
[ApiController]
[Route("api/reports")]
public sealed class ReportsController : ControllerBase
{
    private readonly ReportService _reportService;

    public ReportsController(ReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardDto>> Dashboard()
    {
        return Ok(await _reportService.GetDashboardAsync());
    }

    [HttpGet("sales")]
    public async Task<ActionResult<List<SaleDto>>> Sales([FromQuery] DateTime? date)
    {
        return Ok(await _reportService.GetSalesAsync(date ?? DateTime.Today));
    }
}
