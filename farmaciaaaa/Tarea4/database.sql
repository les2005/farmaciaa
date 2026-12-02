-- : la app crea la tabla sola con EnsureCreated().
CREATE DATABASE FarmaciaDb;
GO
USE FarmaciaDb;
GO
CREATE TABLE Medicamentos (
    Id       INT IDENTITY(1,1) PRIMARY KEY,
    Nombre   NVARCHAR(50)  NOT NULL,
    Precio   DECIMAL(18,2) NOT NULL CHECK (Precio > 0 AND Precio <= 999999),
    Cantidad INT           NOT NULL CHECK (Cantidad BETWEEN 0 AND 1000)
);
