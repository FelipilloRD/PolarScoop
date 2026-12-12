using IceCreamShop.Application.Abstractions;
using IceCreamShop.Application.Dtos;
using IceCreamShop.Application.Mapping;
using IceCreamShop.Domain.Entities;

namespace IceCreamShop.Application.Services;

/// <summary>
/// Servicio de reportes: tablero del dia, ventas y alertas de inventario.
/// </summary>
public sealed class ReportService
{
    // Umbral de alerta: por debajo de esta cantidad se avisa en el tablero.
    private const int LowStockThreshold = 10;

    private readonly ISaleRepository _sales;
    private readonly IProductRepository _products;
    private readonly IFlavorRepository _flavors;

    public ReportService(ISaleRepository sales, IProductRepository products, IFlavorRepository flavors)
    {
        _sales = sales;
        _products = products;
        _flavors = flavors;
    }

    public async Task<DashboardDto> GetDashboardAsync()
    {
        var today = DateTime.Today;
        var total = await _sales.SumTotalByDateAsync(today);
        var tickets = await _sales.CountByDateAsync(today);
        var activeProducts = await _products.CountActiveAsync();
        var lowStockProducts = await _products.CountLowStockAsync(LowStockThreshold);
        var lowStockFlavors = await _flavors.CountLowStockAsync(LowStockThreshold);

        // El mas vendido se calcula sobre las ventas del dia ya cargadas, sin otra consulta.
        var salesOfDay = await _sales.GetByDateAsync(today);
        var topFlavor = salesOfDay
            .SelectMany(sale => sale.Items)
            .Where(item => item.Product is IceCreamProduct)
            .GroupBy(item => item.Product!.Name)
            .OrderByDescending(group => group.Sum(item => item.Quantity))
            .Select(group => group.Key)
            .FirstOrDefault() ?? "No sales yet";

        var average = tickets == 0 ? 0m : Math.Round(total / tickets, 2);

        return new DashboardDto(total, tickets, average, activeProducts, lowStockProducts, lowStockFlavors, topFlavor);
    }

    public async Task<List<SaleDto>> GetSalesAsync(DateTime date)
    {
        var sales = await _sales.GetByDateAsync(date);

        return sales.Select(sale => sale.ToDto()).ToList();
    }
}
