# Siesa Inventario Constitution

## Core Principles

### I. Arquitectura por capas con dependencias hacia el dominio
El backend se organiza en cuatro proyectos: `Dominio`, `Aplicacion`, `Infraestructura` y `Api`.
- `Dominio` MUST NOT depender de ningún otro proyecto ni de frameworks (sin EF Core, sin ASP.NET).
- `Aplicacion` depende solo de `Dominio` y define las interfaces (puertos) que necesita
  (repositorios, unidad de trabajo, reloj).
- `Infraestructura` implementa esas interfaces con EF Core + PostgreSQL.
- `Api` solo traduce HTTP ↔ casos de uso; MUST NOT contener reglas de negocio.

Razón: las reglas de negocio quedan aisladas, se prueban sin base de datos y la persistencia
puede cambiar sin tocar el núcleo.

### II. Principios SOLID y código limpio
- Cada clase tiene una sola responsabilidad (un servicio por agregado/caso de uso).
- Las dependencias se inyectan por constructor contra abstracciones (inversión de dependencias).
- Métodos cortos, nombres expresivos, sin números mágicos ni código comentado.
- Complejidad adicional (patrones, librerías) MUST justificarse en `DECISIONES.md`.

Razón: el código será sustentado en vivo; debe poder explicarse línea por línea.

### III. Reglas de negocio en el dominio, protegidas por invariantes
- Las entidades MUST validar sus invariantes en constructores y métodos (no setters públicos).
- Las violaciones de reglas lanzan excepciones de dominio con mensajes claros en español,
  que la API traduce a `ProblemDetails` (HTTP 400/404/409/422).
- El stock MUST NOT modificarse directamente: todo cambio de existencias ocurre mediante un
  movimiento de inventario (kardex) generado por un documento.
- Un documento confirmado MUST NOT editarse; solo puede anularse, lo que genera movimientos
  de reversión.

Razón: un ERP vive de la trazabilidad; cada unidad de inventario debe poder explicarse.

### IV. Pruebas automatizadas de las reglas críticas (NO NEGOCIABLE)
- Toda regla de negocio crítica (stock insuficiente, costo promedio ponderado, transiciones de
  estado, anulaciones, validaciones de cantidades/precios) MUST tener pruebas unitarias xUnit.
- Las operaciones que tocan concurrencia o transacciones SHOULD tener pruebas de integración
  contra PostgreSQL.
- Ninguna tarea se considera terminada si `dotnet test` falla.

Razón: el enunciado evalúa explícitamente las pruebas de las reglas críticas.

### V. Simplicidad y alcance acotado (YAGNI)
- Se prefiere un sistema pequeño que funcione bien a uno grande a medias.
- Fuera de alcance: autenticación, multiempresa, mensajería, despliegue en la nube.
- Supuestos de negocio (una bodega, una moneda) MUST documentarse en `DECISIONES.md`.

Razón: el plazo es de 24 horas y el enunciado prioriza calidad sobre cantidad.

## Restricciones técnicas

- Backend: .NET 10 (fijado con `global.json`), ASP.NET Core Web API, EF Core con Npgsql.
- Frontend: React + TypeScript (Vite).
- Base de datos: PostgreSQL, esquema gestionado con migraciones de EF Core.
- Montos monetarios en `decimal` (`numeric` en PostgreSQL); nunca `double`/`float`.
- Todo el código (clases, métodos, variables, rutas, mensajes) se escribe en español,
  salvo palabras reservadas y convenciones de frameworks.
- El sistema MUST levantarse en local siguiendo únicamente los pasos del `README.md`.

## Flujo de trabajo

- Metodología Spec Kit: constitución → especificación → aclaraciones → plan → tareas →
  implementación. Cada artefacto queda versionado en `specs/`.
- Commits pequeños y frecuentes, uno por cambio relevante, con mensajes en español siguiendo
  Conventional Commits (`feat:`, `fix:`, `test:`, `docs:`, `chore:`, `refactor:`).
- El código generado con IA MUST ser revisado por el desarrollador antes de cada commit; los
  errores detectados en la IA se registran en `DECISIONES.md`.

## Governance

Esta constitución prevalece sobre cualquier otra práctica del proyecto. Toda especificación,
plan y tarea MUST verificar su cumplimiento; cualquier desviación se justifica por escrito en
`DECISIONES.md`. Las enmiendas se registran en este archivo incrementando la versión
semántica (MAJOR: se elimina o redefine un principio; MINOR: se agrega un principio o sección;
PATCH: aclaraciones de redacción).

**Version**: 1.0.0 | **Ratified**: 2026-12-01 | **Last Amended**: 2026-12-01
