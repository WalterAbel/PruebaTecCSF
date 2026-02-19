# Prueba Técnica - Sistema de Gestión de Inventario

## Requisitos
- .NET 8 SDK
- SQL Server local
- Node.js LTS

## Backend
```bash
cd src/Presentation/InventoryManagement.API
dotnet run --launch-profile https
```
Swagger: https://localhost:7008/swagger (o http://localhost:5143/swagger)

## Base de datos
```bash
dotnet ef database update --project src/Infrastructure/InventoryManagement.Infrastructure --startup-project src/Presentation/InventoryManagement.API
```

## Frontend
```bash
cd frontend/inventory-app
npm install
npm run dev
```
App: http://localhost:5173

## Credenciales
- Usuario: admin
- Contraseña: Admin123!

## Postman
Importa la colección: Postman-Collection.json
