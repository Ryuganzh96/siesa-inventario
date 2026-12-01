# Documento de decisiones

Sistema de inventario, compras y ventas. Prueba técnica para el cargo de Desarrollador .NET en
Siesa Business.

## 1. Planteamiento

Siesa construye ERPs para empresas colombianas, así que modelé el problema como lo haría un
ERP real y no como un CRUD. El inventario se trata como un **libro mayor** (kardex) que se
alimenta de **documentos**.

Descompuse el problema en tres preguntas:

1. **¿Qué se mueve?** Productos con existencia y costo. La existencia **nunca se edita a mano**:
   es el resultado de los movimientos.
2. **¿Qué lo mueve?** Documentos: la compra mete mercancía y la venta la saca. Cada documento
   pasa por **Borrador → Confirmado → Anulado**. El borrador se puede corregir libremente y no
   afecta nada. Al confirmar, se mueve el inventario. Lo confirmado no se edita: se anula, y la
   anulación deja rastro.
3. **¿Cómo se valora?** Con **costo promedio ponderado**, el método más usado en Colombia. Cada
   venta guarda el costo con el que salió la mercancía, y con eso se calcula su utilidad.

Con eso definí cinco historias de usuario, en orden de prioridad (ver
[spec.md](specs/001-inventario-compras-ventas/spec.md)):

1. Catálogo de productos.
2. Compras.
3. Ventas.
4. Kardex y resumen.
5. Terceros.

Seguí la metodología **Spec Kit**: constitución → especificación → plan → tareas →
implementación. Cada artefacto está versionado en `specs/` y `.specify/`.

Prioricé **pocas funciones bien resueltas**: las reglas de inventario, su consistencia ante
concurrencia y sus pruebas. Dejé fuera impuestos, bodegas y reportes.

## 2. Esquema de datos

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

    PRODUCTOS { int id PK
        varchar codigo UK
        numeric existencia "CHECK >= 0"
        numeric costo_promedio
        numeric stock_minimo
        bool activo }
    TERCEROS { int id PK
        varchar identificacion UK
        bool es_cliente
        bool es_proveedor }
    COMPRAS { int id PK
        varchar numero UK "CO-000001"
        int proveedor_id FK
        varchar estado
        numeric total }
    VENTAS { int id PK
        varchar numero UK "VE-000001"
        int cliente_id FK
        varchar estado
        numeric total }
    LINEAS_COMPRA { int id PK
        int compra_id FK
        int producto_id FK
        numeric cantidad "CHECK > 0"
        numeric costo_unitario }
    LINEAS_VENTA { int id PK
        int venta_id FK
        int producto_id FK
        numeric cantidad "CHECK > 0"
        numeric precio_unitario
        numeric costo_unitario "al confirmar" }
    MOVIMIENTOS_INVENTARIO { bigint id PK
        int producto_id FK
        varchar tipo
        int compra_id FK "o"
        int venta_id FK "uno de los dos"
        numeric cantidad
        numeric costo_unitario
        numeric saldo_cantidad
        numeric costo_promedio_resultante }
    CONSECUTIVOS { varchar tipo PK
        int ultimo_numero }
