# Data Model

## Diagrama entidad-relación

```mermaid
erDiagram
    PRODUCTOS ||--o{ LINEAS_COMPRA : "se compra en"
    PRODUCTOS ||--o{ LINEAS_VENTA : "se vende en"
    PRODUCTOS ||--o{ MOVIMIENTOS_INVENTARIO : "tiene"
    TERCEROS ||--o{ COMPRAS : "provee"
    TERCEROS ||--o{ VENTAS : "compra"
    COMPRAS ||--|{ LINEAS_COMPRA : "contiene"
    VENTAS ||--|{ LINEAS_VENTA : "contiene"
    COMPRAS ||--o{ MOVIMIENTOS_INVENTARIO : "origina"
    VENTAS ||--o{ MOVIMIENTOS_INVENTARIO : "origina"

    PRODUCTOS {
        int id PK
        varchar codigo UK
        varchar nombre
        varchar unidad_medida
        numeric precio_venta
        numeric stock_minimo
        numeric existencia "CHECK >= 0"
        numeric costo_promedio "CHECK >= 0"
        bool activo
    }
    TERCEROS {
        int id PK
        varchar identificacion UK
        varchar nombre
        varchar correo
        varchar telefono
        bool es_cliente
        bool es_proveedor
    }
    COMPRAS {
        int id PK
        varchar numero UK "CO-000001, al confirmar"
        int proveedor_id FK
        varchar estado "Borrador|Confirmado|Anulado"
        timestamptz fecha_creacion
        timestamptz fecha_confirmacion
        timestamptz fecha_anulacion
        varchar observaciones
        numeric total
    }
    LINEAS_COMPRA {
        int id PK
        int compra_id FK
        int producto_id FK
        numeric cantidad "CHECK > 0"
        numeric costo_unitario "CHECK >= 0"
    }
    VENTAS {
        int id PK
        varchar numero UK "VE-000001, al confirmar"
        int cliente_id FK
        varchar estado
        timestamptz fecha_creacion
        timestamptz fecha_confirmacion
        timestamptz fecha_anulacion
        varchar observaciones
        numeric total
    }
    LINEAS_VENTA {
        int id PK
        int venta_id FK
        int producto_id FK
        numeric cantidad "CHECK > 0"
        numeric precio_unitario "CHECK >= 0"
        numeric costo_unitario "al confirmar"
    }
    MOVIMIENTOS_INVENTARIO {
        bigint id PK
        int producto_id FK
        varchar tipo
        int compra_id FK "nulable"
        int venta_id FK "nulable"
        timestamptz fecha
        numeric cantidad "CHECK > 0"
        numeric costo_unitario
        numeric saldo_cantidad
        numeric costo_promedio_resultante
    }
    CONSECUTIVOS {
        varchar tipo PK "COMPRA|VENTA"
        int ultimo_numero
    }
```

Restricción adicional en `movimientos_inventario`: exactamente uno de `compra_id` / `venta_id`
tiene valor. Índice `(producto_id, id)` para consultar el kardex en orden.

## Entidades y reglas

### Producto
- `Codigo` obligatorio, único, máx. 30, se guarda en mayúsculas sin espacios extremos.
- `Nombre` obligatorio, máx. 150. `UnidadMedida` obligatoria (UND, KG, LT…), máx. 10.
- `PrecioVenta >= 0`, `StockMinimo >= 0`.
- `Existencia` y `CostoPromedio` **solo** cambian por `RegistrarEntrada(cant, costo)` y
  `RegistrarSalida(cant)` / `RevertirEntrada(cant, costo)` / `RevertirSalida(cant, costo)`.
- `Inactivar()`: no admite nuevos documentos; conserva historial. No hay borrado físico.
- Derivados: `ValorInventario = Existencia × CostoPromedio`, `BajoStockMinimo`.

### Tercero
- `Identificacion` obligatoria y única; `Nombre` obligatorio; al menos un rol
  (`EsCliente` o `EsProveedor`). Correo con formato válido si se informa.

### DocumentoInventario (base de Compra y Venta)
- Debe tener al menos una línea para confirmarse; no admite el mismo producto en dos líneas.
- Solo en `Borrador` se pueden reemplazar líneas, cambiar tercero/observaciones o eliminarse.
- `Total = Σ cantidad × valor unitario`.

### Transiciones de estado

```mermaid
stateDiagram-v2
    [*] --> Borrador: crear
    Borrador --> Borrador: editar
    Borrador --> [*]: eliminar
    Borrador --> Confirmado: confirmar (asigna consecutivo, mueve inventario)
    Confirmado --> Anulado: anular (movimientos de reversión)
    Anulado --> [*]
```

Cualquier otra transición lanza `ExcepcionDominio` con el estado actual.

### Efectos sobre inventario

| Evento | Movimiento | Existencia | Costo promedio |
|--------|-----------|-----------|----------------|
| Confirmar compra | `EntradaCompra` al costo de la línea | + cant | Promedio ponderado |
| Anular compra | `AnulacionCompra` al costo de la línea | − cant (rechaza si < 0) | Se retira el valor; 0 si existencia 0; rechaza si valor < 0 |
| Confirmar venta | `SalidaVenta` al costo promedio vigente | − cant (rechaza si < 0) | Sin cambio |
| Anular venta | `AnulacionVenta` al costo guardado en la línea | + cant | Promedio ponderado |

Precisión: cantidades `numeric(18,2)`, precios y totales `numeric(18,2)`, costos
`numeric(18,4)` para limitar el error de redondeo acumulado del promedio.
