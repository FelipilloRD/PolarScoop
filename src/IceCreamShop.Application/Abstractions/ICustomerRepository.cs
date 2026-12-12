using IceCreamShop.Domain.Entities;

namespace IceCreamShop.Application.Abstractions;

/// <summary>
/// Acceso a clientes de la heladeria.
/// </summary>
public interface ICustomerRepository
{
    Task<List<Customer>> GetAllAsync(string? term);

    Task<Customer?> GetByIdAsync(int id);

    Task<Customer?> GetByCodeAsync(string code);

    Task<int> CountAsync();

    Task AddAsync(Customer customer);

    Task UpdateAsync(Customer customer);

    Task SaveAsync();
}
