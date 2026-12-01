# Quickstart: validación de punta a punta

## Prerrequisitos
- .NET SDK 10, Node 20+, PostgreSQL con usuario `postgres` (ver `README.md`).

## Levantar
1. `cd backend && dotnet run --project src/SiesaInventario.Api` (aplica migraciones y datos de
   ejemplo en desarrollo) → `http://localhost:5080/swagger`.
2. `cd frontend && npm install && npm run dev` → `http://localhost:5173`.
3. Pruebas: `cd backend && dotnet test`.

## Escenarios (ver [spec.md](./spec.md))

1. **Costo promedio**: crear producto P-001 → compra 10 × $1.000 confirmar → compra 10 × $2.000
   confirmar → producto con existencia 20 y costo $1.500.
2. **Stock insuficiente**: venta de 25 × P-001 → al confirmar, error 422 “Existencia
   insuficiente para P-001: disponible 20, solicitado 25”; existencia sigue en 20.
3. **Venta**: venta de 5 × P-001 → existencia 15, costo $1.500, kardex con salida a $1.500.
4. **Anular compra bloqueada**: vender 10 más (quedan 5) → anular la primera compra (10 u.) →
   error 422; existencia sigue en 5.
5. **Anular venta**: anular la venta de 5 → existencia 10, kardex con `AnulacionVenta`.
6. **Inmutabilidad**: editar una compra confirmada → error 422 “solo puede anularse”.
7. **Kardex**: el último saldo del kardex de P-001 es igual a su existencia.
