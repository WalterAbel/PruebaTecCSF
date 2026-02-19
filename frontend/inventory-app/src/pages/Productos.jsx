import { useState, useEffect } from 'react';
import { productoService } from '../services';

export default function Productos() {
  const [productos, setProductos] = useState([]);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState({ type: '', text: '' });

  useEffect(() => {
    cargarProductos();
  }, []);

  const cargarProductos = async () => {
    setLoading(true);
    try {
      const response = await productoService.getAll();
      setProductos(response.data);
    } catch (error) {
      setMessage({ type: 'error', text: 'Error al cargar productos' });
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="bg-white rounded-lg shadow-md p-6">
      <h1 className="text-3xl font-bold text-gray-800 mb-6">Gestión de Productos</h1>

      {message.text && (
        <div className={`mb-4 p-4 rounded ${message.type === 'success' ? 'bg-green-100 text-green-700' : 'bg-red-100 text-red-700'}`}>
          {message.text}
        </div>
      )}

      {loading ? (
        <div className="text-center py-8">Cargando...</div>
      ) : (
        <div className="overflow-x-auto">
          <table className="w-full">
            <thead className="bg-gray-200">
              <tr>
                <th className="p-3 text-left">ID</th>
                <th className="p-3 text-left">Nombre</th>
                <th className="p-3 text-left">Nro. Lote</th>
                <th className="p-3 text-left">Costo</th>
                <th className="p-3 text-left">Precio Venta</th>
                <th className="p-3 text-left">Fecha Registro</th>
              </tr>
            </thead>
            <tbody>
              {productos.map((producto) => (
                <tr key={producto.id} className="border-b hover:bg-gray-50">
                  <td className="p-3">{producto.id}</td>
                  <td className="p-3 font-medium">{producto.nombreProducto}</td>
                  <td className="p-3">{producto.nroLote}</td>
                  <td className="p-3">S/ {producto.costo.toFixed(2)}</td>
                  <td className="p-3">S/ {producto.precioVenta.toFixed(2)}</td>
                  <td className="p-3">{new Date(producto.fecRegistro).toLocaleDateString('es-PE')}</td>
                </tr>
              ))}
            </tbody>
          </table>

          {productos.length === 0 && (
            <div className="text-center py-8 text-gray-500">
              No hay productos registrados
            </div>
          )}
        </div>
      )}
    </div>
  );
}
