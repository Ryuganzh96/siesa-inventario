# Siesa Inventario

Sistema de **inventario, compras y ventas** con valoración por **costo promedio ponderado** y
**kardex**. Se usa desde el navegador.

- **Backend:** .NET 10 (ASP.NET Core Web API, EF Core), con arquitectura por capas.
- **Frontend:** React + TypeScript (Vite).
- **Base de datos:** PostgreSQL.

Las decisiones de diseño, el esquema de datos, las reglas de negocio y el uso de IA están en
**[DECISIONES.md](DECISIONES.md)**. La especificación (metodología Spec Kit) está en
[`specs/001-inventario-compras-ventas/`](specs/001-inventario-compras-ventas/).

## Requisitos

| Herramienta | Versión probada |
|-------------|-----------------|
| .NET SDK | 10.0.x (fijado en `backend/global.json`) |
| Node.js | 20 o superior (probado con 26) |
| PostgreSQL | 14 o superior (probado con 19) |

No necesita Docker.

## Cómo levantar el sistema

### 1. Base de datos

Basta con tener PostgreSQL corriendo. La API **crea la base de datos y aplica las migraciones
sola** al arrancar.

La cadena de conexión por defecto está en
[`backend/src/SiesaInventario.Api/appsettings.json`](backend/src/SiesaInventario.Api/appsettings.json):

```
Host=localhost;Port=5432;Database=siesa_inventario;Username=postgres;Password=1234
```

Si tu usuario o clave son otros, cambia ese archivo o define la variable de entorno:

```powershell
$env:ConnectionStrings__Inventario = "Host=localhost;Port=5432;Database=siesa_inventario;Username=TU_USUARIO;Password=TU_CLAVE"
```

### 2. Backend (API)

```powershell
cd backend
dotnet run --project src/SiesaInventario.Api
```

- La API queda en **http://localhost:5080**.
- Swagger (documentación interactiva) queda en **http://localhost:5080/swagger**.
- En ambiente de desarrollo se cargan productos y terceros de ejemplo, sin movimientos.

### 3. Frontend

En otra terminal:

```powershell
cd frontend
npm install
npm run dev
```

Abre **http://localhost:5173**. Vite redirige `/api` hacia el backend, así que deben estar
corriendo los dos.

### Alternativa: Visual Studio 2026

Abre `SiesaInventario.slnx` (en la raíz). Incluye los proyectos del backend y `frontend/frontend.esproj`.
Elige el perfil de arranque **"Backend + Frontend"** y pulsa **F5**: levanta la API y Vite y permite
depurar C# y TypeScript a la vez. El proyecto del frontend necesita la carga de trabajo de
Node.js / JavaScript y TypeScript de Visual Studio.

### 4. Pruebas automatizadas

```powershell
cd backend
dotnet test
```

> En Windows, **detén la API (`Ctrl+C`) antes de correr `dotnet test`**: mientras la API está
> corriendo, sus DLL quedan bloqueadas y la compilación de las pruebas falla.

- **Pruebas unitarias** (`SiesaInventario.Dominio.Pruebas`, 43 pruebas): reglas de negocio puras.
  No necesitan base de datos.
- **Pruebas de integración** (`SiesaInventario.Integracion.Pruebas`, 8 pruebas): recorren
  HTTP → API → PostgreSQL. Usan una base aparte, `siesa_inventario_pruebas`, que **se borra y se
  recrea** en cada ejecución. Se puede cambiar con la variable `PRUEBAS_CADENA_CONEXION`.

## Recorrido sugerido para la demostración

1. **Productos**: los datos de ejemplo traen 5 productos con existencia 0.
2. **Compras → Nueva compra**: elegir un proveedor y un producto (10 unidades a $1.000). Guardar el
   borrador y **Confirmar**. Se asigna `CO-000001` y entra el inventario.
3. Hacer otra compra del mismo producto (10 unidades a $2.000). El costo promedio queda en
   **$1.500**.
4. **Ventas → Nueva venta** de 25 unidades y **Confirmar**. El sistema la rechaza por existencia
   insuficiente y el inventario no cambia.
5. Editar la venta a 5 unidades y confirmarla. Se ve la **utilidad** y el costo con el que salió
   la mercancía.
6. Intentar **anular** la primera compra después de vender más unidades. Se rechaza si la
   mercancía ya se vendió.
7. Abrir el **kardex** del producto: cada movimiento muestra su saldo y costo promedio, y el saldo
   final es igual a la existencia.

## Qué funciona

- Catálogo de productos: crear, editar, buscar, activar e inactivar. La existencia no se edita a
  mano.
- Terceros: un mismo tercero puede ser cliente, proveedor o ambos. La identificación es única.
- Compras y ventas con varias líneas y ciclo **Borrador → Confirmado → Anulado**:
  - Consecutivos sin huecos (`CO-000001`, `VE-000001`) que se asignan al confirmar.
  - La venta valida la existencia de todas sus líneas; si falta en alguna, se rechaza completa.
  - Costo promedio ponderado y utilidad por venta.
  - Las anulaciones generan movimientos de reversión. No se puede anular una compra si su
    mercancía ya se vendió.
  - Un documento confirmado no se puede editar ni eliminar.
- Kardex por producto y resumen del inventario: valor total y productos bajo stock mínimo.
- Concurrencia segura: transacciones con bloqueo `FOR UPDATE` y restricciones `CHECK` en la base.
- Los errores llegan como `ProblemDetails` (400/404/409/422) y se muestran en pantalla en español.

## Qué quedó pendiente

- Paginación en los listados. Hoy cargan todo, lo cual es suficiente para el volumen de la demo.
- Impuestos (IVA, retenciones), descuentos y devoluciones parciales.
- Varias bodegas y traslados entre ellas.
- Autenticación, roles y auditoría por usuario (el enunciado lo deja fuera de alcance).
- Pruebas automatizadas del frontend. Hoy la interfaz solo se verificó a mano.
- Reportes por rango de fechas (ventas por período, rotación de inventario).

## Estructura del repositorio

```
backend/
  src/
    SiesaInventario.Dominio/          Entidades y reglas de negocio (sin dependencias)
    SiesaInventario.Aplicacion/       Casos de uso, DTOs e interfaces (puertos)
    SiesaInventario.Infraestructura/  EF Core + PostgreSQL, repositorios, migraciones
    SiesaInventario.Api/              Controladores REST, manejo de errores, arranque
  tests/
    SiesaInventario.Dominio.Pruebas/      Pruebas unitarias
    SiesaInventario.Integracion.Pruebas/  Pruebas de integración contra PostgreSQL
frontend/                             React + TypeScript (Vite)
specs/001-inventario-compras-ventas/  Especificación, plan, modelo de datos, contrato y tareas
.specify/memory/constitution.md       Principios del proyecto (Spec Kit)
DECISIONES.md                         Documento de decisiones
```
