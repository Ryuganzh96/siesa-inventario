# Research: decisiones técnicas

Cada decisión sigue el formato Decisión / Razón / Alternativas descartadas.

## 1. Arquitectura por capas (Clean Architecture ligera)

- **Decisión**: 4 proyectos: Dominio, Aplicación, Infraestructura, Api.
- **Razón**: aísla las reglas de negocio (lo más evaluado) de EF Core y HTTP; se prueban sin base
  de datos. Es el estándar esperado para un rol senior .NET.
- **Alternativas**: MVC clásico (las vistas las hace React, quedaría solo el controlador con
  lógica mezclada); proyecto único por carpetas (más rápido, pero las dependencias no se pueden
  forzar por compilación); arquitectura hexagonal/CQRS completa (sobredimensionada para 24 h).

## 2. Modelo de dominio rico vs. modelo anémico

- **Decisión**: entidades con setters privados y métodos de negocio (`Confirmar`, `Anular`,
  `RegistrarEntrada`, `RegistrarSalida`) que validan invariantes.
- **Razón**: las reglas viven en un solo lugar y son imposibles de saltar desde otra capa.
- **Alternativas**: servicios con entidades anémicas (reglas dispersas, difícil de probar).

## 3. Concurrencia sobre existencias

- **Decisión**: cada confirmación/anulación corre en una transacción que bloquea las filas de los
  productos involucrados con `SELECT … FOR UPDATE`, ordenadas por id (evita interbloqueos).
  Además, `CHECK (existencia >= 0)` en la tabla como última defensa.
- **Razón**: garantiza que dos ventas simultáneas no vendan la misma unidad; el orden fijo de
  bloqueo evita deadlocks; el CHECK protege aunque haya un error de código.
- **Alternativas**: concurrencia optimista con `xmin` (obliga a reintentos y la UX es peor en
  documentos con muchas líneas); aislamiento `Serializable` (más reintentos, más difícil de
  explicar); reservar stock en borrador (fuera de alcance).

## 4. Consecutivos sin huecos

- **Decisión**: tabla `consecutivos (tipo, ultimo_numero)` bloqueada con `FOR UPDATE` dentro de
  la misma transacción de confirmación.
- **Razón**: en un ERP los consecutivos deben ser continuos; si la confirmación falla, el número
  no se consume.
- **Alternativas**: secuencias de PostgreSQL (dejan huecos ante rollback); `MAX(numero)+1`
  (condición de carrera).

## 5. Valoración del inventario

- **Decisión**: costo promedio ponderado. `nuevoCosto = (exist × costo + cant × costoEntrada) /
  (exist + cant)`. Salidas por venta al costo promedio vigente (no lo cambian). Anulación de
  venta reingresa al costo guardado en la línea. Anulación de compra retira al costo de la
  compra; si la existencia queda en 0 el costo vuelve a 0; si el valor del inventario quedara
  negativo, la anulación se rechaza.
- **Razón**: método más usado en Colombia y en ERPs como Siesa; la reversión al costo original
  mantiene la trazabilidad contable.
- **Alternativas**: PEPS/FIFO (requiere capas de costo por lote, más complejo); costo estándar.

## 6. Terceros en una sola tabla

- **Decisión**: entidad `Tercero` con marcas `EsCliente` y `EsProveedor`; identificación única.
- **Razón**: en el ERP colombiano una misma empresa puede ser cliente y proveedor ("tercero");
  evita duplicar datos.
- **Alternativas**: tablas separadas `Cliente` y `Proveedor` (duplica identificación y datos).

## 7. Documento genérico en el dominio

- **Decisión**: clase base `DocumentoInventario<TLinea>` con estado, consecutivo y transiciones;
  `Compra` y `Venta` la heredan. En base de datos, tablas separadas.
- **Razón**: DRY en la máquina de estados; tablas separadas porque las líneas tienen campos
  distintos (la venta guarda costo y precio).
- **Alternativas**: tabla única de documentos con tipo (columnas nulas y reglas condicionales).

## 8. Kardex con referencia fuerte al documento

- **Decisión**: `movimientos_inventario` con `compra_id` y `venta_id` nulables y `CHECK` de que
  exactamente uno tenga valor; guarda saldo y costo promedio resultantes.
- **Razón**: integridad referencial real y consulta del kardex sin recalcular.
- **Alternativas**: referencia polimórfica (`tipo_documento` + `documento_id`) sin FK.

## 9. Sin MediatR ni AutoMapper

- **Decisión**: servicios de aplicación inyectados directamente y mapeo manual a DTOs.
- **Razón**: menos indirección, el flujo se lee de arriba abajo en la sustentación; el mapeo
  explícito evita errores silenciosos. (MediatR y AutoMapper además pasaron a licencia comercial.)
- **Alternativas**: MediatR (CQRS), AutoMapper/Mapster.

## 10. Errores como ProblemDetails

- **Decisión**: `ExcepcionDominio` (422/409), `RecursoNoEncontrado` (404) y validación (400) se
  traducen a `ProblemDetails` (RFC 9457) con un `IExceptionHandler` global.
- **Razón**: respuesta estándar que el frontend muestra al usuario tal cual.
- **Alternativas**: patrón Result en todas las capas (más código ceremonial en 24 h).

## 11. Pruebas de integración con PostgreSQL real

- **Decisión**: `WebApplicationFactory` contra una base `siesa_inventario_pruebas` local creada
  con migraciones al iniciar la suite.
- **Razón**: la concurrencia y los bloqueos solo se pueden probar con el motor real.
- **Alternativas**: Testcontainers (requiere Docker, no disponible); EF InMemory/SQLite (no
  soportan `FOR UPDATE` ni el comportamiento de PostgreSQL).

## 12. Frontend

- **Decisión**: Vite + React + TypeScript, React Router y TanStack Query; CSS propio sin librería
  de componentes.
- **Razón**: TanStack Query resuelve caché, estados de carga y refresco tras mutaciones con poco
  código; sin librería de UI se reduce el peso y las dependencias.
- **Alternativas**: Redux (excesivo); Material UI/Ant (curva y peso innecesarios para 6 pantallas).
