import { Link } from 'react-router-dom';

export default function Dashboard() {
  return (
    <div>
      <h1 className="text-3xl font-bold text-gray-800 mb-8">Dashboard</h1>
      
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
        <Link to="/compras" className="bg-blue-500 text-white p-6 rounded-lg shadow-lg hover:bg-blue-600 transition">
          <div className="text-4xl mb-2">📦</div>
          <h3 className="text-xl font-bold">Compras</h3>
          <p className="text-sm">Registrar nuevas compras</p>
        </Link>

        <Link to="/ventas" className="bg-green-500 text-white p-6 rounded-lg shadow-lg hover:bg-green-600 transition">
          <div className="text-4xl mb-2">💰</div>
          <h3 className="text-xl font-bold">Ventas</h3>
          <p className="text-sm">Registrar nuevas ventas</p>
        </Link>

        <Link to="/kardex" className="bg-purple-500 text-white p-6 rounded-lg shadow-lg hover:bg-purple-600 transition">
          <div className="text-4xl mb-2">📊</div>
          <h3 className="text-xl font-bold">Kardex</h3>
          <p className="text-sm">Ver stock y movimientos</p>
        </Link>

        <Link to="/productos" className="bg-yellow-500 text-white p-6 rounded-lg shadow-lg hover:bg-yellow-600 transition">
          <div className="text-4xl mb-2">📝</div>
          <h3 className="text-xl font-bold">Productos</h3>
          <p className="text-sm">Gestionar productos</p>
        </Link>
      </div>

      <div className="mt-12 bg-white p-6 rounded-lg shadow-md">
        <h2 className="text-2xl font-bold mb-4">Bienvenido al Sistema de Inventario</h2>
        <p className="text-gray-600">
          Este sistema permite gestionar el inventario, compras y ventas de tu negocio.
          Utiliza el menú de navegación para acceder a las diferentes funcionalidades.
        </p>
      </div>
    </div>
  );
}
