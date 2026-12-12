namespace IceCreamShop.Application.Dtos;

/// <summary>
/// Credenciales del empleado. El usuario puede ser su nombre de usuario o su codigo de empleado.
/// </summary>
public sealed record LoginRequest(string Username, string Password);

/// <summary>
/// Respuesta del login con el token que autoriza las llamadas siguientes.
/// </summary>
public sealed record LoginResponse(string Token, string FullName, string Role, int EmployeeId);
