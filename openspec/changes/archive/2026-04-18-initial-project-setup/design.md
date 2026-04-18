# Design: Initial Project Setup — LoanMeri API

## Technical Approach

Implementar la fundación de la API usando Clean Architecture con 4 capas, centralizando toda la configuración de DI en el proyecto API mediante extension methods. El enfoque prioriza claridad para un desarrollador nuevo en MediatR, evitando abstracciones prematuras (sin proyecto Common, sin pipeline behaviors complejos).

```
┌─────────────────────────────────────────────────────────┐
│  LoanMeri.API (Composition Root)                        │
│  ├── Program.cs                                         │
│  ├── Extensions/                                        │
│  │   ├── ApplicationServiceExtensions.cs                 │
│  │   ├── InfrastructureServiceExtensions.cs              │
│  │   └── ApiServiceExtensions.cs                         │
│  └── Controllers/ (futuro)                              │
├─────────────────────────────────────────────────────────┤
│  LoanMeri.Application                                   │
│  ├── Commands/ (CreateLoanCommand, etc.)                │
│  ├── Queries/ (GetLoanByIdQuery, etc.)                  │
│  ├── Handlers/ (Command/Query handlers)                 │
│  ├── DTOs/ (Data Transfer Objects)                      │
│  └── Interfaces/ (ports que Infra implementa)           │
├─────────────────────────────────────────────────────────┤
│  LoanMeri.Domain                                        │
│  ├── Entities/ (Loan, Customer, etc.)                   │
│  ├── ValueObjects/ (Money, Email, etc.)                 │
│  └── Enums/ (LoanStatus, etc.)                          │
├─────────────────────────────────────────────────────────┤
│  LoanMeri.Infrastructure                                │
│  ├── Data/ (DbContext, Migrations)                      │
│  ├── Repositories/ (implementaciones concretas)         │
│  └── Services/ (servicios externos)                     │
└─────────────────────────────────────────────────────────┘
```

## Architecture Decisions

### Decision: Sin proyecto Common

**Choice**: Mantener 4 proyectos (Domain, Application, Infrastructure, API)
**Alternatives considered**: Agregar proyecto Common para compartir DTOs, Result pattern, Exceptions
**Rationale**: Usuario prefiere simplicidad. Las abstracciones compartidas se agregarán cuando surja duplicación real. Domain ya sirve como capa compartida natural.

### Decision: DI centralizada en API via Extension Methods

**Choice**: Crear archivos `*ServiceExtensions.cs` en API/Extensions/
**Alternatives considered**: DI en cada proyecto, usar Startup.cs legacy, Módulos de Autofac
**Rationale**: Extension methods mantienen Program.cs limpio y organizan la DI por capa. Es el patrón más común en .NET y fácil de entender. Sin contenedor IoC externo para mantener simplicidad.

### Decision: MediatR con auto-discovery por assembly

**Choice**: `AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(ApplicationAssemblyMarker).Assembly))`
**Alternatives considered**: Registro manual de cada handler, usar Assembly.GetExecutingAssembly()
**Rationale**: Auto-discovery evita registro manual. Usar un marker type en Application garantiza que se escanee el assembly correcto (no el de API).

### Decision: Primer handler didáctico como Ping

**Choice**: Crear `PingQuery` + `PingHandler` que retorne un string simple
**Alternatives considered**: Handler de negocio real (CreateLoan), sin handler de ejemplo
**Rationale**: Usuario es nuevo en MediatR. Un Ping mínimo demuestra el flujo completo sin complejidad de dominio. Se puede eliminar fácilmente después.

## Data Flow

```
HTTP Request (GET /api/ping)
       │
       ▼
   Controller (PingController)
       │
       │  await _mediator.Send(new PingQuery())
       ▼
     MediatR (routing)
       │
       ▼
   PingHandler.Handle(PingQuery)
       │
       │  return "Pong from LoanMeri!"
       ▼
   Response → HTTP 200 OK
```

## File Changes

