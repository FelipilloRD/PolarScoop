using IceCreamShop.Application.Abstractions;
using IceCreamShop.Application.Security;
using IceCreamShop.Application.Services;
using IceCreamShop.Infrastructure.Persistence;
using IceCreamShop.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace IceCreamShop.Infrastructure;

/// <summary>
/// Punto unico donde se registran la base de datos, los repositorios y los servicios.
/// La API solo llama a este metodo: no conoce Entity Framework.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddIceCreamShop(this IServiceCollection services, string connectionString)
    {
        // Un contexto por peticion HTTP: pooled para reutilizar el modelo compilado.
        services.AddDbContextPool<IceCreamDbContext>(options =>
            options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure()));

        services.AddScoped<IFlavorRepository, FlavorRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.AddScoped<ISaleRepository, SaleRepository>();

        services.AddScoped<FlavorService>();
        services.AddScoped<ProductService>();
        services.AddScoped<CustomerService>();
        services.AddScoped<SaleService>();
        services.AddScoped<ReportService>();
        services.AddScoped<AuthService>();
        services.AddScoped<DatabaseInitializer>();

        // Las sesiones viven en memoria del servidor y se comparten entre peticiones.
        services.AddSingleton<SessionStore>();

        return services;
    }
}
