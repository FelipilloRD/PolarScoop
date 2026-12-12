using IceCreamShop.Application.Security;
using IceCreamShop.Domain.Exceptions;
using IceCreamShop.Infrastructure;
using IceCreamShop.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Cadena de conexion tomada de appsettings.json.
var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? "Server=(localdb)\\MSSQLLocalDB;Database=IceCreamShopDb;Trusted_Connection=True;TrustServerCertificate=True";

builder.Services.AddIceCreamShop(connectionString);
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// Crea la base y los datos de ejemplo al arrancar.
using (var scope = app.Services.CreateScope())
{
    var initializer = scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();
    await initializer.InitializeAsync();
}

app.MapOpenApi();

// Traduce las excepciones de negocio a codigos HTTP claros.
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (NotFoundException exception)
    {
        context.Response.StatusCode = StatusCodes.Status404NotFound;
        await context.Response.WriteAsJsonAsync(new { error = exception.Message });
    }
    catch (ValidationException exception)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        await context.Response.WriteAsJsonAsync(new { error = exception.Message });
    }
    catch (BusinessRuleException exception)
    {
        context.Response.StatusCode = StatusCodes.Status409Conflict;
        await context.Response.WriteAsJsonAsync(new { error = exception.Message });
    }
    catch (DbUpdateException)
    {
        context.Response.StatusCode = StatusCodes.Status409Conflict;
        await context.Response.WriteAsJsonAsync(new { error = "No se pudo guardar: revisa los datos repetidos." });
    }
});

// Autenticacion por token de sesion en memoria del servidor.
app.Use(async (context, next) =>
{
    var path = context.Request.Path;
    var requiresToken = path.StartsWithSegments("/api") && !path.StartsWithSegments("/api/auth");

    if (!requiresToken)
    {
        await next();
        return;
    }

    var header = context.Request.Headers.Authorization.ToString();
    var token = header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) ? header[7..].Trim() : null;
    var sessions = context.RequestServices.GetRequiredService<SessionStore>();
    var session = sessions.Find(token);

    if (session is null)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        await context.Response.WriteAsJsonAsync(new { error = "Token invalido o vencido. Inicia sesion otra vez." });
        return;
    }

    context.Items["Session"] = session;
    await next();
});

app.MapControllers();

app.Run();
