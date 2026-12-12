using IceCreamShop.Application.Abstractions;
using IceCreamShop.Application.Dtos;
using IceCreamShop.Application.Security;
using IceCreamShop.Domain.Exceptions;

namespace IceCreamShop.Application.Services;

/// <summary>
/// Servicio de autenticacion: valida credenciales y entrega un token de sesion.
/// </summary>
public sealed class AuthService
{
    private readonly IEmployeeRepository _employees;
    private readonly SessionStore _sessions;

    public AuthService(IEmployeeRepository employees, SessionStore sessions)
    {
        _employees = employees;
        _sessions = sessions;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            throw new ValidationException("Usuario y contrasena son obligatorios.");
        }

        var employee = await _employees.GetByUsernameOrDocumentAsync(request.Username.Trim());

        // Mismo mensaje para usuario inexistente y contrasena mala: no se filtra cual fallo.
        if (employee is null || !PasswordHasher.Verify(request.Password, employee.PasswordHash))
        {
            throw new ValidationException("Credenciales invalidas.");
        }

        var session = _sessions.Create(employee.FullName, employee.Role, employee.Id);

        return new LoginResponse(session.Token, session.FullName, session.Role, employee.Id);
    }

    public void Logout(string token)
    {
        _sessions.Revoke(token);
    }
}
