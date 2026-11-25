USE WarmatDB;
GO

CREATE TABLE Disciplinas (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(255) NOT NULL DEFAULT ''
);

CREATE TABLE Marcas (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(50) NOT NULL,
    Pais NVARCHAR(50) NOT NULL
);

CREATE TABLE Productos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Talla NVARCHAR(20) NOT NULL,
    Precio DECIMAL(10, 2) NOT NULL CHECK (Precio > 0),
    Stock INT NOT NULL CHECK (Stock >= 0),
    EsHomologado BIT NOT NULL DEFAULT 0,
    DisciplinaId INT NOT NULL,
    MarcaId INT NOT NULL,
    CONSTRAINT FK_Productos_Disciplinas FOREIGN KEY (DisciplinaId) REFERENCES Disciplinas(Id),
    CONSTRAINT FK_Productos_Marcas FOREIGN KEY (MarcaId) REFERENCES Marcas(Id)
);

CREATE TABLE Clientes (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Email NVARCHAR(150) NOT NULL UNIQUE,
    FechaNacimiento DATETIME2 NOT NULL,
    EsCompetidor BIT NOT NULL DEFAULT 0
);

CREATE TABLE Pedidos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FechaCompra DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    Total DECIMAL(10, 2) NOT NULL CHECK (Total > 0),
    Entregado BIT NOT NULL DEFAULT 0,
    ClienteId INT NOT NULL,
    ProductoId INT NOT NULL,
    CONSTRAINT FK_Pedidos_Clientes FOREIGN KEY (ClienteId) REFERENCES Clientes(Id),
    CONSTRAINT FK_Pedidos_Productos FOREIGN KEY (ProductoId) REFERENCES Productos(Id)
);
GO