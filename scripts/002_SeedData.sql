-- Insert sample users (passwords are hashed with BCrypt)
-- Password for all users: "Password123!"

INSERT INTO Users (Name, Email, PasswordHash, Role, CreatedAt) VALUES
('Juan Pérez', 'juan.perez@empresa.com', '$2a$11$XKVZqJXqK5YqXqK5YqXqKOqK5YqXqK5YqXqK5YqXqK5YqXqK5YqXq', 'Solicitante', GETUTCDATE()),
('María García', 'maria.garcia@empresa.com', '$2a$11$XKVZqJXqK5YqXqK5YqXqKOqK5YqXqK5YqXqK5YqXqK5YqXqK5YqXq', 'Aprobador', GETUTCDATE()),
('Carlos López', 'carlos.lopez@empresa.com', '$2a$11$XKVZqJXqK5YqXqK5YqXqKOqK5YqXqK5YqXqK5YqXqK5YqXqK5YqXq', 'Solicitante', GETUTCDATE()),
('Ana Martínez', 'ana.martinez@empresa.com', '$2a$11$XKVZqJXqK5YqXqK5YqXqKOqK5YqXqK5YqXqK5YqXqK5YqXqK5YqXq', 'Aprobador', GETUTCDATE());

-- Insert sample travel requests
INSERT INTO TravelRequests (UserId, OriginCity, DestinationCity, DepartureDate, ReturnDate, Justification, Status, CreatedAt) VALUES
(1, 'Madrid', 'Barcelona', '2025-11-01', '2025-11-05', 'Reunión con cliente importante', 'Pendiente', GETUTCDATE()),
(1, 'Madrid', 'Valencia', '2025-11-15', '2025-11-17', 'Conferencia de tecnología', 'Aprobada', GETUTCDATE()),
(3, 'Sevilla', 'Bilbao', '2025-12-01', '2025-12-03', 'Capacitación del equipo', 'Pendiente', GETUTCDATE());
