using System.Collections.Concurrent;

namespace IceCreamShop.Application.Security;

/// <summary>
/// Sesion activa creada al iniciar sesion.
/// </summary>
public sealed record SessionInfo(string Token, string FullName, string Role, int EmployeeId, DateTime ExpiresAt);

/// <summary>
/// Guarda los tokens en la memoria del servidor.
/// El cliente lleva solo el token: no la identidad ni la conexion a la base de datos.
/// </summary>
public sealed class SessionStore
{
    private readonly ConcurrentDictionary<string, SessionInfo> _sessions = new();

    public SessionInfo Create(string fullName, string role, int employeeId)
    {
        var token = Guid.NewGuid().ToString("N");
        var session = new SessionInfo(token, fullName, role, employeeId, DateTime.Now.AddHours(4));
        _sessions[token] = session;

        return session;
    }

    public SessionInfo? Find(string? token)
    {
        if (string.IsNullOrWhiteSpace(token) || !_sessions.TryGetValue(token, out var session))
        {
            return null;
        }

        // Sesion vencida: se elimina al consultarla para no crecer sin control.
        if (session.ExpiresAt < DateTime.Now)
        {
            _sessions.TryRemove(token, out _);
            return null;
        }

        return session;
    }

    public void Revoke(string token)
    {
        _sessions.TryRemove(token, out _);
    }
}
