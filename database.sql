USE master;
GO

IF DB_ID('PruebaTecnicaDB') IS NOT NULL
BEGIN
    ALTER DATABASE PruebaTecnicaDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE PruebaTecnicaDB;
END
GO

CREATE DATABASE PruebaTecnicaDB;
GO

USE PruebaTecnicaDB;
GO

CREATE TABLE Usuarios (
    id_usuario INT IDENTITY(1,1) PRIMARY KEY,
    usuario VARCHAR(50) NOT NULL,
    password VARCHAR(50) NOT NULL
);

INSERT INTO Usuarios (usuario, password) VALUES ('admin', 'admin123');
GO

CREATE TABLE EstadoCivil (
    id_estado INT IDENTITY(1,1) PRIMARY KEY,
    descripcion VARCHAR(50) NOT NULL
);

INSERT INTO EstadoCivil (descripcion) VALUES ('Soltero(a)'), ('Casado(a)'), ('Divorciado(a)'), ('Viudo(a)'), ('Unión Libre');
GO

CREATE TABLE SEVECLIE (
    id_clie INT IDENTITY(1,1) PRIMARY KEY,
    cedula VARCHAR(20) NOT NULL,
    nombre VARCHAR(100) NOT NULL,
    genero CHAR(1) NOT NULL,
    fecha_nac DATE NOT NULL,
    id_estado_civil INT NOT NULL,
    CONSTRAINT FK_SEVECLIE_EstadoCivil FOREIGN KEY (id_estado_civil) REFERENCES EstadoCivil(id_estado)
);
GO

CREATE PROCEDURE SP_SEVECLIE_Mant
    @Action CHAR(1),
    @id_clie INT = NULL,
    @cedula VARCHAR(20) = NULL,
    @nombre VARCHAR(100) = NULL,
    @genero CHAR(1) = NULL,
    @fecha_nac DATE = NULL,
    @id_estado_civil INT = NULL,
    @Filtro VARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Action = 'I'
    BEGIN
        INSERT INTO SEVECLIE (cedula, nombre, genero, fecha_nac, id_estado_civil)
        VALUES (@cedula, @nombre, @genero, @fecha_nac, @id_estado_civil);
    END
    ELSE IF @Action = 'U'
    BEGIN
        UPDATE SEVECLIE
        SET cedula = @cedula,
            nombre = @nombre,
            genero = @genero,
            fecha_nac = @fecha_nac,
            id_estado_civil = @id_estado_civil
        WHERE id_clie = @id_clie;
    END
    ELSE IF @Action = 'D'
    BEGIN
        DELETE FROM SEVECLIE WHERE id_clie = @id_clie;
    END
    ELSE IF @Action = 'S'
    BEGIN
        SELECT c.id_clie, c.cedula, c.nombre, c.genero, c.fecha_nac, c.id_estado_civil, e.descripcion AS estado_civil
        FROM SEVECLIE c
        INNER JOIN EstadoCivil e ON c.id_estado_civil = e.id_estado
        WHERE (@Filtro IS NULL OR @Filtro = '' OR c.nombre LIKE '%' + @Filtro + '%' OR c.cedula LIKE '%' + @Filtro + '%')
        ORDER BY c.nombre;
    END
    ELSE IF @Action = '1'
    BEGIN
        SELECT c.id_clie, c.cedula, c.nombre, c.genero, c.fecha_nac, c.id_estado_civil
        FROM SEVECLIE c
        WHERE id_clie = @id_clie;
    END
END
GO

CREATE PROCEDURE SP_Login
    @usuario VARCHAR(50),
    @password VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id_usuario FROM Usuarios WHERE usuario = @usuario AND password = @password;
END
GO

CREATE PROCEDURE SP_GetEstadoCivil
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id_estado, descripcion FROM EstadoCivil;
END
GO
