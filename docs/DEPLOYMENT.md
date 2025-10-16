# Guía de Despliegue

## Requisitos Previos

- .NET 8 SDK
- SQL Server 2019 o superior
- Servidor Windows o Linux
- HTTPS configurado

## Configuración de Base de Datos

### 1. Crear Base de Datos

Ejecutar los scripts SQL en orden:

\`\`\`bash
sqlcmd -S localhost -d master -i scripts/001_InitialSchema.sql
sqlcmd -S localhost -d TravelRequestsDb -i scripts/002_SeedData.sql
\`\`\`

### 2. Configurar Connection String

Crear archivo `appsettings.Production.json`:

\`\`\`json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=your-server;Database=TravelRequestsDb;User Id=your-user;Password=your-password;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Secret": "your-very-secure-secret-key-at-least-32-characters-long",
    "Issuer": "TravelRequestsApi",
    "Audience": "TravelRequestsClient"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
\`\`\`

## Publicación

### Opción 1: Publicación Manual

\`\`\`bash
cd src/TravelRequests.Api
dotnet publish -c Release -o ./publish
\`\`\`

Copiar archivos de `./publish` al servidor.

### Opción 2: Docker

\`\`\`bash
docker build -t travel-requests-api .
docker run -d -p 8080:8080 \\
  -e ConnectionStrings__DefaultConnection="Server=..." \\
  -e Jwt__Secret="..." \\
  travel-requests-api
\`\`\`

### Opción 3: Azure App Service

\`\`\`bash
az webapp up --name travel-requests-api \\
  --resource-group myResourceGroup \\
  --runtime "DOTNET|8.0"
\`\`\`

## Variables de Entorno

Configurar las siguientes variables:

\`\`\`bash
ConnectionStrings__DefaultConnection="Server=...;Database=...;User Id=...;Password=..."
Jwt__Secret="your-secret-key-at-least-32-characters"
Jwt__Issuer="TravelRequestsApi"
Jwt__Audience="TravelRequestsClient"
ASPNETCORE_ENVIRONMENT="Production"
\`\`\`

## Configuración de IIS (Windows)

### 1. Instalar .NET Hosting Bundle

Descargar e instalar desde: https://dotnet.microsoft.com/download/dotnet/8.0

### 2. Crear Application Pool

\`\`\`powershell
New-WebAppPool -Name "TravelRequestsApi"
Set-ItemProperty IIS:\\AppPools\\TravelRequestsApi -Name managedRuntimeVersion -Value ""
\`\`\`

### 3. Crear Sitio Web

\`\`\`powershell
New-Website -Name "TravelRequestsApi" \\
  -PhysicalPath "C:\\inetpub\\TravelRequestsApi" \\
  -ApplicationPool "TravelRequestsApi" \\
  -Port 443 \\
  -Ssl
\`\`\`

## Configuración de Nginx (Linux)

\`\`\`nginx
server {
    listen 443 ssl;
    server_name api.empresa.com;

    ssl_certificate /etc/ssl/certs/api.empresa.com.crt;
    ssl_certificate_key /etc/ssl/private/api.empresa.com.key;

    location / {
        proxy_pass http://localhost:5000;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host $host;
        proxy_cache_bypass $http_upgrade;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
}
\`\`\`

## Servicio Systemd (Linux)

Crear `/etc/systemd/system/travel-requests-api.service`:

\`\`\`ini
[Unit]
Description=Travel Requests API
After=network.target

[Service]
Type=notify
WorkingDirectory=/var/www/travel-requests-api
ExecStart=/usr/bin/dotnet /var/www/travel-requests-api/TravelRequests.Api.dll
Restart=always
RestartSec=10
KillSignal=SIGINT
SyslogIdentifier=travel-requests-api
User=www-data
Environment=ASPNETCORE_ENVIRONMENT=Production
Environment=DOTNET_PRINT_TELEMETRY_MESSAGE=false

[Install]
WantedBy=multi-user.target
\`\`\`

Habilitar y iniciar:

\`\`\`bash
sudo systemctl enable travel-requests-api
sudo systemctl start travel-requests-api
sudo systemctl status travel-requests-api
\`\`\`

## Monitoreo

### Health Check

Agregar endpoint de health check:

\`\`\`csharp
app.MapHealthChecks("/health");
\`\`\`

### Logs

Los logs se guardan en:
- Consola (stdout)
- Archivos: `logs/travel-requests-YYYYMMDD.txt`

Configurar rotación de logs en producción.

### Application Insights (Azure)

\`\`\`bash
dotnet add package Microsoft.ApplicationInsights.AspNetCore
\`\`\`

\`\`\`csharp
builder.Services.AddApplicationInsightsTelemetry();
\`\`\`

## Backup

### Base de Datos

Configurar backup automático diario:

\`\`\`sql
BACKUP DATABASE TravelRequestsDb
TO DISK = 'C:\\Backups\\TravelRequestsDb.bak'
WITH FORMAT, COMPRESSION;
\`\`\`

### Archivos

Backup de:
- Archivos de configuración
- Logs
- Certificados SSL

## Checklist de Despliegue

- [ ] Base de datos creada y migrada
- [ ] Connection string configurado
- [ ] JWT Secret configurado (seguro)
- [ ] HTTPS habilitado
- [ ] Variables de entorno configuradas
- [ ] Logs configurados
- [ ] Backup automático configurado
- [ ] Monitoreo configurado
- [ ] Health checks funcionando
- [ ] Documentación actualizada
- [ ] Tests pasando
- [ ] CORS configurado correctamente
- [ ] Rate limiting implementado

## Troubleshooting

### Error de conexión a base de datos

Verificar:
- Connection string correcto
- SQL Server accesible
- Usuario tiene permisos
- Firewall permite conexión

### Error 500 al iniciar

Verificar:
- Logs en `logs/` directory
- Variables de entorno configuradas
- .NET Runtime instalado
- Permisos de archivos correctos

### JWT no funciona

Verificar:
- Secret configurado correctamente
- Issuer y Audience coinciden
- Token no expirado
- Header Authorization correcto
