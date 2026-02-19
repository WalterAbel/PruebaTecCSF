import { Link, Outlet, useNavigate } from 'react-router-dom';
import { useAuthStore } from '../store/authStore';

export default function Layout() {
  const { user, logout } = useAuthStore();
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  return (
    <div className="min-h-screen bg-gray-100">
      {/* Navbar */}
      <nav className="bg-white shadow-lg">
        <div className="max-w-7xl mx-auto px-4">
          <div className="flex justify-between items-center h-16">
            <div className="flex space-x-8">
              <Link to="/" className="text-xl font-bold text-blue-600">
                Inventario
              </Link>
              <Link
                to="/compras"
                className="flex items-center text-gray-700 hover:text-blue-600 transition"
              >
                📦 Compras
              </Link>
              <Link
                to="/ventas"
                className="flex items-center text-gray-700 hover:text-blue-600 transition"
              >
                💰 Ventas
              </Link>
              <Link
                to="/kardex"
                className="flex items-center text-gray-700 hover:text-blue-600 transition"
              >
                📊 Kardex
              </Link>
              <Link
                to="/productos"
                className="flex items-center text-gray-700 hover:text-blue-600 transition"
              >
                📝 Productos
              </Link>
            </div>

            <div className="flex items-center space-x-4">
              <span className="text-gray-700">
                👤 {user?.username}
              </span>
              <button
                onClick={handleLogout}
                className="bg-red-500 text-white px-4 py-2 rounded-md hover:bg-red-600 transition"
              >
                Cerrar Sesión
              </button>
            </div>
          </div>
        </div>
      </nav>

      {/* Main Content */}
      <main className="max-w-7xl mx-auto px-4 py-8">
        <Outlet />
      </main>
    </div>
  );
}
