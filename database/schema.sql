PRAGMA foreign_keys = ON;

CREATE TABLE Categorias (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    Nombre        TEXT    NOT NULL UNIQUE,
    Descripcion   TEXT,
    Activa        INTEGER NOT NULL DEFAULT 1,
    FechaCreacion TEXT    NOT NULL DEFAULT (date('now'))
);

CREATE TABLE Productos (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    Nombre      TEXT    NOT NULL,
    Precio      REAL    NOT NULL CHECK (Precio >= 0),
    Stock       INTEGER NOT NULL DEFAULT 0 CHECK (Stock >= 0),
    CategoriaId INTEGER NOT NULL REFERENCES Categorias (Id)
);

CREATE TABLE Clientes (
    Id       INTEGER PRIMARY KEY AUTOINCREMENT,
    Nombre   TEXT NOT NULL,
    Email    TEXT NOT NULL UNIQUE,
    Telefono TEXT,
    Ciudad   TEXT
);

CREATE TABLE Pedidos (
    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
    Fecha     TEXT NOT NULL DEFAULT (date('now')),
    Estado    TEXT NOT NULL DEFAULT 'Pendiente',
    Total     REAL NOT NULL DEFAULT 0,
    ClienteId INTEGER NOT NULL REFERENCES Clientes (Id)
);

CREATE TABLE DetallePedidos (
    Id             INTEGER PRIMARY KEY AUTOINCREMENT,
    PedidoId       INTEGER NOT NULL REFERENCES Pedidos (Id) ON DELETE CASCADE,
    ProductoId     INTEGER NOT NULL REFERENCES Productos (Id),
    Cantidad       INTEGER NOT NULL CHECK (Cantidad > 0),
    PrecioUnitario REAL    NOT NULL CHECK (PrecioUnitario >= 0)
);

INSERT INTO Categorias (Nombre, Descripcion) VALUES
    ('Bebidas', 'Gaseosas, jugos y agua'),
    ('Snacks', 'Papas, galletas y dulces'),
    ('Lácteos', 'Leche, queso y yogur');

INSERT INTO Productos (Nombre, Precio, Stock, CategoriaId) VALUES
    ('Agua 500 ml', 0.60, 120, 1),
    ('Jugo de naranja 1 L', 1.80, 40, 1),
    ('Papas fritas', 1.25, 80, 2),
    ('Galletas de chocolate', 0.95, 60, 2),
    ('Leche entera 1 L', 1.10, 50, 3),
    ('Yogur natural', 0.85, 35, 3);

INSERT INTO Clientes (Nombre, Email, Telefono, Ciudad) VALUES
    ('Ana Torres', 'ana@correo.com', '0991112233', 'Quito'),
    ('Luis Mena', 'luis@correo.com', '0984445566', 'Guayaquil');

INSERT INTO Pedidos (Fecha, Estado, Total, ClienteId) VALUES
    ('2026-12-01', 'Entregado', 3.65, 1),
    ('2026-12-03', 'Pendiente', 2.95, 2);

INSERT INTO DetallePedidos (PedidoId, ProductoId, Cantidad, PrecioUnitario) VALUES
    (1, 1, 2, 0.60),
    (1, 3, 1, 1.25),
    (1, 4, 1, 0.95),
    (2, 2, 1, 1.80),
    (2, 5, 1, 1.10);
