# Feature Specification: Inventario, compras y ventas

**Feature Branch**: `001-inventario-compras-ventas`

**Created**: 2026-12-01

**Status**: Draft

**Input**: User description: "Sistema que gestione inventario, compras y ventas y que se pueda probar
desde el navegador (Prueba técnica Siesa Business)."

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Gestionar el catálogo de productos (Priority: P1)

Como encargado de inventario quiero registrar los productos que la empresa compra y vende (código,
nombre, unidad de medida, precio de venta y stock mínimo) para poder usarlos en compras y ventas y
consultar en todo momento cuántas unidades hay y cuánto cuestan.

**Why this priority**: Sin productos no existen compras, ventas ni inventario. Es la base de todo.

**Independent Test**: Crear, editar, listar e inactivar productos desde el navegador y verificar
que un producto nuevo inicia con existencia 0 y costo 0.

**Acceptance Scenarios**:

1. **Given** que no existe el código `P-001`, **When** registro un producto con ese código,
   **Then** queda creado con existencia 0 y costo promedio 0.
2. **Given** que ya existe el código `P-001`, **When** intento registrar otro producto con el
   mismo código, **Then** el sistema lo rechaza indicando que el código ya existe.
3. **Given** un producto activo, **When** lo inactivo, **Then** deja de estar disponible para
   nuevos documentos pero su historial se conserva.

---

### User Story 2 - Registrar compras a proveedores (Priority: P1)

Como encargado de compras quiero registrar una compra a un proveedor con varias líneas (producto,
cantidad y costo unitario) y confirmarla, para que las unidades entren al inventario y el costo
de cada producto se actualice.

**Why this priority**: Es la única forma de que entre inventario; sin compras no hay qué vender.

**Independent Test**: Crear un proveedor, registrar una compra en borrador, confirmarla y
verificar que la existencia y el costo promedio de los productos cambian y que el kardex muestra
la entrada.

**Acceptance Scenarios**:

1. **Given** un producto con 0 unidades, **When** confirmo una compra de 10 unidades a $1.000,
   **Then** la existencia pasa a 10 y el costo promedio a $1.000.
2. **Given** un producto con 10 unidades a costo promedio $1.000, **When** confirmo una compra de
   10 unidades a $2.000, **Then** la existencia pasa a 20 y el costo promedio a $1.500.
3. **Given** una compra en borrador, **When** la modifico o la elimino, **Then** el inventario no
   cambia.
4. **Given** una compra confirmada, **When** intento modificarla, **Then** el sistema lo impide e
   indica que solo puede anularse.
5. **Given** una compra confirmada cuyas unidades siguen en inventario, **When** la anulo,
   **Then** las unidades salen del inventario, el costo promedio se recalcula y la compra queda
   en estado Anulada.
6. **Given** una compra confirmada de 10 unidades de las que ya se vendieron 8, **When** intento
   anularla, **Then** el sistema lo rechaza porque la existencia quedaría negativa.

---

### User Story 3 - Registrar ventas a clientes (Priority: P1)

Como vendedor quiero registrar una venta a un cliente con varias líneas (producto, cantidad y
precio unitario) y confirmarla, para que las unidades salgan del inventario sin permitir vender
lo que no hay.

**Why this priority**: Es el objetivo del negocio y donde está la regla más crítica: no vender
sin existencias.

**Independent Test**: Con inventario cargado por una compra, registrar y confirmar una venta y
verificar que la existencia baja, que el kardex registra la salida al costo promedio vigente y
que una venta con cantidad mayor a la existencia es rechazada.

**Acceptance Scenarios**:

1. **Given** un producto con 20 unidades, **When** confirmo una venta de 5 unidades,
   **Then** la existencia pasa a 15 y el costo promedio no cambia.
2. **Given** un producto con 3 unidades, **When** intento confirmar una venta de 5 unidades,
   **Then** el sistema rechaza toda la venta indicando el producto y la existencia disponible,
   y ninguna línea afecta el inventario.
3. **Given** dos ventas en borrador que juntas superan la existencia, **When** se confirman al
   mismo tiempo, **Then** solo se confirma la que alcanza existencia y la otra es rechazada.
4. **Given** una venta confirmada, **When** la anulo, **Then** las unidades regresan al
   inventario al mismo costo con el que salieron y la venta queda Anulada.

---

### User Story 4 - Consultar kardex y estado del inventario (Priority: P2)

Como encargado de inventario quiero ver, por producto, todos sus movimientos (fecha, documento,
entrada, salida, costo y saldo) y un resumen del inventario (valor total, productos bajo stock
mínimo), para explicar cada unidad y tomar decisiones de reabastecimiento.

**Why this priority**: Aporta trazabilidad y control, pero depende de que compras y ventas
existan.

**Independent Test**: Tras varias compras, ventas y anulaciones, abrir el kardex de un producto y
verificar que el saldo final coincide con la existencia del producto.

**Acceptance Scenarios**:

1. **Given** un producto con compras, ventas y anulaciones, **When** consulto su kardex,
   **Then** veo cada movimiento en orden cronológico con el saldo acumulado y el saldo final es
   igual a la existencia del producto.
2. **Given** un producto con existencia menor a su stock mínimo, **When** consulto el resumen,
   **Then** aparece marcado como bajo stock.

---

### User Story 5 - Gestionar proveedores y clientes (Priority: P2)

Como usuario quiero registrar proveedores y clientes (identificación, nombre, correo, teléfono)
para asociarlos a compras y ventas.

**Why this priority**: Necesario para los documentos, pero es un catálogo simple.

**Independent Test**: Crear, editar y listar proveedores y clientes; verificar que no se repite
la identificación.

