using IceCreamShop.Application.Abstractions;
using IceCreamShop.Domain.Entities;
using IceCreamShop.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace IceCreamShop.Infrastructure.Repositories;

/// <summary>
/// Implementacion del repositorio de clientes sobre Entity Framework.
/// </summary>
public sealed class CustomerRepository : ICustomerRepository
{
    private readonly IceCreamDbContext _context;

    public CustomerRepository(IceCreamDbContext context)
    {
        _context = context;
    }

    public async Task<List<Customer>> GetAllAsync(string? term)
    {
        var query = _context.Customers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(term))
        {
            var value = term.Trim().ToLower();
            query = query.Where(customer =>
                customer.FirstName.ToLower().Contains(value) ||
                customer.LastName.ToLower().Contains(value) ||
                customer.Code.Contains(value) ||
                customer.Phone.Contains(value));
        }

        return await query.OrderBy(customer => customer.FirstName).ToListAsync();
    }

    public Task<Customer?> GetByIdAsync(int id)
    {
        return _context.Customers.FirstOrDefaultAsync(customer => customer.Id == id);
    }

    public Task<Customer?> GetByCodeAsync(string code)
    {
        return _context.Customers.FirstOrDefaultAsync(customer => customer.Code == code);
    }

    public Task<int> CountAsync()
    {
        return _context.Customers.CountAsync();
    }

    public async Task AddAsync(Customer customer)
    {
        await _context.Customers.AddAsync(customer);
    }

    public Task UpdateAsync(Customer customer)
    {
        _context.Customers.Update(customer);

        return Task.CompletedTask;
    }

    public Task SaveAsync()
    {
        return _context.SaveChangesAsync();
    }
}
