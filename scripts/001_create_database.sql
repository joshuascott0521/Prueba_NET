-- Crear la base de datos
CREATE DATABASE SistemaViajes;
GO

USE SistemaViajes;
GO

-- Tabla Usuario
CREATE TABLE Usuario (
    Id VARCHAR(50) NOT NULL,
    Nombre VARCHAR(50) NOT NULL,
    Rol VARCHAR(50) NOT NULL,
    Correo VARCHAR(255) NOT NULL,
    Contrasena VARCHAR(255) NOT NULL
);

-- Constraint de PK Usuario
ALTER TABLE Usuario
ADD CONSTRAINT PK_Usuario PRIMARY KEY (Id);

-- Constraint de correo único
ALTER TABLE Usuario
ADD CONSTRAINT UQ_Usuario_Correo UNIQUE (Correo);

-- Check del Rol
ALTER TABLE Usuario
ADD CONSTRAINT CK_Usuario_Rol CHECK (Rol IN ('Solicitante', 'Aprobador'));
GO

-- Tabla SolicitudViaje
CREATE TABLE SolicitudViaje (
    Id INT IDENTITY(1,1) NOT NULL,
    CiudadOrigen VARCHAR(100) NOT NULL,
    CiudadDestino VARCHAR(100) NOT NULL,
    FechaIda DATE NOT NULL,
    FechaRegreso DATE NOT NULL,
    Estado VARCHAR(9) NOT NULL,
    UsuarioId VARCHAR(50) NOT NULL
);

-- Constraint de PK SolicitudViaje
ALTER TABLE SolicitudViaje
ADD CONSTRAINT PK_SolicitudViaje PRIMARY KEY (Id);

-- Check del Estado
ALTER TABLE SolicitudViaje
ADD CONSTRAINT CK_SolicitudViaje_Estado CHECK (Estado IN ('Pendiente', 'Aprobada', 'Rechazada'));

-- Relación 1-M con Usuario
ALTER TABLE SolicitudViaje
ADD CONSTRAINT FK_SolicitudViaje_Usuario FOREIGN KEY (UsuarioId)
REFERENCES Usuario(Id);
GO

-- Tabla para códigos de recuperación de contraseña
CREATE TABLE PasswordResetCodes (
    Id INT IDENTITY(1,1) NOT NULL,
    UsuarioId VARCHAR(50) NOT NULL,
    Code VARCHAR(10) NOT NULL,
    ExpiresAt DATETIME NOT NULL,
    IsUsed BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME NOT NULL DEFAULT GETUTCDATE()
);

ALTER TABLE PasswordResetCodes
ADD CONSTRAINT PK_PasswordResetCodes PRIMARY KEY (Id);

ALTER TABLE PasswordResetCodes
ADD CONSTRAINT FK_PasswordResetCodes_Usuario FOREIGN KEY (UsuarioId)
REFERENCES Usuario(Id);
GO
