import { useState, useEffect } from 'react';
import { kardexService } from '../services';

export default function Kardex() {
  const [kardex, setKardex] = useState([]);
  const [movimientos, setMovimientos] = useState([]);
  const [productoSeleccionado, setProductoSeleccionado] = useState(null);
  const [showModal, setShowModal] = useState(false);
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    cargarKardex();
  }, []);

  const cargarKardex = async () => {
    setLoading(true);
    try {
      const response = await kardexService.getAll();
      setKardex(response.data);
    } catch (error) {
      console.error('Error al cargar kardex:', error);
    } finally {
      setLoading(false);
    }
  };

  const verMovimientos = async (producto) => {
    try {
      const response = await kardexService.getMovimientos(producto.idProducto);
      setMovimientos(response.data);
      setProductoSeleccionado(producto);
      setShowModal(true);
    } catch (error) {
      console.error('Error al cargar movimientos:', error);
    }
  };

  return (
    <div className="bg-white rounded-lg shadow-md p-6">
      <h1 className="text-3xl font-bold text-gray-800 mb-6">Kardex de Productos</h1>

      {loading ? (
        <div className="text-center py-8">Cargando...</div>
      ) : (
        <div className="overflow-x-auto">
          <table className="w-full">
            <thead className="bg-gray-200">
              <tr>
                <th className="p-3 text-left">ID</th>
                <th className="p-3 text-left">Producto</th>
                <th className="p-3 text-left">Stock Actual</th>
                <th className="p-3 text-left">Costo</th>
                <th className="p-3 text-left">Precio Venta</th>
                <th className="p-3 text-left">Acciones</th>
              </tr>
            </thead>
            <tbody>
              {kardex.map((item) => (
                <tr key={item.idProducto} className="border-b hover:bg-gray-50">
                  <td className="p-3">{item.idProducto}</td>
                  <td className="p-3 font-medium">{item.nombreProducto}</td>
                  <td className="p-3">
                    <span className={`font-bold ${item.stockActual < 10 ? 'text-red-600' : item.stockActual < 50 ? 'text-yellow-600' : 'text-green-600'}`}>
                      {item.stockActual}
                    </span>
                  </td>
                  <td className="p-3">S/ {item.costo.toFixed(2)}</td>
                  <td className="p-3">S/ {item.precioVenta.toFixed(2)}</td>
                  <td className="p-3">
                    <button
                      onClick={() => verMovimientos(item)}
                      className="bg-blue-500 text-white px-4 py-2 rounded hover:bg-blue-600"
                    >
                      📋 Ver Movimientos
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>

          {kardex.length === 0 && (
            <div className="text-center py-8 text-gray-500">
              No hay productos en el kardex
            </div>
          )}
        </div>
      )}

      {/* Modal de Movimientos */}
      {showModal && (
        <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center z-50">
          <div className="bg-white rounded-lg p-6 w-3/4 max-w-4xl max-h-[80vh] overflow-auto">
            <div className="flex justify-between items-center mb-4">
              <h3 className="text-2xl font-bold">
                Movimientos: {productoSeleccionado?.nombreProducto}
              </h3>
              <button
                onClick={() => setShowModal(false)}
                className="text-gray-500 hover:text-gray-700 text-2xl"
              >
                ×
              </button>
            </div>

            <div className="mb-4 p-4 bg-blue-50 rounded">
              <div className="grid grid-cols-3 gap-4">
                <div>
                  <span className="text-gray-600">Stock Actual:</span>
                  <span className="ml-2 font-bold text-xl">{productoSeleccionado?.stockActual}</span>
                </div>
                <div>
                  <span className="text-gray-600">Costo:</span>
                  <span className="ml-2 font-bold">S/ {productoSeleccionado?.costo.toFixed(2)}</span>
                </div>
                <div>
                  <span className="text-gray-600">Precio Venta:</span>
                  <span className="ml-2 font-bold">S/ {productoSeleccionado?.precioVenta.toFixed(2)}</span>
                </div>
              </div>
            </div>

            <table className="w-full">
              <thead className="bg-gray-200">
                <tr>
                  <th className="p-3 text-left">Fecha</th>
                  <th className="p-3 text-left">Tipo Movimiento</th>
                  <th className="p-3 text-left">Cantidad</th>
                </tr>
              </thead>
              <tbody>
                {movimientos.map((mov, index) => (
                  <tr key={index} className="border-b">
                    <td className="p-3">{new Date(mov.fechaRegistro).toLocaleString('es-PE')}</td>
                    <td className="p-3">
                      <span className={`px-3 py-1 rounded-full text-white ${mov.tipoMovimiento === 'Entrada' ? 'bg-green-500' : 'bg-red-500'}`}>
                        {mov.tipoMovimiento === 'Entrada' ? '📥 Entrada' : '📤 Salida'}
                      </span>
                    </td>
                    <td className="p-3 font-bold">{mov.cantidad}</td>
                  </tr>
                ))}
              </tbody>
            </table>

            {movimientos.length === 0 && (
              <div className="text-center py-8 text-gray-500">
                No hay movimientos para este producto
              </div>
            )}

            <div className="mt-6 flex justify-end">
              <button
                onClick={() => setShowModal(false)}
                className="bg-gray-300 text-gray-700 px-6 py-2 rounded hover:bg-gray-400"
              >
                Cerrar
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