| File | Action | Description |
|------|--------|-------------|
| `../src/LoanMeri.Domain/Class1.cs` | Delete | Placeholder del template |
| `../src/LoanMeri.Application/Class1.cs` | Delete | Placeholder del template |
| `../src/LoanMeri.Infrastructure/Class1.cs` | Delete | Placeholder del template |
| `../src/LoanMeri.API/Extensions/ApplicationServiceExtensions.cs` | Create | Registra MediatR y FluentValidation |
| `../src/LoanMeri.API/Extensions/InfrastructureServiceExtensions.cs` | Create | Registra EF Core (preparado para futuro) |
| `../src/LoanMeri.API/Extensions/ApiServiceExtensions.cs` | Create | Registra Controllers, Swagger, Health Check |
| `../src/LoanMeri.API/Program.cs` | Rewrite | Usar extension methods, eliminar weatherforecast, configurar Serilog |
| `../src/LoanMeri.API/appsettings.json` | Modify | Agregar sección Serilog |
| `../src/LoanMeri.Application/Common/ApplicationAssemblyMarker.cs` | Create | Marker type para auto-discovery de MediatR |
| `../src/LoanMeri.Application/Queries/Ping/PingQuery.cs` | Create | Query didáctico (ejemplo para principiante) |
| `../src/LoanMeri.Application/Queries/Ping/PingHandler.cs` | Create | Handler didáctico (ejemplo para principiante) |

## Interfaces / Contracts

### Marker Type para MediatR (ApplicationAssemblyMarker)

```csharp
// src/LoanMeri.Application/Common/ApplicationAssemblyMarker.cs
namespace LoanMeri.Application.Common;

/// <summary>
/// Marker class para que MediatR encuentre el assembly de Application.
/// No contiene lógica, solo sirve como referencia de assembly.
/// </summary>
public sealed class ApplicationAssemblyMarker { }
```

### Extension Methods Pattern

```csharp
// src/LoanMeri.API/Extensions/ApplicationServiceExtensions.cs
using System.Reflection;
using FluentValidation;
using MediatR;
using LoanMeri.Application.Common;

namespace LoanMeri.API.Extensions;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // MediatR: escanea el assembly de Application buscando handlers
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(ApplicationAssemblyMarker).Assembly));

        // FluentValidation: registra todos los validators del assembly
        services.AddValidatorsFromAssembly(typeof(ApplicationAssemblyMarker).Assembly);

        return services;
    }
}
```

```csharp
// src/LoanMeri.API/Extensions/InfrastructureServiceExtensions.cs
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
```

```csharp
// src/LoanMeri.API/Extensions/ApiServiceExtensions.cs
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace LoanMeri.API.Extensions;

public static class ApiServiceServiceExtensions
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
```

### Ejemplo Didáctico: Ping Query + Handler

```csharp
// src/LoanMeri.Application/Queries/Ping/PingQuery.cs
using MediatR;

namespace LoanMeri.Application.Queries.Ping;

/// <summary>
/// Query simple para verificar que MediatR funciona.
/// IRequest<string> significa: "esta request retorna un string"
/// </summary>
public record PingQuery : IRequest<string>;
```

```csharp
// src/LoanMeri.Application/Queries/Ping/PingHandler.cs
using MediatR;

namespace LoanMeri.Application.Queries.Ping;

/// <summary>
/// Handler que procesa PingQuery.
/// IRequestHandler<PingQuery, string> significa:
///   - Recibe PingQuery como input
///   - Retorna string como output
/// </summary>
public class PingHandler : IRequestHandler<PingQuery, string>
{
    public Task<string> Handle(PingQuery request, CancellationToken cancellationToken)
    {
        // La lógica va aquí. En este caso, solo retornamos un string.
        return Task.FromResult("Pong from LoanMeri!");
    }
}
```

### Program.cs Final (estructura)

```csharp
using LoanMeri.API.Extensions;
using Serilog;

// Serilog: configurar ANTES del builder
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    Log.Information("Starting LoanMeri API...");

    var builder = WebApplication.CreateBuilder(args);

    // Serilog: reemplazar el logger por defecto
    builder.Host.UseSerilog((context, services, configuration) =>
        configuration.ReadFrom.Configuration(context.Configuration));

    // DI: usar extension methods (limpio y organizado)
    builder.Services.AddApplicationServices();
    builder.Services.AddInfrastructureServices(builder.Configuration);
    builder.Services.AddApiServices();

    var app = builder.Build();

    // Middleware pipeline
    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
    }

    app.UseHttpsRedirection();
    app.UseAuthorization();

    // Endpoints
    app.MapHealthChecks("/health");
    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
```

