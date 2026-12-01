import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { useState, type FormEvent } from 'react'
import { tercerosApi } from '../api/inventarioApi'
import type { GuardarTercero, Tercero } from '../api/tipos'
import { Cargando, Encabezado, MensajeError, Vacio } from '../componentes/Comunes'

const terceroVacio: GuardarTercero = {
  identificacion: '', nombre: '', correo: null, telefono: null, esCliente: true, esProveedor: false,
}

export function TercerosPagina() {
  const [buscar, setBuscar] = useState('')
  const [editando, setEditando] = useState<Tercero | 'nuevo' | null>(null)
  const terceros = useQuery({ queryKey: ['terceros', buscar], queryFn: () => tercerosApi.listar(undefined, buscar) })

  return (
    <>
      <Encabezado titulo="Terceros (clientes y proveedores)">
        <input placeholder="Buscar por nombre o identificación" value={buscar} onChange={(e) => setBuscar(e.target.value)} />
        <button onClick={() => setEditando('nuevo')}>Nuevo tercero</button>
      </Encabezado>

      {editando && (
        <FormularioTercero
          key={editando === 'nuevo' ? 'nuevo' : editando.id}
          tercero={editando === 'nuevo' ? null : editando}
          alTerminar={() => setEditando(null)}
        />
      )}

      <MensajeError error={terceros.error} />
      {terceros.isLoading && <Cargando />}
      {terceros.data?.length === 0 && <Vacio>No hay terceros registrados.</Vacio>}
      {!!terceros.data?.length && (
        <div className="tabla-contenedor">
          <table>
            <thead>
              <tr>
                <th>Identificación</th>
                <th>Nombre</th>
                <th>Correo</th>
                <th>Teléfono</th>
                <th>Roles</th>
                <th />
              </tr>
            </thead>
            <tbody>
              {terceros.data.map((t) => (
                <tr key={t.id}>
                  <td>{t.identificacion}</td>
                  <td>{t.nombre}</td>
                  <td>{t.correo ?? '—'}</td>
                  <td>{t.telefono ?? '—'}</td>
                  <td>{[t.esCliente && 'Cliente', t.esProveedor && 'Proveedor'].filter(Boolean).join(', ')}</td>
                  <td className="acciones-fila">
                    <button className="enlace" onClick={() => setEditando(t)}>Editar</button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </>
  )
}

function FormularioTercero({ tercero, alTerminar }: { tercero: Tercero | null; alTerminar: () => void }) {
  const clienteQuery = useQueryClient()
  const [datos, setDatos] = useState<GuardarTercero>(tercero ?? terceroVacio)

  const guardar = useMutation({
    mutationFn: () => (tercero ? tercerosApi.actualizar(tercero.id, datos) : tercerosApi.crear(datos)),
    onSuccess: async () => {
      await clienteQuery.invalidateQueries({ queryKey: ['terceros'] })
      alTerminar()
    },
  })

  const enviar = (e: FormEvent) => {
    e.preventDefault()
    guardar.mutate()
  }

  const campo = <K extends keyof GuardarTercero>(clave: K, valor: GuardarTercero[K]) =>
    setDatos((d) => ({ ...d, [clave]: valor }))

  return (
    <form className="panel formulario" onSubmit={enviar}>
      <h2>{tercero ? `Editar ${tercero.nombre}` : 'Nuevo tercero'}</h2>
      <div className="rejilla">
        <label>
          Identificación (NIT / cédula)
          <input required disabled={!!tercero} value={datos.identificacion}
            onChange={(e) => campo('identificacion', e.target.value)} />
        </label>
        <label>
          Nombre o razón social
          <input required value={datos.nombre} onChange={(e) => campo('nombre', e.target.value)} />
        </label>
        <label>
          Correo
          <input type="email" value={datos.correo ?? ''} onChange={(e) => campo('correo', e.target.value || null)} />
        </label>
        <label>
          Teléfono
          <input value={datos.telefono ?? ''} onChange={(e) => campo('telefono', e.target.value || null)} />
        </label>
        <label className="casilla">
          <input type="checkbox" checked={datos.esCliente} onChange={(e) => campo('esCliente', e.target.checked)} />
          Es cliente
        </label>
        <label className="casilla">
          <input type="checkbox" checked={datos.esProveedor} onChange={(e) => campo('esProveedor', e.target.checked)} />
          Es proveedor
        </label>
      </div>
      <MensajeError error={guardar.error} />
      <div className="acciones">
        <button type="submit" disabled={guardar.isPending}>Guardar</button>
        <button type="button" className="secundario" onClick={alTerminar}>Cancelar</button>
      </div>
    </form>
  )
}
