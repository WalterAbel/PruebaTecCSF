# Sistema de Inventario - Frontend

Frontend desarrollado en React + Vite + Tailwind CSS para el sistema de gestión de inventario, compras y ventas.

## 🚀 Características

- ✅ Autenticación JWT con interceptores Axios
- ✅ Gestión de Compras con formulario maestro-detalle
- ✅ Modal para crear productos al vuelo
- ✅ Gestión de Ventas con validación de stock en tiempo real
- ✅ Cálculo automático de IGV (18%)
- ✅ Kardex con visualización de stock y movimientos
- ✅ Interfaz responsive con Tailwind CSS
- ✅ Gestión de estado global con Zustand

## 📋 Requisitos Previos

- Node.js 18+ y npm
- Backend API corriendo en https://localhost:7000

## 🛠️ Instalación

```bash
# 1. Instalar dependencias
npm install

# 2. Ejecutar en modo desarrollo
npm run dev

# 3. Abrir en el navegador
# http://localhost:5173
```

## 🔐 Credenciales por Defecto

- **Usuario:** admin
- **Contraseña:** Admin123!

## 📦 Scripts Disponibles

```bash
npm run dev       # Modo desarrollo
npm run build     # Build para producción
npm run preview   # Preview del build
npm run lint      # Linter
```

## 🏗️ Estructura del Proyecto

```
src/
├── components/       # Componentes reutilizables
│   ├── Layout.jsx
│   └── ProtectedRoute.jsx
├── pages/           # Páginas de la aplicación
│   ├── Login.jsx
│   ├── Dashboard.jsx
│   ├── Compras.jsx
│   ├── Ventas.jsx
│   ├── Kardex.jsx
│   └── Productos.jsx
├── services/        # Servicios API
│   ├── api.js
│   └── index.js
├── store/           # Estado global (Zustand)
│   └── authStore.js
├── App.jsx          # Componente principal
└── main.jsx         # Punto de entrada
```

## 🔧 Configuración

El archivo `vite.config.js` está configurado con un proxy hacia el backend:

```javascript
server: {
  port: 5173,
  proxy: {
    '/api': {
      target: 'https://localhost:7000',
      changeOrigin: true,
      secure: false
    }
  }
}
```

## 📱 Funcionalidades

### 1. Login
- Autenticación con JWT
- Almacenamiento en localStorage
- Redirección automática

### 2. Compras
- Agregar múltiples productos
- Modal para crear producto nuevo
- Cálculos automáticos de totales e IGV
- Actualización automática de costos y precios

### 3. Ventas
- Validación de stock en tiempo real
- Alertas de stock insuficiente
- Cálculo automático de precios
- Prevención de ventas sin stock

### 4. Kardex
- Visualización de stock por producto
- Modal con historial de movimientos
- Identificación visual de entradas/salidas
- Indicadores de stock bajo

## 🎨 Tecnologías Utilizadas

- **React 18** - Framework UI
- **Vite** - Build tool
- **React Router DOM 6** - Enrutamiento
- **Axios** - Cliente HTTP
- **Zustand** - State Management
- **Tailwind CSS** - Estilos

## 📝 Notas

- El token JWT expira en 30 minutos
- Las peticiones incluyen automáticamente el token
- Logout automático si el token expira
- CORS está configurado para aceptar peticiones del frontend
