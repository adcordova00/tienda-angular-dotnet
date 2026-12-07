# Tienda: CRUD con Angular y .NET (EF Core scaffolding)

Sistema de tienda con **ASP.NET Core 9 Web API**, **Angular 19** y base de datos **SQLite**.
Las clases de entidad y el `DbContext` se generaron con **scaffolding de EF Core (database first)** a partir del
script `database/schema.sql`.

## Base de datos (5 entidades, 5 atributos cada una)

| Entidad | Atributos | Relación |
|---|---|---|
| `Categorias` | Id, Nombre, Descripcion, Activa, FechaCreacion | 1 : N con Productos |
| `Productos` | Id, Nombre, Precio, Stock, CategoriaId | N : 1 con Categorias · 1 : N con DetallePedidos |
| `Clientes` | Id, Nombre, Email, Telefono, Ciudad | 1 : N con Pedidos |
| `Pedidos` | Id, Fecha, Estado, Total, ClienteId | N : 1 con Clientes · 1 : N con DetallePedidos |
| `DetallePedidos` | Id, PedidoId, ProductoId, Cantidad, PrecioUnitario | N : 1 con Pedidos y con Productos |

```
Categorias 1──N Productos 1──N DetallePedidos N──1 Pedidos N──1 Clientes
```

## Scaffolding

```bash
cd backend/src/Backend.Api
dotnet ef dbcontext scaffold "Data Source=../../../database/tienda.db" Microsoft.EntityFrameworkCore.Sqlite \
  --context TiendaContext --context-dir Data --output-dir Models --no-onconfiguring --force
```

Para recrear la base desde cero: `sqlite3 database/tienda.db < database/schema.sql` (el repo ya incluye `tienda.db` con datos de ejemplo).

## API (CRUD completo: GET, GET/{id}, POST, PUT/{id}, DELETE/{id})

`/api/categorias` · `/api/productos` · `/api/clientes` · `/api/pedidos` · `/api/detalles`

Se valida la existencia de las claves foráneas (400) y se impide borrar registros que otros referencian (409).

## Requisitos

- .NET SDK 9
- Node.js 20.19+ (o 22+) y npm

## Ejecutar

Backend (http://localhost:5200):

```bash
cd backend/src/Backend.Api
dotnet run --launch-profile http
```

Frontend (http://localhost:4200):

```bash
cd frontend
npm install
npm start
```

## Estructura

```
database/   schema.sql + tienda.db (SQLite)
backend/    src/Backend.Api (Controllers, Dtos, Data y Models generados por scaffold)
frontend/   Angular: pantalla CRUD reutilizable para las 5 entidades (core/entities.ts)
```
