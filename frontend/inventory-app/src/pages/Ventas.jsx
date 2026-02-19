import { useState, useEffect } from 'react';
import { ventaService, productoService, kardexService } from '../services';

export default function Ventas() {
  const [productos, setProductos] = useState([]);
  const [kardex, setKardex] = useState([]);
  const [detalles, setDetalles] = useState([]);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState({ type: '', text: '' });

  useEffect(() => {
    cargarDatos();
  }, []);

  const cargarDatos = async () => {
    try {
      const [prodResponse, kardexResponse] = await Promise.all([
        productoService.getAll(),
        kardexService.getAll()
      ]);
      setProductos(prodResponse.data);
      setKardex(kardexResponse.data);
    } catch (error) {
      console.error('Error al cargar datos:', error);
    }
  };

  const agregarDetalle = () => {
    setDetalles([
      ...detalles,
      { idProducto: '', cantidad: 1 }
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

  const getProductoInfo = (idProducto) => {
    const producto = productos.find((p) => p.id === parseInt(idProducto));
    const stockInfo = kardex.find((k) => k.idProducto === parseInt(idProducto));
    return {
      precioVenta: producto?.precioVenta || 0,
      stock: stockInfo?.stockActual || 0
    };
  };

  const calcularTotales = () => {
    let subTotal = 0;
    let error = '';

    detalles.forEach((d) => {
      if (d.idProducto) {
        const { precioVenta, stock } = getProductoInfo(d.idProducto);
        if (d.cantidad > stock) {
          error = `Stock insuficiente para el producto seleccionado (Disponible: ${stock})`;
        }
        subTotal += d.cantidad * precioVenta;
      }
    });

    const igv = subTotal * 0.18;
    const total = subTotal + igv;
    return { subTotal, igv, total, error };
  };

  const registrarVenta = async () => {
    if (detalles.length === 0) {
      setMessage({ type: 'error', text: 'Agregue al menos un producto' });
      return;
    }

    const { error } = calcularTotales();
    if (error) {
      setMessage({ type: 'error', text: error });
      return;
    }

    setLoading(true);
    try {
      await ventaService.create({ detalles });
      setMessage({ type: 'success', text: 'Venta registrada exitosamente' });
      setDetalles([]);
      cargarDatos();
    } catch (error) {
      setMessage({ type: 'error', text: error.response?.data?.message || 'Error al registrar venta' });
    } finally {
      setLoading(false);
    }
  };

  const { subTotal, igv, total, error } = calcularTotales();

  return (
    <div className="bg-white rounded-lg shadow-md p-6">
      <h1 className="text-3xl font-bold text-gray-800 mb-6">Registrar Venta</h1>

      {message.text && (
        <div className={`mb-4 p-4 rounded ${message.type === 'success' ? 'bg-green-100 text-green-700' : 'bg-red-100 text-red-700'}`}>
          {message.text}
        </div>
      )}

      {error && (
        <div className="mb-4 p-4 rounded bg-yellow-100 text-yellow-700">
          ⚠️ {error}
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
            <th className="p-3 text-left">Stock Disponible</th>
            <th className="p-3 text-left">Precio Venta</th>
            <th className="p-3 text-left">Cantidad</th>
            <th className="p-3 text-left">Subtotal</th>
            <th className="p-3 text-left">IGV</th>
            <th className="p-3 text-left">Total</th>
            <th className="p-3 text-left">Acciones</th>
          </tr>
        </thead>
        <tbody>
          {detalles.map((detalle, index) => {
            const { precioVenta, stock } = detalle.idProducto ? getProductoInfo(detalle.idProducto) : { precioVenta: 0, stock: 0 };
            const subtotalDetalle = detalle.cantidad * precioVenta;
            const igvDetalle = subtotalDetalle * 0.18;
            const totalDetalle = subtotalDetalle + igvDetalle;

            return (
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
                  <span className={stock < 10 ? 'text-red-600 font-bold' : 'text-green-600'}>
                    {stock}
                  </span>
                </td>
                <td className="p-3">S/ {precioVenta.toFixed(2)}</td>
                <td className="p-3">
                  <input
                    type="number"
                    min="1"
                    max={stock}
                    value={detalle.cantidad}
                    onChange={(e) => actualizarDetalle(index, 'cantidad', parseInt(e.target.value))}
                    className={`w-20 border rounded px-2 py-1 ${detalle.cantidad > stock ? 'border-red-500' : 'border-gray-300'}`}
                  />
                </td>
                <td className="p-3">S/ {subtotalDetalle.toFixed(2)}</td>
                <td className="p-3">S/ {igvDetalle.toFixed(2)}</td>
                <td className="p-3 font-bold">S/ {totalDetalle.toFixed(2)}</td>
                <td className="p-3">
                  <button
                    onClick={() => eliminarDetalle(index)}
                    className="text-red-500 hover:text-red-700"
                  >
                    🗑️
                  </button>
                </td>
              </tr>
            );
          })}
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
        onClick={registrarVenta}
        disabled={loading || detalles.length === 0 || !!error}
        className="w-full bg-green-600 text-white py-3 rounded-md hover:bg-green-700 disabled:opacity-50"
      >
        {loading ? 'Registrando...' : 'Registrar Venta'}
      </button>
    </div>
  );
}
