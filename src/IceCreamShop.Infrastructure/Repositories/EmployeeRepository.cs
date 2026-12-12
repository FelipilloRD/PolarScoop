using IceCreamShop.Application.Abstractions;
using IceCreamShop.Domain.Entities;
using IceCreamShop.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace IceCreamShop.Infrastructure.Repositories;

/// <summary>
/// Implementacion del repositorio de empleados sobre Entity Framework.
/// </summary>
public sealed class EmployeeRepository : IEmployeeRepository
{
    private readonly IceCreamDbContext _context;

    public EmployeeRepository(IceCreamDbContext context)
    {
        _context = context;
    }

    public Task<Employee?> GetByUsernameOrDocumentAsync(string value)
    {
        var normalized = value.Trim().ToLower();

        return _context.Employees.FirstOrDefaultAsync(employee =>
            employee.Username == normalized || employee.Code == normalized);
    }

    public Task<Employee?> GetByIdAsync(int id)
    {
        return _context.Employees.AsNoTracking().FirstOrDefaultAsync(employee => employee.Id == id);
    }

    public async Task AddAsync(Employee employee)
    {
        await _context.Employees.AddAsync(employee);
    }

    public Task SaveAsync()
    {
        return _context.SaveChangesAsync();
    }
}
