# Documentación de la API

## Información General

**Base URL:** `https://localhost:7001/api`

**Formato de respuesta:** JSON

**Autenticación:** JWT Bearer Token

## Endpoints

### Autenticación

#### POST /auth/register
Registrar un nuevo usuario en el sistema.

**Request Body:**
\`\`\`json
{
  "name": "Juan Pérez",
  "email": "juan.perez@empresa.com",
  "password": "Password123!",
  "role": "Solicitante"
}
\`\`\`

**Response (201 Created):**
\`\`\`json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "email": "juan.perez@empresa.com",
  "name": "Juan Pérez",
  "role": "Solicitante"
}
\`\`\`

**Validaciones:**
- Nombre: requerido, máximo 100 caracteres
- Email: requerido, formato válido, único
- Contraseña: mínimo 8 caracteres, mayúsculas, minúsculas, números
- Rol: "Solicitante" o "Aprobador"

---

#### POST /auth/login
Iniciar sesión en el sistema.

**Request Body:**
\`\`\`json
{
  "email": "juan.perez@empresa.com",
  "password": "Password123!"
}
\`\`\`

**Response (200 OK):**
\`\`\`json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "email": "juan.perez@empresa.com",
  "name": "Juan Pérez",
  "role": "Solicitante"
}
\`\`\`

**Errores:**
- 401 Unauthorized: Credenciales inválidas

---

#### POST /auth/request-password-reset
Solicitar código de recuperación de contraseña.

**Request Body:**
\`\`\`json
{
  "email": "juan.perez@empresa.com"
}
\`\`\`

**Response (200 OK):**
\`\`\`json
{
  "code": "ABC123",
  "message": "Código de recuperación generado. Expira en 5 minutos.",
  "expiresAt": "2025-10-15T10:35:00Z"
}
\`\`\`

---

#### POST /auth/reset-password
Cambiar contraseña con código de verificación.

**Request Body:**
\`\`\`json
{
  "email": "juan.perez@empresa.com",
  "code": "ABC123",
  "newPassword": "NewPassword123!"
}
\`\`\`

**Response (200 OK):**
\`\`\`json
{
  "message": "Contraseña actualizada exitosamente"
}
\`\`\`

---

### Usuarios

#### GET /users
Obtener lista de todos los usuarios (solo Aprobadores).

**Headers:**
\`\`\`
Authorization: Bearer {token}
\`\`\`

**Response (200 OK):**
\`\`\`json
[
  {
    "id": 1,
    "name": "Juan Pérez",
    "email": "juan.perez@empresa.com",
    "role": "Solicitante",
    "createdAt": "2025-10-15T10:00:00Z"
  },
  {
    "id": 2,
    "name": "María García",
    "email": "maria.garcia@empresa.com",
    "role": "Aprobador",
    "createdAt": "2025-10-15T10:05:00Z"
  }
]
\`\`\`

**Permisos:** Solo usuarios con rol "Aprobador"

---

#### GET /users/{id}
Obtener usuario por ID.

**Headers:**
\`\`\`
Authorization: Bearer {token}
\`\`\`

**Response (200 OK):**
\`\`\`json
{
  "id": 1,
  "name": "Juan Pérez",
  "email": "juan.perez@empresa.com",
  "role": "Solicitante",
  "createdAt": "2025-10-15T10:00:00Z"
}
\`\`\`

---

### Solicitudes de Viaje

#### POST /travel-requests
Crear una nueva solicitud de viaje.

**Headers:**
\`\`\`
Authorization: Bearer {token}
\`\`\`

**Request Body:**
\`\`\`json
{
  "originCity": "Madrid",
  "destinationCity": "Barcelona",
  "departureDate": "2025-11-20T00:00:00Z",
  "returnDate": "2025-11-22T00:00:00Z",
  "justification": "Reunión con cliente estratégico"
}
\`\`\`

**Response (201 Created):**
\`\`\`json
{
  "id": 1,
  "userId": 1,
  "userName": "Juan Pérez",
  "originCity": "Madrid",
  "destinationCity": "Barcelona",
  "departureDate": "2025-11-20T00:00:00Z",
  "returnDate": "2025-11-22T00:00:00Z",
  "justification": "Reunión con cliente estratégico",
  "status": "Pendiente",
  "createdAt": "2025-10-15T10:00:00Z"
}
\`\`\`

**Validaciones:**
- Ciudades: requeridas, diferentes entre sí
- Fecha de regreso > Fecha de ida
- Justificación: requerida, máximo 500 caracteres

---

#### GET /travel-requests
Obtener solicitudes de viaje.

**Headers:**
\`\`\`
Authorization: Bearer {token}
\`\`\`

**Comportamiento:**
- **Solicitante:** Ve solo sus propias solicitudes
- **Aprobador:** Ve todas las solicitudes

**Response (200 OK):**
\`\`\`json
[
  {
    "id": 1,
    "userId": 1,
    "userName": "Juan Pérez",
    "originCity": "Madrid",
    "destinationCity": "Barcelona",
    "departureDate": "2025-11-20T00:00:00Z",
    "returnDate": "2025-11-22T00:00:00Z",
    "justification": "Reunión con cliente estratégico",
    "status": "Pendiente",
    "createdAt": "2025-10-15T10:00:00Z"
  }
]
\`\`\`

---

#### GET /travel-requests/{id}
Obtener solicitud de viaje por ID.

**Headers:**
\`\`\`
Authorization: Bearer {token}
\`\`\`

**Response (200 OK):**
\`\`\`json
{
  "id": 1,
  "userId": 1,
  "userName": "Juan Pérez",
  "originCity": "Madrid",
  "destinationCity": "Barcelona",
  "departureDate": "2025-11-20T00:00:00Z",
  "returnDate": "2025-11-22T00:00:00Z",
  "justification": "Reunión con cliente estratégico",
  "status": "Pendiente",
  "createdAt": "2025-10-15T10:00:00Z"
}
\`\`\`

**Permisos:**
- Solicitantes solo pueden ver sus propias solicitudes
- Aprobadores pueden ver cualquier solicitud

---

#### PATCH /travel-requests/{id}/status
Actualizar el estado de una solicitud (solo Aprobadores).

**Headers:**
\`\`\`
Authorization: Bearer {token}
\`\`\`

**Request Body:**
\`\`\`json
{
  "status": "Aprobada"
}
\`\`\`

**Estados válidos:**
- Pendiente
- Aprobada
- Rechazada

**Response (200 OK):**
\`\`\`json
{
  "id": 1,
  "userId": 1,
  "userName": "Juan Pérez",
  "originCity": "Madrid",
  "destinationCity": "Barcelona",
  "departureDate": "2025-11-20T00:00:00Z",
  "returnDate": "2025-11-22T00:00:00Z",
  "justification": "Reunión con cliente estratégico",
  "status": "Aprobada",
  "createdAt": "2025-10-15T10:00:00Z"
}
\`\`\`

**Permisos:** Solo usuarios con rol "Aprobador"

---

## Códigos de Estado HTTP

- **200 OK:** Solicitud exitosa
- **201 Created:** Recurso creado exitosamente
- **400 Bad Request:** Error de validación o datos inválidos
- **401 Unauthorized:** No autenticado o token inválido
- **403 Forbidden:** No tiene permisos para esta acción
- **404 Not Found:** Recurso no encontrado
- **500 Internal Server Error:** Error interno del servidor

## Formato de Errores

\`\`\`json
{
  "message": "Descripción del error",
  "errors": [
    {
      "field": "email",
      "message": "El correo electrónico no es válido"
    }
  ],
  "timestamp": "2025-10-15T10:00:00Z"
}
\`\`\`

## Autenticación

Todos los endpoints (excepto `/auth/register` y `/auth/login`) requieren autenticación JWT.

**Header requerido:**
\`\`\`
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
\`\`\`

**Expiración del token:** 24 horas

## Rate Limiting

En producción, se recomienda implementar rate limiting:
- 100 peticiones por minuto por IP
- 1000 peticiones por hora por usuario autenticado

## Versionado

La API actualmente está en la versión 1 (v1). Futuras versiones se indicarán en la URL:
- v1: `/api/...`
- v2: `/api/v2/...`
