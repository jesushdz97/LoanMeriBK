# API Bootstrap Specification

## Purpose

Documentar la configuración de arranque de la API: registro de MediatR, Serilog, FluentValidation, y el endpoint de health check. Esta es lafoundation sobre la cual se construirán todas las features futuras.

## Requirements

### Requirement: Registro de MediatR con auto-descubrimiento

El sistema SHALL registrar MediatR en el contenedor DI usando `AddMediatR()` con el assembly de Application para auto-descubrimiento de handlers.

**Ubicación**: `Program.cs` en `LoanMeri.API`

**Rationale**: MediatR escaneará el assembly de Application buscando implementaciones de `IRequestHandler` y `IRequestHandler<TRequest, TResponse>` automáticamente.

#### Scenario: Registro exitoso de MediatR

- GIVEN la aplicación inicia
- WHEN `Program.cs` ejecuta `builder.Services.AddMediatR(Assembly.GetExecutingAssembly())`
- THEN el servicio se registra sin excepciones
- AND subsequent calls a `IMediator.Send()` funcionan correctamente

---

### Requirement: Registro de FluentValidation con auto-descubrimiento

El sistema SHALL registrar FluentValidation usando `RegisterValidatorsFromAssembly()` apuntando al assembly de Application.

**Rationale**: Todos los validadores en Application serán descubiertos y registrados automáticamente.

#### Scenario: Validadores descubiertos automáticamente

- GIVEN existe un validador `CreateLoanCommandValidator` en Application
- WHEN la aplicación inicia
- THEN `RegisterValidatorsFromAssembly` registra el validador
- AND MediatR puede usar `IValidationBehavior` (si se configura después)

---

### Requirement: Configuración de Serilog con Console y File sinks

El sistema SHALL configurar Serilog con dos sinks: Console y File.

**Console Sink**: Escribe todos los logs con timestamp, nivel, y mensaje formateado.

**File Sink**: Escribe logs a archivo configurable desde `appsettings.json`.

#### Scenario: Serilog escribe a consola

- GIVEN la aplicación inicia con Serilog configurado
- WHEN cualquier log se emite (ej: `Log.Information("API started")`)
- THEN la consola muestra el log con formato legible

#### Scenario: Serilog escribe a archivo

- GIVEN `appsettings.json` contiene sección `Serilog` con `WriteTo` configurado
- WHEN la aplicación inicia
- THEN se crea archivo de log en la ruta especificada
- AND logs de nivel Information, Warning, Error se escriben al archivo

---

### Requirement: Health check endpoint funcional

El sistema SHALL exponer un endpoint `/health` que responde con 200 OK cuando la aplicación está corriendo.

**Rationale**:health check es requerido para monitoreo en producción (K8s, Load Balancers).

#### Scenario: Health check responde OK

- GIVEN la API está corriendo
- WHEN un usuario o servicio ejecuta `GET /health`
- THEN la respuesta es `200 OK` con body `Healthy`

---

### Requirement: Eliminación del endpoint weatherforecast template

El endpoint weatherforecast del template .NET SHALL be eliminado.

#### Scenario: Endpoint template no existe

- GIVEN un cliente HTTP llama a `GET /weatherforecast`
- WHEN la API está corriendo
- THEN retorna `404 Not Found`

---

## Configuration Requirements

### Requirement: appsettings.json contiene sección Serilog

El archivo `appsettings.json` SHALL contener la sección `Serilog` con opciones configurables.

**Estructura esperada**:
```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information"
    },
    "WriteTo": [
      { "Name": "Console" },
      { "Name": "File", "Args": { "path": "logs/app.log" } }
    ]
  }
}
```

#### Scenario: Serilog lee configuración de appsettings

- GIVEN `appsettings.json` tiene sección Serilog válida
- WHEN la aplicación inicia
- THEN Serilog usa esos valores (nivel mínimo, paths de archivo)

---

## Non-Functional Requirements

| Requirement | Descripción |
|-------------|-------------|
| Puerto HTTP | 5137 |
| Puerto HTTPS | 7102 |
| OpenAPI/Swagger | Habilitado en `/swagger` |
| Logs | Console + File (ruta configurable) |

---

## MediatR Considerations (Principiante)

**Para el primer handler (primera feature)**:

1. Crear un Request/Command en Application (ej: `CreateLoanCommand : IRequest<Result<Guid>>`)
2. Crear el Handler que implemente `IRequestHandler<CreateLoanCommand, Result<Guid>>`
3. En el Handler, la lógica va en el método `Handle()`
4. El Controller solo hace: `var result = await mediator.Send(command);`

**No necesitas**:
- Pipeline behaviors por ahora (logging, validation)
- Policies de Polly
- Múltiples handlers para el mismo request

**El primer handler será un ejemplo didáctico** que mostrará el patrón completo.

---

## Success Criteria

- [ ] `dotnet run` arranca la API sin errores en consola
- [ ] Serilog escribe logs a consola (visible en terminal)
- [ ] Serilog escribe logs a archivo (verificar en `logs/app.log`)
- [ ] `GET /health` retorna 200 con `Healthy`
- [ ] `GET /weatherforecast` retorna 404