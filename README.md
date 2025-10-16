# Sistema de Gestión de Solicitudes de Viajes Corporativos

API RESTful desarrollada con .NET 8 siguiendo Clean Architecture para gestionar solicitudes de viajes corporativos.

## Características

- ✅ Autenticación JWT con roles (Solicitante, Aprobador)
- ✅ Gestión de usuarios con contraseñas encriptadas (BCrypt)
- ✅ Sistema de recuperación de contraseña con códigos de verificación
- ✅ CRUD completo de solicitudes de viajes
- ✅ Validaciones robustas con FluentValidation
- ✅ Manejo de errores con middleware personalizado
- ✅ Logging con Serilog
- ✅ Documentación Swagger/OpenAPI
- ✅ Clean Architecture (Domain, Application, Infrastructure, API)
- ✅ Repository Pattern
- ✅ SQL Server con Entity Framework Core

## Estructura del Proyecto

\`\`\`
/src
  /TravelRequests.Api          # Capa de presentación (Controllers, Middleware)
  /TravelRequests.Application  # Lógica de negocio (Services, DTOs, Validators)
  /TravelRequests.Domain       # Entidades y contratos (Entities, Interfaces)
  /TravelRequests.Infrastructure # Acceso a datos (DbContext, Repositories)
/tests
  /TravelRequests.Tests        # Tests unitarios
/scripts
  001_InitialSchema.sql        # Script de creación de base de datos
  002_SeedData.sql             # Datos de prueba
\`\`\`

## Requisitos Previos

- .NET 8 SDK
- SQL Server 2019 o superior (o SQL Server Express)
- Visual Studio 2022 / VS Code / Rider

## Configuración

### 1. Clonar el repositorio

\`\`\`bash
git clone https://github.com/tu-usuario/travel-requests-api.git
cd travel-requests-api
\`\`\`

### 2. Configurar la base de datos

Edita `src/TravelRequests.Api/appsettings.json` con tu cadena de conexión:

\`\`\`json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=TravelRequestsDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
\`\`\`

### 3. Ejecutar los scripts SQL

Ejecuta los scripts en orden desde SQL Server Management Studio o Azure Data Studio:

1. `scripts/001_InitialSchema.sql` - Crea las tablas
2. `scripts/002_SeedData.sql` - Inserta datos de prueba

**Usuarios de prueba:**
- Email: `juan.perez@empresa.com` | Password: `Password123!` | Rol: Solicitante
- Email: `maria.garcia@empresa.com` | Password: `Password123!` | Rol: Aprobador

### 4. Restaurar paquetes y ejecutar

\`\`\`bash
cd src/TravelRequests.Api
dotnet restore
dotnet run
\`\`\`

La API estará disponible en: `https://localhost:7001` o `http://localhost:5001`

## Documentación API

Accede a Swagger UI en: `https://localhost:7001/swagger`

### Endpoints principales

#### Autenticación

- `POST /api/auth/register` - Registrar nuevo usuario
- `POST /api/auth/login` - Iniciar sesión (retorna JWT)
- `POST /api/auth/request-password-reset` - Solicitar código de recuperación
- `POST /api/auth/reset-password` - Cambiar contraseña con código

#### Usuarios

- `GET /api/users` - Listar usuarios (solo Aprobador)
- `GET /api/users/{id}` - Obtener usuario por ID

#### Solicitudes de Viaje

- `POST /api/travel-requests` - Crear solicitud
- `GET /api/travel-requests` - Listar todas (Aprobador) o propias (Solicitante)
- `GET /api/travel-requests/{id}` - Obtener solicitud por ID
- `PATCH /api/travel-requests/{id}/status` - Cambiar estado (solo Aprobador)

## Ejemplo de uso

### 1. Registrar usuario

\`\`\`bash
curl -X POST https://localhost:7001/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Pedro Sánchez",
    "email": "pedro.sanchez@empresa.com",
    "password": "MiPassword123!",
    "role": "Solicitante"
  }'
\`\`\`

### 2. Iniciar sesión

\`\`\`bash
curl -X POST https://localhost:7001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "pedro.sanchez@empresa.com",
    "password": "MiPassword123!"
  }'
\`\`\`

Respuesta:
\`\`\`json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "email": "pedro.sanchez@empresa.com",
  "name": "Pedro Sánchez",
  "role": "Solicitante"
}
\`\`\`

### 3. Crear solicitud de viaje

\`\`\`bash
curl -X POST https://localhost:7001/api/travel-requests \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer {tu-token-jwt}" \
  -d '{
    "originCity": "Madrid",
    "destinationCity": "Barcelona",
    "departureDate": "2025-11-20",
    "returnDate": "2025-11-22",
    "justification": "Reunión con cliente estratégico"
  }'
\`\`\`

### 4. Recuperar contraseña

**Paso 1: Solicitar código**
\`\`\`bash
curl -X POST https://localhost:7001/api/auth/request-password-reset \
  -H "Content-Type: application/json" \
  -d '{
    "email": "pedro.sanchez@empresa.com"
  }'
\`\`\`

Respuesta:
\`\`\`json
{
  "code": "ABC123",
  "message": "Código de recuperación generado. Expira en 5 minutos.",
  "expiresAt": "2025-10-15T10:35:00Z"
}
\`\`\`

**Paso 2: Cambiar contraseña**
\`\`\`bash
curl -X POST https://localhost:7001/api/auth/reset-password \
  -H "Content-Type: application/json" \
  -d '{
    "email": "pedro.sanchez@empresa.com",
    "code": "ABC123",
    "newPassword": "NuevaPassword456!"
  }'
\`\`\`

## Tests

\`\`\`bash
cd tests/TravelRequests.Tests
dotnet test
\`\`\`

## Docker

\`\`\`bash
docker build -t travel-requests-api .
docker run -p 5001:8080 -e ConnectionStrings__DefaultConnection="tu-connection-string" travel-requests-api
\`\`\`

## Tecnologías utilizadas

- .NET 8
- Entity Framework Core 8
- SQL Server
- JWT Authentication
- BCrypt.Net (encriptación de contraseñas)
- FluentValidation
- Serilog
- Swagger/OpenAPI
- xUnit (tests)

## Validaciones implementadas

### Usuarios
- Email único y formato válido
- Contraseña mínimo 8 caracteres, con mayúsculas, minúsculas y números
- Rol debe ser "Solicitante" o "Aprobador"

### Solicitudes de viaje
- Fecha de regreso debe ser posterior a fecha de ida
- Ciudad origen debe ser diferente a ciudad destino
- Justificación requerida (máximo 500 caracteres)
- Estado solo puede ser: Pendiente, Aprobada, Rechazada

### Recuperación de contraseña
- Código expira en 5 minutos
- Código de un solo uso
- Validación de email y código coincidentes

## Seguridad

- Contraseñas hasheadas con BCrypt (factor 11)
- JWT con expiración de 24 horas
- Protección de endpoints por rol
- Validación de entrada en todos los endpoints
- Manejo seguro de errores (sin exponer información sensible)

## Autor

Desarrollado como prueba técnica para demostrar conocimientos en .NET, Clean Architecture y mejores prácticas de desarrollo.

## Licencia

MIT
