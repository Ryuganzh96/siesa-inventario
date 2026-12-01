# Implementation Plan: Inventario, compras y ventas

**Branch**: `main` | **Date**: 2026-12-01 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/001-inventario-compras-ventas/spec.md`

## Summary

Sistema web para gestionar productos, terceros (clientes/proveedores), compras y ventas con
inventario valorizado por **costo promedio ponderado** y **kardex** inmutable. Las compras y
ventas son documentos con ciclo Borrador → Confirmado → Anulado; solo los documentos confirmados
mueven inventario y las anulaciones generan movimientos de reversión. Backend .NET 10 en cuatro
capas (Dominio, Aplicación, Infraestructura, Api) sobre PostgreSQL; frontend React + TypeScript.
La consistencia ante concurrencia se garantiza con transacciones y bloqueo pesimista de filas
(`SELECT … FOR UPDATE`) más restricciones `CHECK` en la base de datos.

## Technical Context

**Language/Version**: C# 14 / .NET 10 (SDK fijado en `global.json`); TypeScript 5 / React 19

**Primary Dependencies**: ASP.NET Core Web API (controladores), EF Core 10 + Npgsql,
Swashbuckle/OpenAPI; Vite, React Router, TanStack Query

**Storage**: PostgreSQL 19 local (base `siesa_inventario`), esquema con migraciones de EF Core

**Testing**: xUnit + FluentAssertions-like asserts nativos de xUnit; pruebas unitarias de dominio
y pruebas de integración contra PostgreSQL real (base `siesa_inventario_pruebas`)

**Target Platform**: Ejecución local en Windows (navegador moderno)

**Project Type**: Aplicación web (API REST + SPA)

**Performance Goals**: Operaciones interactivas < 1 s con cientos de productos y miles de
movimientos

**Constraints**: Existencia nunca negativa; atomicidad de cada confirmación/anulación;
valores monetarios en `decimal`

**Scale/Scope**: 1 empresa, 1 bodega, ~6 pantallas, ~20 endpoints

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Principio | Cumplimiento en el diseño | Estado |
|-----------|---------------------------|--------|
| I. Capas con dependencias hacia el dominio | 4 proyectos; `Dominio` sin referencias; interfaces en `Aplicacion`; EF solo en `Infraestructura` | ✅ |
| II. SOLID y código limpio | Un servicio por agregado; inyección por constructor; sin MediatR ni AutoMapper (ver research) | ✅ |
| III. Reglas en el dominio | Entidades con constructores/métodos que validan; stock solo cambia vía `Producto.RegistrarEntrada/Salida` invocado por documentos | ✅ |
| IV. Pruebas de reglas críticas | Unitarias de dominio + integración para concurrencia y transacciones | ✅ |
| V. Simplicidad | Sin auth, sin multi-bodega, sin impuestos; supuestos en spec y DECISIONES | ✅ |

**Re-check post-diseño**: ✅ sin violaciones; no se requiere Complexity Tracking.

## Project Structure

### Documentation (this feature)

```text
specs/001-inventario-compras-ventas/
├── plan.md              # Este archivo
├── research.md          # Decisiones técnicas y alternativas
├── data-model.md        # Entidades, relaciones, diagrama ER y transiciones
├── quickstart.md        # Escenarios de validación de punta a punta
├── contracts/api.md     # Contrato de la API REST
└── tasks.md             # Generado por /speckit-tasks
```

### Source Code (repository root)

```text
backend/
├── SiesaInventario.slnx
├── src/
│   ├── SiesaInventario.Dominio/          # Entidades, enums, excepciones de dominio, reglas
│   │   ├── Comun/                        # EntidadBase, ExcepcionDominio
│   │   ├── Productos/                    # Producto
│   │   ├── Terceros/                     # Tercero
│   │   ├── Documentos/                   # DocumentoInventario<TLinea>, EstadoDocumento
│   │   ├── Compras/                      # Compra, LineaCompra
│   │   ├── Ventas/                       # Venta, LineaVenta
│   │   └── Inventario/                   # MovimientoInventario, TipoMovimiento
│   ├── SiesaInventario.Aplicacion/       # Casos de uso, DTOs, puertos
│   │   ├── Abstracciones/                # IRepositorios, IUnidadDeTrabajo, IReloj, IConsecutivos
│   │   ├── Productos/ Terceros/ Compras/ Ventas/ Inventario/
│   │   └── DependencyInjection.cs
│   ├── SiesaInventario.Infraestructura/  # EF Core, repositorios, migraciones, semilla
│   │   ├── Persistencia/                 # InventarioDbContext, Configuraciones/
│   │   ├── Repositorios/
│   │   ├── Migraciones/
│   │   └── DependencyInjection.cs
│   └── SiesaInventario.Api/              # Controladores, manejo de errores, Program.cs
└── tests/
    ├── SiesaInventario.Dominio.Pruebas/        # Unitarias de reglas de negocio
    └── SiesaInventario.Integracion.Pruebas/    # API + PostgreSQL (concurrencia, transacciones)

frontend/
├── src/
│   ├── api/            # Cliente HTTP tipado y tipos de la API
│   ├── componentes/    # Tabla, formularios, mensajes de error, layout
│   ├── paginas/        # Inicio, Productos, Kardex, Terceros, Compras, Ventas
│   └── main.tsx
└── package.json
```

**Structure Decision**: Aplicación web con `backend/` (.NET, 4 capas + 2 proyectos de pruebas) y
`frontend/` (Vite). La separación por capas responde al Principio I; dentro de cada capa se
organiza por funcionalidad (vertical) para que cada caso de uso sea fácil de ubicar y explicar.

## Complexity Tracking

No aplica: el Constitution Check no tiene violaciones.
