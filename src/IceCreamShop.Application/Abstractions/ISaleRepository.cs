using IceCreamShop.Domain.Entities;

namespace IceCreamShop.Application.Abstractions;

/// <summary>
/// Acceso a ventas registradas.
/// </summary>
public interface ISaleRepository
{
    Task<List<Sale>> GetByDateAsync(DateTime date);

    Task<Sale?> GetByIdAsync(int id);

    Task<decimal> SumTotalByDateAsync(DateTime date);

    Task<int> CountByDateAsync(DateTime date);

    Task AddAsync(Sale sale);

    Task UpdateAsync(Sale sale);

    Task SaveAsync();
}
