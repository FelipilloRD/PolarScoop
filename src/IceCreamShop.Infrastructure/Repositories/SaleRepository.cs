using IceCreamShop.Application.Abstractions;
using IceCreamShop.Domain.Entities;
using IceCreamShop.Domain.Enums;
using IceCreamShop.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace IceCreamShop.Infrastructure.Repositories;

/// <summary>
/// Implementacion del repositorio de ventas sobre Entity Framework.
/// </summary>
public sealed class SaleRepository : ISaleRepository
{
    private readonly IceCreamDbContext _context;

    public SaleRepository(IceCreamDbContext context)
    {
        _context = context;
    }

    public async Task<List<Sale>> GetByDateAsync(DateTime date)
    {
        var from = date.Date;
        var to = from.AddDays(1);

        return await _context.Sales
            .AsNoTracking()
            .Include(sale => sale.Items)
                .ThenInclude(item => item.Product)
            .Include(sale => sale.Customer)
            .Include(sale => sale.Employee)
            .Include(sale => sale.Payment)
            .Where(sale => sale.SaleDate >= from && sale.SaleDate < to)
            .OrderByDescending(sale => sale.SaleDate)
            .ToListAsync();
    }

    public async Task<Sale?> GetByIdAsync(int id)
    {
        return await _context.Sales
            .Include(sale => sale.Items)
                .ThenInclude(item => item.Product)
            .Include(sale => sale.Customer)
            .Include(sale => sale.Employee)
            .Include(sale => sale.Payment)
            .FirstOrDefaultAsync(sale => sale.Id == id);
    }

    // Los totales se suman en SQL sobre columnas ya calculadas: no se traen las lineas.
    public async Task<decimal> SumTotalByDateAsync(DateTime date)
    {
        var from = date.Date;
        var to = from.AddDays(1);

        var total = await _context.Sales
            .Where(sale => sale.SaleDate >= from && sale.SaleDate < to && sale.Status == SaleStatus.Paid)
            .Select(sale => (decimal?)sale.Total)
            .SumAsync();

        return total ?? 0m;
    }

    public Task<int> CountByDateAsync(DateTime date)
    {
        var from = date.Date;
        var to = from.AddDays(1);

        return _context.Sales.CountAsync(sale => sale.SaleDate >= from && sale.SaleDate < to && sale.Status == SaleStatus.Paid);
    }

    public async Task AddAsync(Sale sale)
    {
        await _context.Sales.AddAsync(sale);
    }

    public Task UpdateAsync(Sale sale)
    {
        _context.Sales.Update(sale);

        return Task.CompletedTask;
    }

    public Task SaveAsync()
    {
        return _context.SaveChangesAsync();
    }
}
