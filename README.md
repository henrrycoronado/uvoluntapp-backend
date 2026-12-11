# Uvoluntapp Backend

API de voluntariado de la Pastoral Universitaria de la UCB Santa Cruz. El contrato de `/api/v1` cubre cuentas y roles contextuales (M1), así como periodos académicos, programas y actividades (M2). [Contrato OpenAPI](contracts/openapi.yaml)

## Arranque local

Necesitas el SDK de .NET 10 y Docker con Compose. Ejecuta los comandos desde la raíz del repositorio. En un checkout nuevo, prepara la configuración y las herramientas locales.

```bash
cp .env.example .env
dotnet tool restore
dotnet husky install
dotnet restore
```

En `.env`, elige una contraseña local para `POSTGRES_PASSWORD` y usa el mismo valor en `DB_CONNECTION_STRING`. La API se ejecuta en tu máquina, así que la cadena debe usar `Host=localhost` y el puerto publicado en `POSTGRES_PORT`. Si ya utilizas alguno de los puertos predeterminados, cámbialo en `.env`.

```bash
docker compose up -d --wait postgres redis mailpit
```

| Servicio | Acceso local predeterminado |
| --- | --- |
| PostgreSQL 16 | `localhost:5432` |
| Redis | `localhost:6379` |
| Mailpit | SMTP en `localhost:1025` y bandeja de entrada en `http://localhost:8025` |

Compose lee `.env`. Para que EF Core y la API usen la misma base de datos, exporta la cadena en la terminal donde ejecutarás ambos comandos. Si ya tienes definida `ConnectionStrings__DefaultConnection`, el host da prioridad a su valor.

```bash
export DB_CONNECTION_STRING="$(docker compose config --environment | sed -n 's/^DB_CONNECTION_STRING=//p')"
dotnet ef database update --project src/Uvoluntapp.Backend
dotnet run --project src/Uvoluntapp.Backend --launch-profile http
```

Desde otra terminal, comprueba que el host responde. El perfil `http` escucha en el puerto 5207 y `GET /health` devuelve `{"status":"ok"}`.

```bash
curl -fsS http://localhost:5207/health
```

Para terminar, detén la API con Ctrl+C y ejecuta `docker compose down`. Los datos se conservan en los volúmenes de Compose.

## Desarrollo y verificación

La solución está en `Uvoluntapp.Backend.slnx`. El proyecto en `src/Uvoluntapp.Backend/` contiene las entidades de dominio, la persistencia con EF Core 9 y Npgsql, y el host ASP.NET Core. Para las operaciones protegidas, usa el servicio de autorización por contexto. El permiso depende de la cuenta activa, la operación y el recurso, y se determina por titularidad o por una asignación vigente en el ámbito correspondiente. [Reglas del repositorio](AGENTS.md)

Las pruebas de integración de `tests/Uvoluntapp.Backend.Tests/` crean su propia base PostgreSQL 16 con Testcontainers y necesitan Docker en ejecución.

```bash
dotnet build Uvoluntapp.Backend.slnx
dotnet test
dotnet format --verify-no-changes
```

Las pruebas están etiquetadas por módulo (`M1`, `M2`, `M4`, `Core`) y por capa (`Unit`, `Integration`, `Contract`), para ejecutar solo una parte:

```bash
scripts/test-module.sh M1               # todo M1
scripts/test-module.sh M2 unit          # unitarias de M2
scripts/test-module.sh all contract     # contrato OpenAPI frente a los controladores
```

## Entorno local con Docker

Los tres repositorios se clonan uno al lado del otro. Desde este, `docker compose up -d --build` levanta PostgreSQL, Redis, Mailpit, la API (http://localhost:5207) y la web (http://localhost:8080). Para bajarlo al terminar: `docker compose down` (los datos se conservan en los volúmenes). La cabecera de `compose.yaml` resume puertos y comandos.

La app móvil usa esa misma API: con el teléfono por USB, `adb reverse tcp:5207 tcp:5207`; por wifi, la IP del equipo en `API_BASE_URL` del `.env` del móvil.

Las migraciones se aplican con `dotnet ef database update` (sección anterior) antes de levantar una versión nueva de la API.

## Despliegue

`compose.deploy.yaml` usa las imágenes que publica la CD en GHCR (`uvoluntapp-backend` y `uvoluntapp-web`) con la etiqueta de versión o de commit, y un `.env.deploy` fuera del repositorio. El despliegue es manual y autorizado; la terminación TLS la hace el proxy inverso del servidor.

## Integración y entrega continuas

`.github/workflows/ci.yml` corre en cada pull request hacia `develop` y `main`: setup, luego lint, build y audit, luego test-unit, test-integration y contract, y al final ci-gate, que es el único control requerido para fusionar. `.github/workflows/cd.yml` corre al fusionar en `develop` o con una etiqueta `v*`: vuelve a pasar la CI sobre ese commit, construye la imagen, la analiza con Trivy y la publica en `ghcr.io/henrrycoronado/uvoluntapp-backend`.

Los hooks de Git aplican lo mismo en local: pre-commit revisa el formato, commit-msg exige `tipo(PUCB-n): descripción` y pre-push compila y corre las pruebas unitarias y de contrato.

El hook de pre-commit comprueba el formato. Si señala cambios, ejecuta `dotnet format`, revisa el diff y añade los archivos corregidos al commit.