**Acceptance Scenarios**:

1. **Given** un proveedor con NIT `900123456`, **When** intento crear otro con el mismo NIT,
   **Then** el sistema lo rechaza.

---

### Edge Cases

- Cantidad 0 o negativa, o precio/costo negativo en una línea → se rechaza.
- Documento sin líneas → no puede confirmarse.
- El mismo producto repetido en dos líneas del mismo documento → se rechaza (se debe usar una
  sola línea con la cantidad total).
- Producto inactivo en un documento nuevo → se rechaza.
- Confirmar o anular un documento que ya está confirmado/anulado → se rechaza indicando el
  estado actual.
- Anular una compra cuando la existencia actual es menor a las unidades compradas → se rechaza.
- Al quedar la existencia en 0 por una anulación de compra, el costo promedio vuelve a 0.
- Dos usuarios confirmando documentos sobre el mismo producto al mismo tiempo → la existencia
  nunca queda negativa ni se pierde ninguna actualización.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: El sistema MUST permitir crear, editar, listar e inactivar productos con código
  único, nombre, unidad de medida, precio de venta sugerido y stock mínimo.
- **FR-002**: El sistema MUST permitir crear, editar y listar terceros (proveedores y/o
  clientes) con identificación única; un mismo tercero puede ser cliente y proveedor.
- **FR-003**: El sistema MUST permitir registrar compras y ventas con encabezado (tercero, fecha,
  observaciones) y una o más líneas (producto, cantidad, valor unitario).
- **FR-004**: Cada documento MUST pasar por los estados Borrador → Confirmado → Anulado; solo en
  Borrador puede modificarse o eliminarse.
- **FR-005**: Al confirmarse, cada documento MUST recibir un consecutivo único y secuencial por
  tipo (compras `CO-000001`, ventas `VE-000001`).
- **FR-006**: Al confirmar una compra, el sistema MUST registrar una entrada de inventario por
  línea y recalcular el costo promedio ponderado del producto.
- **FR-007**: Al confirmar una venta, el sistema MUST validar que existan unidades suficientes de
  todos los productos; si alguno no alcanza, MUST rechazar la venta completa sin afectar el
  inventario.
- **FR-008**: Al confirmar una venta, el sistema MUST registrar una salida por línea valorada al
  costo promedio vigente y guardar ese costo en la línea para calcular la utilidad.
- **FR-009**: Al anular un documento confirmado, el sistema MUST generar movimientos que reviertan
  exactamente los originales y conservar el documento con estado Anulado.
- **FR-010**: El sistema MUST rechazar la anulación de una compra si la existencia resultante de
  algún producto quedara negativa.
- **FR-011**: La existencia de un producto MUST cambiar únicamente por movimientos de inventario
  generados por documentos; no existe edición manual de existencias.
- **FR-012**: El sistema MUST mostrar el kardex de cada producto con saldo acumulado de unidades
  y costo promedio después de cada movimiento.
- **FR-013**: El sistema MUST mostrar un resumen con el valor total del inventario y los
  productos por debajo de su stock mínimo.
- **FR-014**: Las operaciones que afectan inventario MUST ser atómicas y seguras ante
  operaciones simultáneas sobre los mismos productos.
- **FR-015**: Todo rechazo MUST mostrarse al usuario con un mensaje claro en español que indique
  la causa.

### Key Entities *(include if feature involves data)*

- **Producto**: artículo inventariable. Código único, nombre, unidad de medida, precio de venta,
  stock mínimo, estado activo, existencia actual y costo promedio actual.
- **Tercero (Proveedor / Cliente)**: persona o empresa con la que se negocia. Identificación,
  nombre, correo, teléfono. Un proveedor se asocia a compras; un cliente a ventas.
- **Compra**: documento de entrada. Consecutivo, proveedor, fecha, estado, total y sus líneas.
- **Línea de compra**: producto, cantidad, costo unitario y subtotal.
- **Venta**: documento de salida. Consecutivo, cliente, fecha, estado, total y sus líneas.
- **Línea de venta**: producto, cantidad, precio unitario, costo unitario al confirmar, subtotal.
- **Movimiento de inventario (kardex)**: registro inmutable de una entrada o salida. Producto,
  fecha, tipo (entrada por compra, salida por venta, reversión por anulación), documento origen,
  cantidad, costo unitario, saldo de unidades y costo promedio resultantes.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Un usuario nuevo registra un producto, una compra confirmada y una venta confirmada
  en menos de 5 minutos sin ayuda.
- **SC-002**: En el 100 % de los casos, el saldo final del kardex de cada producto coincide con su
  existencia.
- **SC-003**: Ninguna combinación de operaciones (incluidas operaciones simultáneas) deja un
  producto con existencia negativa.
- **SC-004**: El 100 % de las reglas de negocio listadas en los requisitos tiene al menos una
  prueba automatizada que la verifica.
- **SC-005**: Cada rechazo muestra al usuario la causa concreta (producto, existencia disponible o
  estado del documento).

## Assumptions

- Una sola empresa y una sola bodega; no hay traslados entre bodegas.
- Una sola moneda (pesos colombianos) y valores sin impuestos (IVA, retenciones fuera de alcance).
- El método de valoración es costo promedio ponderado, el más común en empresas colombianas.
- Las anulaciones de venta reingresan al costo con el que salió la mercancía; las anulaciones de
  compra retiran al costo de la compra.
- No hay autenticación ni roles: cualquier usuario del navegador puede operar (fuera de alcance
  según el enunciado).
- No hay pagos, cartera, facturación electrónica ni devoluciones parciales.
- Un documento en borrador no reserva existencias; la validación ocurre al confirmar.
