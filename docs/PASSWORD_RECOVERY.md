# Sistema de Recuperación de Contraseña

## Descripción

El sistema de recuperación de contraseña permite a los usuarios restablecer su contraseña de forma segura mediante un código de verificación temporal.

## Flujo de Recuperación

### 1. Solicitar Código de Recuperación

**Endpoint:** `POST /api/auth/request-password-reset`

**Request:**
\`\`\`json
{
  "email": "usuario@empresa.com"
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

**Características:**
- Genera un código alfanumérico de 6 caracteres
- El código expira en 5 minutos
- Solo puede usarse una vez
- Se retorna en la respuesta (simula envío por email)

### 2. Restablecer Contraseña

**Endpoint:** `POST /api/auth/reset-password`

**Request:**
\`\`\`json
{
  "email": "usuario@empresa.com",
  "code": "ABC123",
  "newPassword": "NuevaPassword123!"
}
\`\`\`

**Response (200 OK):**
\`\`\`json
{
  "message": "Contraseña actualizada exitosamente"
}
\`\`\`

**Validaciones:**
- El código debe ser válido y no estar expirado
- El email debe coincidir con el código generado
- La nueva contraseña debe cumplir los requisitos de seguridad:
  - Mínimo 8 caracteres
  - Al menos una letra mayúscula
  - Al menos una letra minúscula
  - Al menos un número

## Seguridad

### Encriptación
- Las contraseñas se hashean con BCrypt (factor 11)
- Nunca se almacenan contraseñas en texto plano

### Expiración de Códigos
- Los códigos expiran automáticamente después de 5 minutos
- Un servicio en segundo plano limpia códigos expirados cada 10 minutos

### Uso Único
- Cada código solo puede usarse una vez
- Después de usarse, se marca como utilizado y no puede reutilizarse

### Validaciones
- Se valida que el email exista en el sistema
- Se verifica que el código corresponda al email proporcionado
- Se comprueba que el código no haya expirado
- Se valida que el código no haya sido usado previamente

## Errores Comunes

### Código Inválido o Expirado
\`\`\`json
{
  "message": "Código inválido o expirado"
}
\`\`\`

**Causas:**
- El código ha expirado (más de 5 minutos)
- El código ya fue utilizado
- El código no existe
- El email no coincide con el código

### Usuario No Encontrado
\`\`\`json
{
  "message": "Usuario no encontrado"
}
\`\`\`

**Causa:** El email proporcionado no está registrado en el sistema

### Contraseña Inválida
\`\`\`json
{
  "message": "La contraseña debe tener al menos 8 caracteres",
  "errors": [
    "La contraseña debe contener al menos una letra mayúscula",
    "La contraseña debe contener al menos un número"
  ]
}
\`\`\`

**Causa:** La nueva contraseña no cumple con los requisitos de seguridad

## Ejemplo de Uso con cURL

### Paso 1: Solicitar código
\`\`\`bash
curl -X POST https://localhost:7001/api/auth/request-password-reset \\
  -H "Content-Type: application/json" \\
  -d '{
    "email": "usuario@empresa.com"
  }'
\`\`\`

### Paso 2: Restablecer contraseña
\`\`\`bash
curl -X POST https://localhost:7001/api/auth/reset-password \\
  -H "Content-Type: application/json" \\
  -d '{
    "email": "usuario@empresa.com",
    "code": "ABC123",
    "newPassword": "NuevaPassword123!"
  }'
\`\`\`

## Limpieza Automática

El sistema incluye un servicio en segundo plano (`PasswordResetCleanupHostedService`) que:
- Se ejecuta cada 10 minutos
- Elimina códigos expirados de la base de datos
- Elimina códigos ya utilizados
- Mantiene la base de datos limpia y optimizada

## Consideraciones de Producción

En un entorno de producción, se recomienda:

1. **Envío de Email Real:** Integrar un servicio de email (SendGrid, AWS SES, etc.) para enviar el código por correo electrónico en lugar de retornarlo en la respuesta

2. **Rate Limiting:** Implementar límites de solicitudes para prevenir abuso:
   - Máximo 3 intentos por email cada 15 minutos
   - Bloqueo temporal después de múltiples intentos fallidos

3. **Logging Adicional:** Registrar todos los intentos de recuperación para auditoría

4. **Notificaciones:** Enviar notificación al usuario cuando su contraseña sea cambiada exitosamente

5. **Códigos Más Seguros:** Considerar códigos más largos o tokens criptográficos para mayor seguridad
