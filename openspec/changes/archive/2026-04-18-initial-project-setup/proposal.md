# Proposal: Initial Project Setup — LoanMeri API

## Intent

Crear la fundación de la API backend .NET con Clean Architecture que servirá como backend para el frontend Angular LoanFE ya existente. Documentar y estabilizar la estructura base creada (4 proyectos, librerías instaladas, referencias configuradas) para tener un punto de partida sólido antes de implementar funcionalidad.

## Scope

### In Scope
- Estructura de 4 proyectos .NET (Domain, Application, Infrastructure, API) — ya creada, requiere limpieza
- Configuración de MediatR en Program.cs con registro automático de handlers
- Configuración de Serilog (console + file sinks) en Program.cs
- Configuración de FluentValidation con registro automático
- Eliminación de placeholders `Class1.cs` en los 4 proyectos
- Eliminación del endpoint `/weatherforecast` del template
- Health check endpoint básico (`/health`) para monitoreo

### Out of Scope
- Entidades de dominio (Préstamo, Cliente, etc.) — futuro
- Endpoints de negocio — futuro
- Proyecto de tests — se creará cuando haya lógica que probar
- Base de datos y migraciones EF Core — se configurará con la primera entidad
- Configuración de CORS para LoanFE — se configurará al primer consumo del frontend
- JWT / Autenticación — futuro

## Capabilities

### New Capabilities
- `project-structure`: Estructura base del proyecto .NET con Clean Architecture (4 proyectos, referencias, configuración DI)
- `api-bootstrap`: Configuración de arranque de la API (MediatR, Serilog, FluentValidation, health check)

### Modified Capabilities
- None

## Approach

Consolidar la estructura ya creada removiendo artefactos del template y configurando los paquetes instalados en el pipeline DI:

1. Limpiar `Class1.cs` de cada proyecto y el endpoint weatherforecast
2. Registrar MediatR en Program.cs con `Assembly.GetExecutingAssembly()` para auto-descubrimiento
3. Registrar FluentValidation con `RegisterValidatorsFromAssembly`
4. Configurar Serilog con `WriteTo.Console()` y `WriteTo.File()` con path configurable
5. Agregar `MapHealthCheck()` como primer endpoint propio
6. Verificar compilación exitosa tras cada cambio

Dependencies: Domain → sin deps | Application → Domain | Infrastructure → Domain | API → Application + Infrastructure + Domain

## Affected Areas

| Area | Impact | Description |
|------|--------|-------------|
| `../src/LoanMeri.Domain/Class1.cs` | Removed | Placeholder del template |
| `../src/LoanMeri.Application/Class1.cs` | Removed | Placeholder del template |
| `../src/LoanMeri.Infrastructure/Class1.cs` | Removed | Placeholder del template |
| `../src/LoanMeri.API/Program.cs` | Modified | Config MediatR, Serilog, FluentValidation, health check |
| `../src/LoanMeri.API/appsettings.json` | Modified | Agregar sección Serilog con paths configurables |

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| .NET 10.0 es preview — posible inestabilidad | Medium | Compilar y verificar tras cada cambio; seguir nightly builds |
| MediatR 11.x — usuario no tiene experiencia previa | Medium | Documentar patrón CQRS básico en specs; primer handler será ejemplo didáctico |
| Sin proyecto de tests — sin TDD por ahora | Low | Cambio es puramente de configuración (no lógica de negocio); tests se agregan con primera feature |

## Rollback Plan

Revertir a commit antes de la limpieza y configuración. Todos los cambios son no-destructivos (remover placeholders y configurar DI). Git checkout del commit anterior restaura el estado.

## Dependencies

- .NET 10.0 SDK (ya instalado)
- NuGet packages ya instalados (MediatR, FluentValidation, EF Core, Serilog)
- LoanFE (frontend Angular existente, sin cambios en este cambio)

## Success Criteria

- [ ] `dotnet build` exitoso sin warnings
- [ ] `dotnet run` arranca la API sin errores en consola
- [ ] Serilog escribe logs a consola y archivo
- [ ] `GET /health` responde 200
- [ ] Sin archivos `Class1.cs` placeholder en el proyecto
- [ ] Sin endpoint `/weatherforecast` en la API