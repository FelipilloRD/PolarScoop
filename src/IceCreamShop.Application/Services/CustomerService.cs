using IceCreamShop.Application.Abstractions;
using IceCreamShop.Application.Dtos;
using IceCreamShop.Application.Mapping;
using IceCreamShop.Domain.Entities;
using IceCreamShop.Domain.Exceptions;

namespace IceCreamShop.Application.Services;

/// <summary>
/// Servicio de clientes: alta, busqueda y cambio de nivel.
/// El codigo del cliente lo genera el servidor: la heladeria no pide cedula ni documentos.
/// </summary>
public sealed class CustomerService
{
    private readonly ICustomerRepository _customers;

    public CustomerService(ICustomerRepository customers)
    {
        _customers = customers;
    }

    // Sobrecarga 1: todos los clientes.
    public Task<List<CustomerDto>> GetCustomersAsync()
    {
        return GetCustomersAsync(null);
    }

    // Sobrecarga 2: busqueda por nombre, codigo o telefono.
    public async Task<List<CustomerDto>> GetCustomersAsync(string? term)
    {
        var customers = await _customers.GetAllAsync(term);

        return customers.Select(customer => customer.ToDto()).ToList();
    }

    public async Task<CustomerDto> GetCustomerAsync(int id)
    {
        var customer = await _customers.GetByIdAsync(id) ?? throw new NotFoundException("el cliente", id);

        return customer.ToDto();
    }

    public async Task<CustomerDto> CreateCustomerAsync(CreateCustomerRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Phone))
        {
            throw new ValidationException("El telefono del cliente es obligatorio.");
        }

        var customer = new Customer(
            request.FirstName,
            request.LastName,
            await GenerateCodeAsync(),
            request.Phone,
            request.Email,
            DtoMapper.ParseCustomerType(request.CustomerType),
            loyaltyPoints: 0);

        await _customers.AddAsync(customer);
        await _customers.SaveAsync();

        return customer.ToDto();
    }

    public async Task<CustomerDto> UpgradeAsync(int id, string customerType)
    {
        var customer = await _customers.GetByIdAsync(id) ?? throw new NotFoundException("el cliente", id);

        customer.UpgradeTo(DtoMapper.ParseCustomerType(customerType));
        await _customers.UpdateAsync(customer);
        await _customers.SaveAsync();

        return customer.ToDto();
    }

    // Codigo consecutivo CLI-0001, CLI-0002... sin pedirle nada al cliente.
    private async Task<string> GenerateCodeAsync()
    {
        var sequence = await _customers.CountAsync();

        while (true)
        {
            sequence++;
            var code = $"CLI-{sequence:0000}";

            if (await _customers.GetByCodeAsync(code) is null)
            {
                return code;
            }
        }
    }
}
