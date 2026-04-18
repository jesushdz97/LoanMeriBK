# Project Structure Specification

## Purpose

Define la estructura base del proyecto .NET con Clean Architecture de 4 capas (Domain, Application, Infrastructure, API). Esta especificación documenta la arquitectura ya creada y establece las convenciones que todo nuevo código debe seguir.

## Requirements

### Requirement: Proyecto Domain — Sin dependencias externas

El proyecto `LoanMeri.Domain` SHALL be a class library sin dependencias hacia otros proyectos del mismo solución. Solo puede depender de paquetes NuGet que no tengan dependencias de infraestructura (e.g., `System`, `Collections`).

**Rationale**: Domain contiene las entidades y reglas de negocio. No debe conocer implementaciones concretas.

#### Scenario: Compilación exitosa del proyecto Domain

- GIVEN un nuevo developer ejecuta `dotnet build ../src/LoanMeri.Domain/LoanMeri.Domain.csproj`
- WHEN el comando termina
- THEN el proyecto compila sin errores ni warnings
- AND referencias incluye solo `netstandard2.0` o `netX.X`

---

### Requirement: Proyecto Application — Referencia a Domain

El proyecto `LoanMeri.Application` SHALL referenciar únicamente a `LoanMeri.Domain`. NO debe referenciar a Infrastructure ni a API. Solo puede usar paquetes de MediatR, FluentValidation, y librerías de validación.

**Rationale**: Application contiene Commands y Queries (patrón CQRS via MediatR). Debe mantenerse limpio de implementaciones de infraestructura.

#### Scenario: Compilación exitosa del proyecto Application

- GIVEN un nuevo developer ejecuta `dotnet build ../src/LoanMeri.Application/LoanMeri.Application.csproj`
- WHEN el comando termina
- THEN el proyecto compila sin errores
- AND referencias incluye `LoanMeri.Domain` y paquetes NuGet (MediatR, FluentValidation)

---

### Requirement: Proyecto Infrastructure — Referencia a Domain

El proyecto `LoanMeri.Infrastructure` SHALL referenciar a `LoanMeri.Domain` y contendrá implementaciones concretas: DbContext de EF Core, repositorios, servicios externos.

**Rationale**: Infrastructure implementa los puertos (interfaces) definidos en Domain/Application.

#### Scenario: Compilación exitosa del proyecto Infrastructure

- GIVEN un nuevo developer ejecuta `dotnet build ../src/LoanMeri.Infrastructure/LoanMeri.Infrastructure.csproj`
- WHEN el comando termina
- THEN el proyecto compila sin errores
- AND referencias incluye `LoanMeri.Domain`, EF Core, y otros paquetes de infraestructura

---

### Requirement: Proyecto API — Punto de entrada

El proyecto `LoanMeri.API` SHALL referenciar a Application, Infrastructure, y Domain. Es el único proyecto con capacidad de exponer endpoints HTTP.

**Rationale**: API es el adaptador primario que recibe requests HTTP y las transforma en Commands/Queries para MediatR.

#### Scenario: Compilación exitosa del proyecto API

- GIVEN un nuevo developer ejecuta `dotnet build ../src/LoanMeri.API/LoanMeri.API.csproj`
- WHEN el comando termina
- THEN el proyecto compila sin errores
- ANDReferencias incluye `LoanMeri.Application`, `LoanMeri.Infrastructure`, `LoanMeri.Domain`

---

### Requirement: Eliminación de placeholders Class1.cs

Los archivos `Class1.cs` SHALL be eliminado de todos los proyectos (Domain, Application, Infrastructure).

**Rationale**: Los placeholders del template .NET deben ser removidos para evitar confusión y representar código real.

#### Scenario: Placeholders eliminados

- GIVEN un developer inspecciona el sistema de archivos
- WHEN busca archivos `Class1.cs` en `../src/LoanMeri.*/`
- THEN no encuentra ningún archivo con ese nombre

---

### Requirement: Sin endpoint weatherforecast

El endpoint `/weatherforecast` incluido en el template .NET SHALL be eliminado.

**Rationale**: El template incluye un ejemplo que no es parte del dominio del negocio.

#### Scenario: Endpoint weatherforecast no existe

- GIVEN un developer navega a `http://localhost:5137/weatherforecast`
- WHEN la API está corriendo
- THEN retorna 404 Not Found

---

## Non-Functional Requirements

| Requirement | Descripción |
|-------------|-------------|
| Target Framework | .NET 10.0 (preview) — compilar y verificar en cada cambio |
| Nullable reference types |_ENABLED en todos los proyectos |
| Implicit usings | Habilitado en todos los proyectos |
| Formato solución | `.slnx` (formato moderno de VS/VS Code) |

---

## MediatR Considerations (Principiante)

**Concepto básico**: MediatR implementa el patrón Mediator. En lugar de que el Controller llame directamente a un servicio, envía un "mensaje" (Request o Command) al MediatR, quien lo rutea al Handler correspondiente.

**Flujo simplificado**:
```
HTTP Request → Controller → IRequest (mensaje) → MediatR → Handler → Response
```

**Para principiantes**:
- Un Request es una pregunta (ej: `GetLoanByIdRequest`)
- Un Command es una acción que modifica estado (ej: `CreateLoanCommand`)
- El Handler contiene la lógica de negocio
- NO necesitas entender pipeline behaviors por ahora

---

## Success Criteria

- [ ] `dotnet build ../src/LoanMeri.slnx` exitoso sin warnings
- [ ] Ningún archivo `Class1.cs` existe en los proyectos
- [ ] Endpoint `/weatherforecast` responde 404
- [ ] Diagramade dependencias: Domain ← Application ← Infrastructure y todos ← API