# Tasks: Initial Project Setup — LoanMeri API

## Phase 1: Foundation — Eliminar placeholders y limpiar template

### Archivos a eliminar
- [x] 1.1 Eliminar `../src/LoanMeri.Domain/Class1.cs` — placeholder del template .NET
- [x] 1.2 Eliminar `../src/LoanMeri.Application/Class1.cs` — placeholder del template .NET
- [x] 1.3 Eliminar `../src/LoanMeri.Infrastructure/Class1.cs` — placeholder del template .NET

## Phase 2: Crear Extension Methods para DI

### Archivos a crear
- [x] 2.1 Crear `../src/LoanMeri.API/Extensions/ApplicationServiceExtensions.cs` con:
  ```csharp
  public static IServiceCollection AddApplicationServices(this IServiceCollection services)
  {
      services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(ApplicationAssemblyMarker).Assembly));
      services.AddValidatorsFromAssembly(typeof(ApplicationAssemblyMarker).Assembly);
      return services;
  }
  ```
- [x] 2.2 Crear `../src/LoanMeri.API/Extensions/InfrastructureServiceExtensions.cs` (comentado para EF Core futuro)
- [x] 2.3 Crear `../src/LoanMeri.API/Extensions/ApiServiceExtensions.cs` con:
  ```csharp
  public static IServiceCollection AddApiServices(this IServiceCollection services)
  {
      services.AddControllers();
      services.AddOpenApi();
      services.AddHealthChecks().AddCheck("self", () => HealthCheckResult.Healthy());
      return services;
  }
  ```

## Phase 3: Crear ApplicationAssemblyMarker

### Archivos a crear
- [x] 3.1 Crear `../src/LoanMeri.Application/Common/ApplicationAssemblyMarker.cs`:
  ```csharp
  namespace LoanMeri.Application.Common;
  public sealed class ApplicationAssemblyMarker { }
  ```

## Phase 4: Crear PingQuery didáctico

### Archivos a crear
- [x] 4.1 Crear directorio `../src/LoanMeri.Application/Queries/Ping/`
- [x] 4.2 Crear `../src/LoanMeri.Application/Queries/Ping/PingQuery.cs`:
  ```csharp
  namespace LoanMeri.Application.Queries.Ping;
  public record PingQuery : IRequest<string>;
  ```
- [x] 4.3 Crear `../src/LoanMeri.Application/Queries/Ping/PingHandler.cs`:
  ```csharp
  namespace LoanMeri.Application.Queries.Ping;
  public class PingHandler : IRequestHandler<PingQuery, string>
  {
      public Task<string> Handle(PingQuery request, CancellationToken cancellationToken)
          => Task.FromResult("Pong from LoanMeri!");
  }
  ```

## Phase 5: Configurar Serilog en appsettings.json

### Archivos a modificar
- [x] 5.1 Modificar `../src/LoanMeri.API/appsettings.json` — agregar sección Serilog completa

## Phase 6: Reescribir Program.cs

### Archivos a modificar
- [x] 6.1 Reescribir `../src/LoanMeri.API/Program.cs` con:
  - Serilog bootstrap (WriteTo.Console antes del builder)
  - `builder.Host.UseSerilog()` con ReadFrom.Configuration
  - Llamar a los tres extension methods: `AddApplicationServices()`, `AddInfrastructureServices(builder.Configuration)`, `AddApiServices()`
  - Eliminar `/weatherforecast` endpoint y WeatherForecast record
  - Configurar `app.MapHealthChecks("/health")`

## Phase 7: Verificación de compilación

### Verificación
- [x] 7.1 Ejecutar `dotnet build ../src/LoanMeri.slnx` — verificar sin errores ni warnings
- [x] 7.2 Verificar que no existe ningún archivo `Class1.cs` en `../src/LoanMeri.*/`
- [x] 7.3 Verificar que `/weatherforecast` retorna 404

## Phase 8: Pruebas básicas

### Pruebas manuales
- [x] 8.1 `dotnet run --project ../src/LoanMeri.API` — arranca sin errores
- [x] 8.2 Verificar logs en consola (formato `[HH:mm:ss] INF] message`)
- [x] 8.3 `curl http://localhost:5137/health` — retorna 200 con "Healthy"
- [x] 8.4 Verificar archivo `logs/loanmeri-{date}.log` creado

---

## Resumen de archivos

| Acción | Archivo |
|--------|---------|
| Delete | `../src/LoanMeri.Domain/Class1.cs` |
| Delete | `../src/LoanMeri.Application/Class1.cs` |
| Delete | `../src/LoanMeri.Infrastructure/Class1.cs` |
| Create | `../src/LoanMeri.Application/Common/ApplicationAssemblyMarker.cs` |
| Create | `../src/LoanMeri.Application/Queries/Ping/PingQuery.cs` |
| Create | `../src/LoanMeri.Application/Queries/Ping/PingHandler.cs` |
| Create | `../src/LoanMeri.API/Extensions/ApplicationServiceExtensions.cs` |
| Create | `../src/LoanMeri.API/Extensions/InfrastructureServiceExtensions.cs` |
| Create | `../src/LoanMeri.API/Extensions/ApiServiceExtensions.cs` |
| Modify | `../src/LoanMeri.API/appsettings.json` |
| Rewrite | `../src/LoanMeri.API/Program.cs` |

**Total: 3 eliminaciones, 6 creaciones, 2 modificaciones = 11 tareas**