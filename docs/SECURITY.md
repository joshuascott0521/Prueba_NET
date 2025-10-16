# Guía de Seguridad

## Autenticación y Autorización

### JWT (JSON Web Tokens)

La API utiliza JWT para autenticación. Cada token contiene:
- ID del usuario
- Email
- Rol (Solicitante o Aprobador)
- Fecha de expiración (24 horas)

**Configuración:**
\`\`\`json
{
  "Jwt": {
    "Secret": "clave-secreta-de-al-menos-32-caracteres",
    "Issuer": "TravelRequestsApi",
    "Audience": "TravelRequestsClient"
  }
}
\`\`\`

**IMPORTANTE:** En producción, la clave secreta debe:
- Tener al menos 32 caracteres
- Ser aleatoria y única
- Almacenarse en variables de entorno o Azure Key Vault
- Nunca incluirse en el código fuente

### Roles y Permisos

#### Solicitante
- Crear solicitudes de viaje
- Ver sus propias solicitudes
- Ver su perfil de usuario

#### Aprobador
- Todas las funciones de Solicitante
- Ver todas las solicitudes de todos los usuarios
- Cambiar el estado de las solicitudes (Aprobar/Rechazar)
- Ver lista completa de usuarios

## Encriptación de Contraseñas

### BCrypt

Las contraseñas se hashean usando BCrypt con factor de trabajo 11:

```csharp
var passwordHash = BCrypt.Net.BCrypt.HashPassword(password, workFactor: 11);
