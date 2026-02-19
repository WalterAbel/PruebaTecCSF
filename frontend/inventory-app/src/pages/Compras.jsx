import { useState, useEffect } from 'react';
import { compraService, productoService } from '../services';

export default function Compras() {
  const [productos, setProductos] = useState([]);
  const [detalles, setDetalles] = useState([]);
  const [showModal, setShowModal] = useState(false);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState({ type: '', text: '' });

  // Nuevo producto
  const [nuevoProducto, setNuevoProducto] = useState({
    nombreProducto: '',
    nroLote: '',
    costo: 0
  });

  useEffect(() => {
    cargarProductos();
  }, []);

  const cargarProductos = async () => {
    try {
      const response = await productoService.getAll();
      setProductos(response.data);
    } catch (error) {
      console.error('Error al cargar productos:', error);
    }
  };

  const agregarDetalle = () => {
    setDetalles([
      ...detalles,
      { idProducto: '', cantidad: 1, precio: 0 }
    ]);
  };

  const actualizarDetalle = (index, campo, valor) => {
    const nuevosDetalles = [...detalles];
    nuevosDetalles[index][campo] = valor;
    setDetalles(nuevosDetalles);
  };

  const eliminarDetalle = (index) => {
    setDetalles(detalles.filter((_, i) => i !== index));
  };

  const calcularTotales = () => {
    const subTotal = detalles.reduce((sum, d) => sum + (d.cantidad * d.precio), 0);
    const igv = subTotal * 0.18;
    const total = subTotal + igv;
    return { subTotal, igv, total };
  };

  const registrarCompra = async () => {
    if (detalles.length === 0) {
      setMessage({ type: 'error', text: 'Agregue al menos un producto' });
      return;
    }

    setLoading(true);
    try {
      await compraService.create({ detalles });
      setMessage({ type: 'success', text: 'Compra registrada exitosamente' });
      setDetalles([]);
      cargarProductos();
    } catch (error) {
      setMessage({ type: 'error', text: error.response?.data?.message || 'Error al registrar compra' });
    } finally {
      setLoading(false);
    }
  };

  const crearProducto = async () => {
    try {
      await productoService.create(nuevoProducto);
      setMessage({ type: 'success', text: 'Producto creado exitosamente' });
      setShowModal(false);
      setNuevoProducto({ nombreProducto: '', nroLote: '', costo: 0 });
      cargarProductos();
    } catch (error) {
      setMessage({ type: 'error', text: 'Error al crear producto' });
    }
  };

  const { subTotal, igv, total } = calcularTotales();

  return (
    <div className="bg-white rounded-lg shadow-md p-6">
      <div className="flex justify-between items-center mb-6">
        <h1 className="text-3xl font-bold text-gray-800">Registrar Compra</h1>
        <button
          onClick={() => setShowModal(true)}
          className="bg-green-500 text-white px-4 py-2 rounded-md hover:bg-green-600"
        >
          + Nuevo Producto
        </button>
      </div>

      {message.text && (
        <div className={`mb-4 p-4 rounded ${message.type === 'success' ? 'bg-green-100 text-green-700' : 'bg-red-100 text-red-700'}`}>
          {message.text}
        </div>
      )}

      <div className="mb-6">
        <button
          onClick={agregarDetalle}
          className="bg-blue-500 text-white px-4 py-2 rounded-md hover:bg-blue-600"
        >
          + Agregar Producto
        </button>
      </div>

      <table className="w-full mb-6">
        <thead className="bg-gray-200">
          <tr>
            <th className="p-3 text-left">Producto</th>
            <th className="p-3 text-left">Cantidad</th>
            <th className="p-3 text-left">Precio</th>
            <th className="p-3 text-left">Subtotal</th>
            <th className="p-3 text-left">Acciones</th>
          </tr>
        </thead>
        <tbody>
          {detalles.map((detalle, index) => (
            <tr key={index} className="border-b">
              <td className="p-3">
                <select
                  value={detalle.idProducto}
                  onChange={(e) => actualizarDetalle(index, 'idProducto', e.target.value)}
                  className="w-full border border-gray-300 rounded px-2 py-1"
                >
                  <option value="">Seleccione...</option>
                  {productos.map((p) => (
                    <option key={p.id} value={p.id}>{p.nombreProducto}</option>
                  ))}
                </select>
              </td>
              <td className="p-3">
                <input
                  type="number"
                  min="1"
                  value={detalle.cantidad}
                  onChange={(e) => actualizarDetalle(index, 'cantidad', parseInt(e.target.value))}
                  className="w-20 border border-gray-300 rounded px-2 py-1"
                />
              </td>
              <td className="p-3">
                <input
                  type="number"
                  step="0.01"
                  value={detalle.precio}
                  onChange={(e) => actualizarDetalle(index, 'precio', parseFloat(e.target.value))}
                  className="w-24 border border-gray-300 rounded px-2 py-1"
                />
              </td>
              <td className="p-3">S/ {(detalle.cantidad * detalle.precio).toFixed(2)}</td>
              <td className="p-3">
                <button
                  onClick={() => eliminarDetalle(index)}
                  className="text-red-500 hover:text-red-700"
                >
                  🗑️
                </button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>

      <div className="bg-gray-50 p-4 rounded-md mb-6">
        <div className="flex justify-end space-y-2 flex-col items-end">
          <div className="text-lg">Subtotal: <span className="font-bold">S/ {subTotal.toFixed(2)}</span></div>
          <div className="text-lg">IGV (18%): <span className="font-bold">S/ {igv.toFixed(2)}</span></div>
          <div className="text-2xl">Total: <span className="font-bold text-blue-600">S/ {total.toFixed(2)}</span></div>
        </div>
      </div>

      <button
        onClick={registrarCompra}
        disabled={loading || detalles.length === 0}
        className="w-full bg-blue-600 text-white py-3 rounded-md hover:bg-blue-700 disabled:opacity-50"
      >
        {loading ? 'Registrando...' : 'Registrar Compra'}
      </button>

      {/* Modal Nuevo Producto */}
      {showModal && (
        <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center z-50">
          <div className="bg-white rounded-lg p-6 w-96">
            <h3 className="text-xl font-bold mb-4">Nuevo Producto</h3>
            
            <div className="mb-4">
              <label className="block text-gray-700 mb-2">Nombre</label>
              <input
                type="text"
                value={nuevoProducto.nombreProducto}
                onChange={(e) => setNuevoProducto({ ...nuevoProducto, nombreProducto: e.target.value })}
                className="w-full border border-gray-300 rounded px-3 py-2"
              />
            </div>

            <div className="mb-4">
              <label className="block text-gray-700 mb-2">Nro. Lote</label>
              <input
                type="text"
                value={nuevoProducto.nroLote}
                onChange={(e) => setNuevoProducto({ ...nuevoProducto, nroLote: e.target.value })}
                className="w-full border border-gray-300 rounded px-3 py-2"
              />
            </div>

            <div className="mb-4">
              <label className="block text-gray-700 mb-2">Costo</label>
              <input
                type="number"
                step="0.01"
                value={nuevoProducto.costo}
                onChange={(e) => setNuevoProducto({ ...nuevoProducto, costo: parseFloat(e.target.value) })}
                className="w-full border border-gray-300 rounded px-3 py-2"
              />
            </div>

            <div className="flex space-x-2">
              <button
                onClick={crearProducto}
                className="flex-1 bg-blue-500 text-white py-2 rounded hover:bg-blue-600"
              >
                Crear
              </button>
              <button
                onClick={() => setShowModal(false)}
                className="flex-1 bg-gray-300 text-gray-700 py-2 rounded hover:bg-gray-400"
              >
                Cancelar
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
