using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace LoanMeri.API.Extensions;

public static class ApiServiceExtensions
{
    public static IServiceCollection AddApiServices(this IServiceCollection services)
    {
        // Controllers
        services.AddControllers();

        // OpenAPI/Swagger (reemplaza Swashbuckle en .NET 10)
        services.AddOpenApi();

        // Health Checks
        services.AddHealthChecks()
            .AddCheck("self", () => HealthCheckResult.Healthy());

        return services;
    }
}