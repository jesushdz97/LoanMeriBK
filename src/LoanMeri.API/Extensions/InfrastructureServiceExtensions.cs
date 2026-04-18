using Microsoft.EntityFrameworkCore;
// using LoanMeri.Infrastructure.Data; // Futuro: cuando se cree el DbContext

namespace LoanMeri.API.Extensions;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // EF Core: preparado para cuando se cree el DbContext
        // services.AddDbContext<AppDbContext>(options =>
        //     options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        // Repositorios: se registrarán con la primera entidad
        // services.AddScoped<ILoanRepository, LoanRepository>();

        return services;
    }
}