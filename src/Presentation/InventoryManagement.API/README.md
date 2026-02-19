# Backend API - Inventory Management System

API REST desarrollada en .NET 8 para gestión de inventario, compras y ventas.

## 🚀 Características

- ✅ Autenticación JWT (30 minutos de expiration)
- ✅ Base de datos SQL Server con 8 tablas
- ✅ 8 servicios REST completamente funcionales
- ✅ CRUD de productos, compras y ventas
- ✅ Kardex con historial de movimientos
- ✅ Swagger/OpenAPI Documentation
- ✅ CORS configurado para frontend
- ✅ Patrones de diseño (Repository, Service Layer)
- ✅ SOLID Principles

## 🏗️ Arquitectura

```
Clean Architecture
├── Domain Layer          (Entidades)
├── Application Layer     (Servicios, DTOs)
├── Infrastructure Layer  (Base datos, Repositorio)
└── Presentation Layer    (API Controllers)
```

## 📊 Entidades

| Tabla | Descripción |
|-------|-------------|
| **Users** | Usuarios del sistema |
| **Productos** | Catálogo de productos |
| **CompraCab/Det** | Registro de compras |
| **VentaCab/Det** | Registro de ventas |
| **MovimientoCab/Det** | Historial de movimientos |

## 🔐 Autenticación

### JWT Configuration
```json
{
  "Jwt": {
    "Key": "tu_clave_secreta_muy_larga_aqui",
    "Issuer": "InventoryApi",
    "Audience": "InventoryClient",
    "ExpiryMinutes": 30
  }
}
```

### Credenciales por Defecto
- **Usuario:** admin
- **Contraseña:** Admin123!

### Obtener Token
```bash
POST /api/auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "Admin123!"
}

# Response
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiresIn": 1800,
  "message": "Login successful"
}
```

## 📡 Endpoints API

### Autenticación
```
POST   /api/auth/login          - Autenticación
POST   /api/auth/register       - Registro de usuario
```

### Productos
```
GET    /api/productos           - Listar todos
GET    /api/productos/{id}      - Obtener uno
POST   /api/productos           - Crear
PUT    /api/productos/{id}      - Actualizar
DELETE /api/productos/{id}      - Eliminar
```

### Compras
```
GET    /api/compras             - Listar compras
POST   /api/compras             - Registrar compra
```

### Ventas
```
GET    /api/ventas              - Listar ventas
POST   /api/ventas              - Registrar venta
```

### Kardex
```
GET    /api/kardex              - Stock actual
GET    /api/kardex/{id}/movimientos - Movimientos
```

## 🔧 Configuración

### appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.; Database=InventoryManagementDb; Integrated Security=true; TrustServerCertificate=true"
  },
  "Jwt": {
    "Key": "your_secret_key_here_make_it_long_enough_for_256bits",
    "Issuer": "InventoryApi",
    "Audience": "InventoryClient",
    "ExpiryMinutes": 30
  }
}
```

## 📦 Dependencias

- .NET 8.0
- Entity Framework Core 8.0.0
- Microsoft.AspNetCore.Authentication.JwtBearer 8.0.0
- BCrypt.Net-Next 4.0.3
- AutoMapper 12.0.1
- FluentValidation 11.9.0
- Swashbuckle.AspNetCore 6.5.0

## 🚀 Ejecución

### Prerequisitos
- .NET 8 SDK
- SQL Server (Express o Developer)

### Pasos

```bash
# 1. Restaurar dependencias
dotnet restore

# 2. Crear base de datos (si no existe)
dotnet ef database update --project src/Infrastructure/InventoryManagement.Infrastructure --startup-project src/Presentation/InventoryManagement.API

# 3. Ejecutar
dotnet run --project src/Presentation/InventoryManagement.API

# 4. Acceder a Swagger
# http://localhost:5143/swagger
```

## 💾 Base de Datos

### Crear Migración
```bash
dotnet ef migrations add MigrationName --project src/Infrastructure/InventoryManagement.Infrastructure --startup-project src/Presentation/InventoryManagement.API
```

### Aplicar Migración
```bash
dotnet ef database update --project src/Infrastructure/InventoryManagement.Infrastructure --startup-project src/Presentation/InventoryManagement.API
```

### Eliminar Migraciones
```bash
dotnet ef migrations remove --project src/Infrastructure/InventoryManagement.Infrastructure --startup-project src/Presentation/InventoryManagement.API
```

## 📝 Ejemplo de Uso

### 1. Login
```bash
curl -X POST "https://localhost:7000/api/auth/login" \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"Admin123!"}'
```

### 2. Crear Producto (con token)
```bash
curl -X POST "https://localhost:7000/api/productos" \
  -H "Authorization: Bearer <TOKEN>" \
  -H "Content-Type: application/json" \
  -d '{
    "nombreProducto": "Laptop Dell",
    "nroLote": "LOT001",
    "costo": 1500.00
  }'
```

### 3. Registrar Compra
```bash
curl -X POST "https://localhost:7000/api/compras" \
  -H "Authorization: Bearer <TOKEN>" \
  -H "Content-Type: application/json" \
  -d '{
    "detalles": [
      {
        "idProducto": 1,
        "cantidad": 5,
        "precio": 1500.00
      }
    ]
  }'
```

### 4. Registrar Venta
```bash
curl -X POST "https://localhost:7000/api/ventas" \
  -H "Authorization: Bearer <TOKEN>" \
  -H "Content-Type: application/json" \
  -d '{
    "detalles": [
      {
        "idProducto": 1,
        "cantidad": 2
      }
    ]
  }'
```

### 5. Ver Kardex
```bash
curl -X GET "https://localhost:7000/api/kardex" \
  -H "Authorization: Bearer <TOKEN>"
```

## 🔒 Seguridad

- JWT con expiración de 30 minutos
- Contraseñas hasheadas con BCrypt
- CORS restringido a frontend
- Rutas protegidas con [Authorize]
- Validación de entrada con FluentValidation

## 📊 Diagrama de Flujo

```
[Cliente] 
    ↓
[Login] → Obtiene JWT Token
    ↓
[Peticiones Autenticadas] → Incluye token en headers
    ↓
[API] → Valida token JWT
    ↓
[Servicios] → Lógica de negocio
    ↓
[Repository] → Acceso a datos
    ↓
[SQL Server] → Base de datos
```

## 🐛 Troubleshooting

| Problema | Solución |
|----------|----------|
| Token inválido | Generar nuevo token con login |
| Error de conexión BD | Verificar ConnectionString en appsettings.json |
| CORS error | Verificar configuración en Program.cs |
| Puerto ocupado | Cambiar puerto en launchSettings.json |

## 📚 Archivos Importantes

- `Program.cs` - Configuración principal
- `appsettings.json` - Configuración de bases de datos y JWT
- `src/*/` - Capas de arquitectura
- `Migrations/` - Historial de cambios de BD

## 🎯 Próximas Mejoras

- [ ] Roles y permisos por usuario
- [ ] Auditoría de cambios
- [ ] Reportes avanzados
- [ ] Paginación de resultados
- [ ] Cacheo de datos
- [ ] Documentación de API en PDF

---

**¡Backend listo para producción!** 🚀
