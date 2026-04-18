# LoanMeri API

Backend .NET para sistema de gestión de préstamos.

## Estructura del Proyecto (Clean Architecture)

```
LoanBK/
├── src/
│   ├── LoanMeri.API          # API REST ( ASP.NET Core )
│   ├── LoanMeri.Application # Capa de aplicación ( MediatR, CQRS )
│   ├── LoanMeri.Domain      # Entidades y reglas de dominio
│   └── LoanMeri.Infrastructure# Acceso a datos ( EF Core )
├── openspec/                 # Documentación SDD
└── .gitignore
```

## Tecnologías

- .NET 10
- ASP.NET Core
- MediatR (CQRS)
- Entity Framework Core
- Serilog (Logging)
- FluentValidation
- OpenAPI / Swagger

## Cómo ejecutar

```bash
dotnet run --project src/LoanMeri.API
```

La API estará disponible en `http://localhost:5000` (Swagger: `http://localhost:5000/swagger`)

## Cómo construir

```bash
dotnet build
```

## Cómo limpiar build

```bash
dotnet clean
```