```

| Entidad | Para qué existe |
|---------|-----------------|
| `productos` | Guarda la existencia y el costo promedio **actuales**, para consultarlos rápido. La verdad histórica está en el kardex. |
| `terceros` | Una sola tabla para clientes y proveedores, porque en Colombia una empresa puede ser ambas cosas (el "tercero" de la contabilidad). |
| `compras` / `ventas` + líneas | Tablas separadas porque guardan datos distintos: la línea de venta conserva el precio y además el costo de salida. |
| `movimientos_inventario` | El kardex. Es inmutable y tiene FK real hacia la compra o la venta (`CHECK`: exactamente una de las dos). Guarda el saldo y el costo resultantes para consultarse sin recalcular. |
| `consecutivos` | Último número usado por tipo de documento. |

El detalle de campos, la precisión numérica y la máquina de estados están en
[data-model.md](specs/001-inventario-compras-ventas/data-model.md).

## 3. Reglas de negocio implementadas

| # | Regla | Dónde vive | Prueba |
|---|-------|------------|--------|
| R1 | El costo promedio ponderado se recalcula con cada entrada: `(exist × costo + cant × costoEntrada) / (exist + cant)`, redondeado a 4 decimales | `Producto.RegistrarEntrada` | `ProductoPruebas`, integración |
| R2 | No se vende más de lo que hay. Si **una** línea no alcanza, se rechaza la venta **completa** y el mensaje dice el producto, lo disponible y lo solicitado | `Venta.ValidarExistencias` | `VentaPruebas`, integración |
| R3 | La venta sale al costo promedio vigente (el costo no cambia) y guarda ese costo en la línea para calcular la utilidad | `Venta.AplicarConfirmacion` | `VentaPruebas` |
| R4 | Estados: solo un borrador se edita o elimina; solo un borrador se confirma; solo un confirmado se anula | `DocumentoInventario` | `CompraPruebas`, integración |
| R5 | Al confirmar se asigna un consecutivo por tipo, secuencial y **sin huecos** | `GeneradorConsecutivos` | integración |
| R6 | La anulación genera movimientos de reversión; el documento queda en estado Anulado (no se borra) | `Compra/Venta.AplicarAnulacion` | ambas |
| R7 | No se anula una compra si su mercancía ya se vendió (la existencia quedaría negativa) ni si el valor del inventario quedaría negativo. Se valida **todo** antes de modificar algo | `Producto.ValidarReversionEntrada` | `ProductoPruebas`, `CompraPruebas`, integración |
| R8 | Anular una venta reingresa la mercancía **al costo con el que salió**, no al costo actual | `Venta.AplicarAnulacion` | `VentaPruebas` |
| R9 | La existencia solo cambia por documentos: esos métodos son `internal` del dominio, así que ni la API ni los servicios pueden tocar el stock | `Producto` (`internal`) | Lo garantiza el compilador |
| R10 | Cantidades > 0, precios y costos ≥ 0, al menos una línea, sin producto repetido, producto activo, tercero con el rol correcto | Entidades + `ServicioDocumentos` | varias |
| R11 | Código de producto e identificación de tercero únicos (409) | Servicios + índice único | integración |
| R12 | Concurrencia: dos ventas simultáneas nunca venden la misma unidad | Bloqueo `FOR UPDATE` + `CHECK existencia >= 0` | `ConcurrenciaPruebas` |

## 4. Decisiones técnicas

| Decisión | Por qué | Alternativas descartadas |
|----------|---------|--------------------------|
| **Arquitectura por capas** (Dominio, Aplicación, Infraestructura, Api) con dependencias hacia el dominio | Las reglas se prueban sin base de datos, y la regla de dependencias la hace cumplir el compilador (Dominio no referencia nada) | **MVC:** las vistas las hace React, así que solo quedaría un controlador con la lógica mezclada. **Proyecto único:** nada impediría que la API tocara EF. **CQRS/hexagonal completo:** demasiado para 24 horas |
| **Modelo de dominio rico** (setters privados, métodos de negocio) | Las reglas no se pueden saltar desde otra capa | Entidades anémicas con la lógica en servicios |
| **Template Method** en `DocumentoInventario<TLinea>` y en `ServicioDocumentos` | La máquina de estados y el flujo transaccional se escriben una sola vez; compra y venta solo definen su efecto (abierto/cerrado) | Duplicar el código en compras y ventas |
| **Bloqueo pesimista** `SELECT … FOR UPDATE` en orden de id, dentro de una transacción | Evita la "actualización perdida". El orden fijo evita interbloqueos. Es fácil de razonar | **Concurrencia optimista (`xmin`):** obliga a reintentar, peor para documentos con muchas líneas. **`Serializable`:** más reintentos y más difícil de explicar |
| **`CHECK (existencia >= 0)`** y demás restricciones en PostgreSQL | Última línea de defensa si el código tuviera un error | Confiar solo en el código |
| **Consecutivos** con `UPDATE … RETURNING` dentro de la transacción | Si la confirmación falla, el número se devuelve: no quedan huecos | **Secuencias de PostgreSQL:** dejan huecos. **`MAX()+1`:** tiene condición de carrera |
| Kardex con **saldo y costo resultantes guardados** | El kardex se consulta sin recalcular la historia | Calcular los saldos al vuelo |
| **Lado de lectura separado** (`IConsultasInventario`) que proyecta directo a DTOs | Consultas eficientes, sin cargar ni rastrear entidades | Usar los repositorios del dominio para todo |
| **Sin MediatR ni AutoMapper** | Menos indirección: el flujo se lee de arriba abajo. El mapeo explícito evita errores silenciosos | MediatR, AutoMapper o Mapster |
| **Servicios de aplicación sin interfaz** | Tienen una sola implementación; las abstracciones (DIP) están donde aportan, en la infraestructura (repositorios, reloj, consecutivos, unidad de trabajo) | Una interfaz por servicio "por si acaso" |
| **Excepciones de dominio → ProblemDetails** (RFC 9457) con un `IExceptionHandler` | Un solo punto de traducción y una respuesta estándar que el frontend muestra tal cual | Patrón Result en todas las capas, que agrega mucho código ceremonial |
| La unidad de trabajo traduce los errores de PostgreSQL (23505, 23514) | La API no depende de Npgsql | Capturar `PostgresException` en la API |
| **`decimal`/`numeric`**: 2 decimales para cantidades y valores, 4 para costos | Nunca `double` para dinero. Con 4 decimales el error de redondeo del promedio no se acumula | `double`, o 2 decimales en el costo |
| **Pruebas de integración contra PostgreSQL real** con `WebApplicationFactory` | Los bloqueos y las restricciones solo se pueden probar con el motor real | **Testcontainers:** requiere Docker. **EF InMemory/SQLite:** no soportan `FOR UPDATE` |
| **Frontend:** Vite + React Router + TanStack Query, CSS propio | TanStack Query resuelve la caché y el refresco después de cada mutación con poco código | Redux (sobra), librerías de componentes (peso y curva) |
| **Proxy de Vite** para `/api` (además de CORS configurado) | Desarrollo sin fricción con CORS | Solo CORS |

## 5. Supuestos de negocio

- Una sola empresa, una sola bodega y una sola moneda (COP).
- Los valores son **sin impuestos**: el IVA y las retenciones quedan fuera de alcance.
- El método de valoración es el **costo promedio ponderado**.
- Un borrador **no reserva** existencias. La existencia se valida al confirmar, que es cuando
  se mueve el inventario.
- Al anular una compra, la mercancía sale a su costo original. Si ya se vendió parte, no se
  puede anular: en un ERP real eso sería una "devolución en compras", que no está en el alcance.
- Los productos y terceros **no se borran**: los productos se inactivan, porque tienen historial.
- La identificación del tercero y el código del producto no cambian después de crearse.
- No hay autenticación: cualquier usuario del navegador puede operar, porque el enunciado lo
  deja fuera de alcance.

## 6. Cómo usé la IA

Usé **Claude Code** (Claude) dentro de VS Code, siguiendo la metodología Spec Kit.

**Qué le delegué**
- La instalación del entorno: SDK de .NET 10, Spec Kit, GitHub CLI y la verificación de
  PostgreSQL.
- La investigación del contexto de Siesa, para orientar el modelo hacia conceptos de ERP.
- Los borradores de la constitución, la especificación, el plan y las tareas, a partir de mis
  indicaciones.
- La escritura del código y las pruebas, tarea por tarea, con commits pequeños.

**Qué decidí yo**
- La arquitectura por capas en vez de MVC, el código en español, los principios SOLID y
  muchos commits pequeños.
- Mantener la carpeta `.claude/` fuera del repositorio.
- Exigir que `tasks.md` reflejara el avance real de la implementación.
- Cortar el alcance: impuestos, bodegas y reportes quedaron fuera para cumplir el plazo con
  calidad.

**Cómo revisé lo que produjo**
- Cada capa se compiló y se probó antes de hacer su commit.
- Probé el flujo completo contra la API real con `curl`: costo promedio, venta rechazada,
  documento inmutable y kardex.
- **Comprobé que la prueba de concurrencia no fuera de adorno.** Quité a propósito el `FOR UPDATE`
  y la prueba falló: se confirmaron **4 ventas en vez de 3**. Eso es una actualización perdida;
  dos transacciones leyeron la misma existencia. Luego restauré el bloqueo.

**En qué se equivocó la IA** (salió en la revisión de cada paso y se corrigió)
1. En el mapeo de EF escribió dos líneas sin sentido (`OwnsMany`/`Ignore` sobre `_lineas`) que
   habrían roto el modelo. Se corrigieron al revisar, antes de compilar.
2. Usó `try/catch` como control de flujo para validar existencias en la venta. Lo cambié por un
   filtro explícito.
3. Dejó una propiedad sin uso (`TablaLineas`) y una línea inútil en la fábrica de pruebas.
4. Una edición desde PowerShell dañó la codificación de `.gitignore` (tildes). Se reescribió el
   archivo.
5. Construyó SQL con interpolación de cadenas (advertencia EF1002). El valor no venía del
   usuario, pero se dejó explícito y parametrizado.
6. En el frontend, el formulario de edición conservaba los datos del registro anterior al pasar a
   otro. Se corrigió con `key`.
7. No marcaba las tareas de `tasks.md` como completadas; lo noté yo. También agregaba una línea
   de coautoría a los commits, que pedí quitar.
8. La primera versión de la especificación hablaba de "identificación única por tipo de
   tercero" (ambiguo). Al diseñar el modelo se unificó en una entidad `Tercero` con roles, que es
   más fiel al negocio.

**Código de terceros:** no copié código de otros proyectos. Solo usé las plantillas oficiales
(`dotnet new`, `npm create vite`, `specify init`) y las librerías listadas arriba.

## 7. Si tuviera más tiempo

1. **Devoluciones parciales** de compra y venta, como documentos propios. Hoy la anulación es
   total.
2. **IVA y retenciones** en las líneas y los totales.
3. **Varias bodegas** con traslados. El kardex ya está diseñado para agregarles una dimensión de
   bodega.
4. Paginación y filtros por fecha. Reportes de rotación y de ventas por período.
5. Pruebas del frontend (Vitest + Testing Library) y pruebas E2E (Playwright).
