# Tasks: Inventario, compras y ventas

**Input**: plan.md, data-model.md, contracts/api.md, research.md
**Formato**: `[ID] [P?] [Historia] Descripción` — `[P]` = paralelizable (archivos distintos).
Cada tarea (o grupo pequeño) termina en un commit.

## Phase 1: Setup

- [ ] T001 Crear solución `backend/SiesaInventario.slnx`, `global.json` (.NET 10) y los 4 proyectos de capas con sus referencias
- [ ] T002 [P] Crear proyectos de pruebas `SiesaInventario.Dominio.Pruebas` e `SiesaInventario.Integracion.Pruebas` (xUnit)
- [ ] T003 [P] Crear frontend con Vite + React + TypeScript en `frontend/`

## Phase 2: Foundational (bloquea todas las historias)

- [ ] T004 `Dominio/Comun`: `EntidadBase`, `ExcepcionDominio`, `Guardas` de validación
- [ ] T005 `Aplicacion/Abstracciones`: `IUnidadDeTrabajo`, `IReloj`, `IGeneradorConsecutivos`, `RecursoNoEncontradoException`, `ConflictoException`
- [ ] T006 `Infraestructura`: `InventarioDbContext`, conexión Npgsql, `UnidadDeTrabajo`, `RelojSistema`
- [ ] T007 `Api`: `Program.cs`, OpenAPI/Swagger, CORS para el frontend, `ManejadorExcepciones` → ProblemDetails

## Phase 3: US1 Catálogo de productos (P1)

- [ ] T008 [US1] Entidad `Producto` con invariantes y operaciones de inventario (entrada, salida, reversiones, costo promedio)
- [ ] T009 [P] [US1] Pruebas unitarias de `Producto` (costo promedio ponderado, salida sin stock, reversiones, valor negativo)
- [ ] T010 [US1] Configuración EF de `Producto` (CHECK existencia >= 0) + repositorio
- [ ] T011 [US1] `ServicioProductos` + DTOs
- [ ] T012 [US1] `ProductosController`

## Phase 4: US5 Terceros (P2, requerido por compras/ventas)

- [ ] T013 [US5] Entidad `Tercero` + pruebas unitarias
- [ ] T014 [US5] Configuración EF, repositorio, `ServicioTerceros`, `TercerosController`

## Phase 5: US2 Compras (P1)

- [ ] T015 [US2] `DocumentoInventario<TLinea>` (estados, líneas, transiciones) y `MovimientoInventario`
- [ ] T016 [US2] Entidades `Compra`/`LineaCompra` con `Confirmar` y `Anular`
- [ ] T017 [P] [US2] Pruebas unitarias de compras (transiciones, inmutabilidad, anulación bloqueada)
- [ ] T018 [US2] Configuración EF de documentos, kardex y consecutivos + migración inicial
- [ ] T019 [US2] Repositorio con bloqueo `FOR UPDATE` de productos y generador de consecutivos
- [ ] T020 [US2] `ServicioCompras` (crear, editar, eliminar, confirmar, anular) + `ComprasController`

## Phase 6: US3 Ventas (P1)

- [ ] T021 [US3] Entidades `Venta`/`LineaVenta` (validación de stock de todas las líneas, costo capturado)
- [ ] T022 [P] [US3] Pruebas unitarias de ventas
- [ ] T023 [US3] `ServicioVentas` + `VentasController`
- [ ] T024 [US3] Pruebas de integración: flujo completo y concurrencia de dos ventas simultáneas

## Phase 7: US4 Kardex y resumen (P2)

- [ ] T025 [US4] Consultas de kardex por producto y resumen de inventario + endpoints
- [ ] T026 [US4] Datos de ejemplo (semilla) en desarrollo

## Phase 8: Frontend

- [ ] T027 Cliente HTTP tipado, layout y navegación
- [ ] T028 [P] Página Productos (lista, formulario, activar/inactivar)
- [ ] T029 [P] Página Terceros
- [ ] T030 Páginas Compras y Ventas (lista, formulario de líneas, confirmar/anular)
- [ ] T031 Página Kardex e Inicio (resumen)

## Phase 9: Polish

- [ ] T032 `README.md` (pasos para levantar, qué funciona, pendientes)
- [ ] T033 `DECISIONES.md` (planteamiento, esquema, reglas, decisiones, supuestos, uso de IA)
- [ ] T034 Verificación final: `dotnet test`, build del frontend, quickstart manual

## Dependencias

Setup → Foundational → US1 → US5 → US2 → US3 → US4 → Frontend → Polish.
Las pruebas unitarias de cada entidad pueden escribirse en paralelo con su configuración EF.
