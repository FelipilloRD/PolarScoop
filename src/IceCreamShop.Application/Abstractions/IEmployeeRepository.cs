using IceCreamShop.Domain.Entities;

namespace IceCreamShop.Application.Abstractions;

/// <summary>
/// Acceso a empleados que pueden iniciar sesion.
/// </summary>
public interface IEmployeeRepository
{
    Task<Employee?> GetByUsernameOrDocumentAsync(string value);

    Task<Employee?> GetByIdAsync(int id);

    Task AddAsync(Employee employee);

    Task SaveAsync();
}
