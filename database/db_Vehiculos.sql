CREATE DATABASE dsw1_t2_paucar;
GO

USE dsw1_t2_paucar;
GO

CREATE TABLE dbo.Vehiculos
(
Id INT IDENTITY(1,1) PRIMARY KEY,
Placa VARCHAR(10) NOT NULL,
Marca VARCHAR(60) NOT NULL,
Modelo VARCHAR(60) NOT NULL,
Anio INT NOT NULL,
Precio DECIMAL(10,2) NOT NULL,
Estado VARCHAR(20) NOT NULL
);
GO

INSERT INTO dbo.Vehiculos (Placa, Marca, Modelo, Anio, Precio, Estado)
VALUES
('ABC-123', 'Toyota', 'Corolla', 2022, 65000.00, 'Disponible'),
('DEF-456', 'Hyundai', 'Accent', 2021, 52000.00, 'Disponible'),
('GHI-789', 'Kia', 'Sportage', 2023, 89000.00, 'Mantenimiento');
GO

CREATE PROCEDURE dbo.usp_ListarVehiculos
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Placa, Marca, Modelo, Anio, Precio, Estado
    FROM dbo.Vehiculos
    ORDER BY Id DESC;
END;
GO

CREATE PROCEDURE dbo.usp_ObtenerVehiculo
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Placa, Marca, Modelo, Anio, Precio, Estado
    FROM dbo.Vehiculos
    WHERE Id = @Id;
END;
GO

CREATE PROCEDURE dbo.usp_RegistrarVehiculo
    @Placa VARCHAR(10),
    @Marca VARCHAR(60),
    @Modelo VARCHAR(60),
    @Anio INT,
    @Precio DECIMAL(10,2),
    @Estado VARCHAR(20),
    @IdGenerado INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Vehiculos (Placa, Marca, Modelo, Anio, Precio, Estado)
    VALUES (@Placa, @Marca, @Modelo, @Anio, @Precio, @Estado);
    SET @IdGenerado = CONVERT(INT, SCOPE_IDENTITY());
END;
GO

CREATE PROCEDURE dbo.usp_ActualizarVehiculo
    @Id INT,
    @Placa VARCHAR(10),
    @Marca VARCHAR(60),
    @Modelo VARCHAR(60),
    @Anio INT,
    @Precio DECIMAL(10,2),
    @Estado VARCHAR(20)
AS
BEGIN
    UPDATE dbo.Vehiculos
    SET Placa = @Placa,
        Marca = @Marca,
        Modelo = @Modelo,
        Anio = @Anio,
        Precio = @Precio,
        Estado = @Estado
    WHERE Id = @Id;
END;
GO

CREATE PROCEDURE dbo.usp_EliminarVehiculo
    @Id INT
AS
BEGIN
    DELETE FROM dbo.Vehiculos WHERE Id = @Id;
END;
GO

CREATE PROCEDURE dbo.usp_BuscarVehiculos
    @Marca VARCHAR(60),
    @Modelo VARCHAR(60)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Placa, Marca, Modelo, Anio, Precio, Estado
    FROM dbo.Vehiculos
    WHERE (@Marca = '' OR Marca LIKE '%' + @Marca + '%')
      AND (@Modelo = '' OR Modelo LIKE '%' + @Modelo + '%')
    ORDER BY Marca, Modelo;
END;
GO

CREATE PROCEDURE dbo.usp_CambiarEstadoVehiculo
    @Id INT,
    @EstadoEsperado VARCHAR(20),
    @NuevoEstado VARCHAR(20)
AS
BEGIN
    UPDATE dbo.Vehiculos
    SET Estado = @NuevoEstado
    WHERE Id = @Id AND Estado = @EstadoEsperado;
END;
GO