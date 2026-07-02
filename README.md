# API de Marcas de Autos

API REST desarrollada en C# con ASP.NET Core, Entity Framework Core,
PostgreSQL, XUnit, Docker Compose y Clean Architecture.

El endpoint principal devuelve las marcas de autos registradas en PostgreSQL:

```http
GET /api/MarcasAutos
```

## Requisitos

Para ejecutar la solución con Docker solamente se necesita:

- Git.
- Docker Desktop con Docker Compose.
- Puertos `8080` y `5432` disponibles.

El SDK de .NET no es obligatorio para ejecutar la aplicación con Docker. Sí se
necesita .NET SDK 10 para desarrollar, crear migraciones o ejecutar las pruebas
directamente en el equipo.

## Clonar y ejecutar

Clonar el repositorio:

```bash
git clone https://github.com/mgonzasu13/reto-backend-csharp.git
cd reto-backend-csharp
```

Comprobar que Docker Desktop esté abierto:

```bash
docker version
docker compose version
```

Construir las imágenes e iniciar la API y PostgreSQL:

```bash
docker compose up --build
```

La primera ejecución puede tardar algunos minutos mientras Docker descarga las
imágenes y compila la aplicación. El proceso estará listo cuando los logs
muestren:

```text
Application started
Now listening on: http://[::]:8080
```

La terminal debe permanecer abierta mientras se utiliza la aplicación.

## Probar la API

Consultar las marcas:

```text
http://localhost:8080/api/MarcasAutos
```

Respuesta esperada:

```json
[
  { "id": 1, "nombre": "Toyota" },
  { "id": 2, "nombre": "Ford" },
  { "id": 3, "nombre": "Volkswagen" }
]
```

Comprobar el estado de la API y su conexión con PostgreSQL:

```text
http://localhost:8080/health
```

Respuesta esperada:

```json
{
  "status": "healthy"
}
```

También se puede consultar desde una segunda terminal:

```bash
curl http://localhost:8080/api/MarcasAutos
curl http://localhost:8080/health
```

## Base de datos y migraciones

Docker Compose crea la base de datos `marcas_autos` al inicializar PostgreSQL.
Después, cuando arranca la API, `Database.MigrateAsync()` aplica
automáticamente las migraciones pendientes.

La migración `InitialCreate`:

- Crea la tabla `MarcasAutos`.
- Crea un índice único para el nombre.
- Inserta Toyota, Ford y Volkswagen.

Entity Framework registra las migraciones aplicadas en la tabla
`__EFMigrationsHistory`. Reiniciar la aplicación no vuelve a aplicar la misma
migración ni duplica los registros.

Para acceder a PostgreSQL desde otra terminal:

```bash
docker compose exec postgres psql -U postgres -d marcas_autos
```

Comandos útiles dentro de `psql`:

```sql
\dt
SELECT * FROM "MarcasAutos";
SELECT * FROM "__EFMigrationsHistory";
\q
```

Datos de conexión para DBeaver o pgAdmin:

```text
Servidor: localhost
Puerto: 5432
Base de datos: marcas_autos
Usuario: postgres
Contraseña: postgres
```

Estas credenciales son exclusivamente para desarrollo local.

## Detener y volver a iniciar

Para detener la ejecución en primer plano, presionar `Ctrl+C`. Después:

```bash
docker compose down
```

Los datos permanecen guardados en el volumen `postgres_data`. Para iniciar
nuevamente:

```bash
docker compose up
```

Para reconstruir la API después de modificar el código:

```bash
docker compose up --build
```

Para eliminar también la base de datos y comenzar completamente desde cero:

```bash
docker compose down --volumes
docker compose up --build
```

> `docker compose down --volumes` elimina los datos locales de PostgreSQL.

## Pruebas automatizadas

Con .NET SDK 10 instalado:

```bash
dotnet restore
dotnet test
```

El proyecto incluye pruebas XUnit con Entity Framework Core InMemory para la
entidad, el caso de uso, el repositorio y el controlador.

## Cobertura

En PowerShell, desde la raíz del proyecto:

```powershell
docker run --rm `
  --volume "${PWD}:/workspace" `
  --workdir /workspace `
  mcr.microsoft.com/dotnet/sdk:10.0 `
  bash scripts/collect-coverage.sh
```

El reporte se genera en:

```text
coverage/coverage.cobertura.xml
```

La cobertura verificada del código incluido en la medición es de 100 % de
líneas, superior al 70 % solicitado.

## Crear nuevas migraciones

No es necesario crear `InitialCreate` después de clonar: sus archivos ya están
versionados en el repositorio.

Cuando se cambie la estructura del modelo, por ejemplo al agregar una columna,
se debe crear una nueva migración:

```powershell
dotnet ef migrations add NombreDeLaMigracion `
  --project src/MarcasAutos.Infrastructure `
  --startup-project src/MarcasAutos.Api
```

Después se reconstruye e inicia la aplicación:

```bash
docker compose up --build
```

`MigrateAsync()` detectará y aplicará únicamente la migración pendiente.

## Ejecutar sin Docker

Esta alternativa requiere .NET SDK 10 y PostgreSQL local configurado según
`src/MarcasAutos.Api/appsettings.json`.

```powershell
dotnet restore
dotnet ef database update `
  --project src/MarcasAutos.Infrastructure `
  --startup-project src/MarcasAutos.Api
dotnet run --project src/MarcasAutos.Api --urls http://localhost:5080
```

El endpoint quedará disponible en:

```text
http://localhost:5080/api/MarcasAutos
```

## Arquitectura

La solución sigue Clean Architecture:

```text
src/
├── MarcasAutos.Domain/          Entidades y reglas de negocio
├── MarcasAutos.Application/     Casos de uso, contratos y abstracciones
├── MarcasAutos.Infrastructure/  EF Core, PostgreSQL, migraciones y repositorios
└── MarcasAutos.Api/             Controladores y configuración HTTP

tests/
└── MarcasAutos.Api.Tests/       Pruebas automatizadas
```

Dirección de dependencias:

```text
API -> Application
API -> Infrastructure -> Application -> Domain
```

La capa `Application` depende de abstracciones y la capa `Infrastructure`
implementa el acceso a datos.

## Tecnologías

- .NET 10 LTS.
- ASP.NET Core 10.
- Entity Framework Core 10.
- Npgsql.
- PostgreSQL 17.
- XUnit.
- Docker y Docker Compose.

## Solución de problemas

### El puerto 8080 está ocupado

Cambiar en `docker-compose.yml`:

```yaml
ports:
  - "8081:8080"
```

La API quedará en `http://localhost:8081`.

### El puerto 5432 está ocupado

Cambiar solamente el puerto publicado de PostgreSQL:

```yaml
ports:
  - "5433:5432"
```

La API continúa conectándose internamente a `postgres:5432`.

### Revisar el estado y los logs

```bash
docker compose ps
docker compose logs api
docker compose logs postgres
```

### Reconstruir desde cero

```bash
docker compose down --volumes
docker compose up --build
```

Este último procedimiento elimina la base de datos local.
