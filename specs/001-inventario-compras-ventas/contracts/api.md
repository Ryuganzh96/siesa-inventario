# Contrato de la API REST

Base: `http://localhost:5080/api`. JSON con nombres en camelCase. Los errores siguen
`ProblemDetails` (RFC 9457): `{ "title", "status", "detail", "errors"? }`.

| Código | Cuándo |
|--------|--------|
| 400 | Datos de entrada inválidos (formato, campos obligatorios) |
| 404 | Recurso inexistente |
| 409 | Conflicto de unicidad (código o identificación repetidos) |
| 422 | Regla de negocio violada (stock insuficiente, estado inválido…) |

## Productos

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/productos?buscar=&soloActivos=` | Lista productos |
| GET | `/productos/{id}` | Detalle |
| POST | `/productos` | Crea `{ codigo, nombre, unidadMedida, precioVenta, stockMinimo }` → 201 |
| PUT | `/productos/{id}` | Actualiza nombre, unidad, precio y stock mínimo (el código no cambia) |
| POST | `/productos/{id}/inactivar` | Inactiva |
| POST | `/productos/{id}/activar` | Reactiva |
| GET | `/productos/{id}/kardex` | Movimientos en orden cronológico |

Respuesta de producto:
`{ id, codigo, nombre, unidadMedida, precioVenta, stockMinimo, existencia, costoPromedio,
valorInventario, bajoStockMinimo, activo }`

## Terceros

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/terceros?rol=cliente\|proveedor&buscar=` | Lista |
| GET | `/terceros/{id}` | Detalle |
| POST | `/terceros` | `{ identificacion, nombre, correo?, telefono?, esCliente, esProveedor }` → 201 |
| PUT | `/terceros/{id}` | Actualiza |

## Compras y ventas

Mismo contrato para `/compras` y `/ventas`. El tercero es `terceroId` (debe ser proveedor en compras
y cliente en ventas) y cada línea usa `valorUnitario` (costo en compras, precio en ventas).

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/compras?estado=` | Lista resumida |
| GET | `/compras/{id}` | Detalle con líneas |
| POST | `/compras` | Crea en Borrador `{ terceroId, observaciones?, lineas: [{ productoId, cantidad, valorUnitario }] }` → 201 |
| PUT | `/compras/{id}` | Reemplaza encabezado y líneas (solo Borrador) |
| DELETE | `/compras/{id}` | Elimina (solo Borrador) → 204 |
| POST | `/compras/{id}/confirmar` | Confirma, asigna consecutivo y mueve inventario |
| POST | `/compras/{id}/anular` | Anula y revierte inventario |

Respuesta de documento:
`{ id, numero, terceroId, terceroNombre, estado, fechaCreacion, fechaConfirmacion,
fechaAnulacion, observaciones, total, lineas: [{ id, productoId, productoCodigo,
productoNombre, cantidad, valorUnitario, costoUnitario?, subtotal }] }`

## Inventario

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/inventario/resumen` | `{ totalProductos, valorInventario, productosBajoStock: [...] }` |

Movimiento de kardex:
`{ id, fecha, tipo, documento, entrada, salida, costoUnitario, saldoCantidad,
costoPromedio }`
