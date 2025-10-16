USE SistemaViajes;
GO

-- Insertar usuarios de prueba
-- Contraseña para todos: Password123!
-- Hash generado con BCrypt

-- Usuario Solicitante
INSERT INTO Usuario (Id, Nombre, Correo, Contrasena, Rol)
VALUES ('USR001', 'Juan Pérez', 'juan.perez@empresa.com', '$2a$11$XYZ...', 'Solicitante');

-- Usuario Aprobador
INSERT INTO Usuario (Id, Nombre, Correo, Contrasena, Rol)
VALUES ('USR002', 'María García', 'maria.garcia@empresa.com', '$2a$11$ABC...', 'Aprobador');

-- Insertar solicitudes de viaje de prueba
INSERT INTO SolicitudViaje (CiudadOrigen, CiudadDestino, FechaIda, FechaRegreso, Estado, UsuarioId)
VALUES 
('Madrid', 'Barcelona', '2025-02-01', '2025-02-05', 'Pendiente', 'USR001'),
('Sevilla', 'Valencia', '2025-03-10', '2025-03-15', 'Aprobada', 'USR001'),
('Bilbao', 'Málaga', '2025-04-20', '2025-04-25', 'Rechazada', 'USR001');
GO