## Testing Strategy

| Layer | What to Test | Approach |
|-------|-------------|----------|
| Unit | PingHandler retorna "Pong" | Test directo del handler (sin MediatR) |
| Integration | MediatR resuelve PingQuery correctamente | `WebApplicationFactory` para test de endpoint |
| E2E | `GET /api/ping` retorna 200 | HTTP client contra API levantada |

**Nota**: Tests se agregarán cuando se implemente la primera feature de negocio. Este cambio es puramente de configuración.

## Configuration: appsettings.json con Serilog

```json
{
  "Serilog": {
    "Using": [ "Serilog.Sinks.Console", "Serilog.Sinks.File" ],
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning",
        "Microsoft.AspNetCore": "Warning",
        "Microsoft.Hosting.Lifetime": "Information",
        "System": "Warning"
      }
    },
    "WriteTo": [
      {
        "Name": "Console",
        "Args": {
          "outputTemplate": "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}"
        }
      },
      {
        "Name": "File",
        "Args": {
          "path": "logs/loanmeri-.log",
          "rollingInterval": "Day",
          "retainedFileCountLimit": 30,
          "outputTemplate": "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}"
        }
      }
    ],
    "Enrich": [ "FromLogContext", "WithMachineName", "WithThreadId" ]
  },
  "AllowedHosts": "*"
}
```

## .NET 10 Preview — Consideraciones y Mitigaciones

### Problema 1: MediatR 11.x y .NET 10

**Issue**: MediatR 11.0.0 puede no tener target explícito para .NET 10.
**Mitigación**: La package `MediatR` es .NET Standard 2.0/2.1, funciona en .NET 10. Si hay warning NU1608, agregar `<NoWarn>NU1608</NoWarn>` en el .csproj.
**Verificación**: `dotnet build` debe compilar sin errores.

### Problema 2: Serilog.AspNetCore 10.x con .NET 10

**Issue**: Serilog.AspNetCore 10.0.0 está targeteado para .NET 8, puede mostrar warnings.
**Mitigación**: Serilog.AspNetCore es compatible con .NET 10 por ser netstandard2.0. Si hay warnings, se pueden ignorar.
**Verificación**: Verificar que los logs aparecen en consola y archivo.

### Problema 3: OpenAPI nativo (reemplaza Swashbuckle)

**Issue**: .NET 10 usa `Microsoft.AspNetCore.OpenApi` en lugar de Swashbuckle. La UI es diferente.
**Mitigación**: La documentación OpenAPI está en `/openapi/v1.json`. Para UI, usar herramienta externa o esperar que .NET 10 incluya UI nativa.
**Verificación**: `GET /openapi/v1.json` retorna JSON válido.

### Problema 4: FluentValidation con .NET 10

**Issue**: FluentValidation.AspNetCore tiene desacoplamiento en .NET 10. Se usa solo FluentValidation.
**Mitigación**: Registrar con `AddValidatorsFromAssembly()` y usar manualmente o con pipeline behavior (futuro).
**Verificación**: Validators se registran sin excepciones.

### Problema 5: EF Core 10.0.6 Preview

**Issue**: EF Core 10 es preview. APIs pueden cambiar.
**Mitigación**: EF Core se configura solo cuando se cree el primer DbContext. Por ahora está comentado en InfrastructureServiceExtensions.
**Verificación**: Compilación exitosa del proyecto Infrastructure.

## Migration / Rollout

**No migration required**. Este cambio es puramente de configuración y limpieza:
1. Eliminar archivos placeholder (Class1.cs)
2. Eliminar endpoint template (weatherforecast)
3. Agregar extension methods para DI
4. Configurar Serilog
5. Agregar Ping query didáctico

**Rollback**: `git checkout` al commit anterior. No hay datos ni estado que migrar.

## Open Questions

- [ ] ¿Se debe agregar Swagger UI ahora o esperar a que .NET 10 lo incluya nativamente?
- [ ] ¿El Ping query se elimina después de verificar que MediatR funciona, o se mantiene como documentación viva?
- [ ] ¿Se configura CORS para LoanFE ahora o se espera al primer endpoint real?

