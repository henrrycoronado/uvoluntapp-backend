# Evidencia de implementación y pruebas de M1 y M2 · 11/12/2026

Este índice reúne la evidencia verificable que piden las observaciones de los jurados (DQ, RT y tabla DOC) para los criterios *Implementación y desarrollo* y *Pruebas y validación*: enlaces a los repositorios, commits, migraciones y endpoints; resultados ejecutados de las pruebas unitarias, de integración, de contrato, de extremo a extremo y de seguridad; trazabilidad con los criterios de aceptación; y capturas de los módulos funcionando.

La ejecución se hizo en local sobre la rama `feat/PUCB-254-m1-m2-completo` de los tres repositorios, con el entorno levantado por `docker compose` (PostgreSQL 16, Redis, Mailpit, API y web) y la app Android conectada a esa API. Solo se usaron datos de prueba; la migración de datos históricos queda fuera de este incremento.

## 1. Repositorios, ramas y pull requests

| Repositorio | Rama | Pull request a `develop` | Integración continua |
| --- | --- | --- | --- |
| [uvoluntapp-backend](https://github.com/henrrycoronado/uvoluntapp-backend) | [`feat/PUCB-254-m1-m2-completo`](https://github.com/henrrycoronado/uvoluntapp-backend/tree/feat/PUCB-254-m1-m2-completo) | [#11](https://github.com/henrrycoronado/uvoluntapp-backend/pull/11) | [CI en verde](https://github.com/henrrycoronado/uvoluntapp-backend/actions/runs/48730500729) |
| [uvoluntapp-web](https://github.com/henrrycoronado/uvoluntapp-web) | [`feat/PUCB-254-m1-m2-completo`](https://github.com/henrrycoronado/uvoluntapp-web/tree/feat/PUCB-254-m1-m2-completo) | [#11](https://github.com/henrrycoronado/uvoluntapp-web/pull/11) | [CI](https://github.com/henrrycoronado/uvoluntapp-web/actions?query=branch%3Afeat%2FPUCB-254-m1-m2-completo) |
| [uvoluntapp-mobile](https://github.com/henrrycoronado/uvoluntapp-mobile) | [`feat/PUCB-254-m1-m2-completo`](https://github.com/henrrycoronado/uvoluntapp-mobile/tree/feat/PUCB-254-m1-m2-completo) | [#6](https://github.com/henrrycoronado/uvoluntapp-mobile/pull/6) | [CI](https://github.com/henrrycoronado/uvoluntapp-mobile/actions?query=branch%3Afeat%2FPUCB-254-m1-m2-completo) |

En web y móvil el trabajo `contract` compara su copia del contrato con el `openapi.yaml` de `develop` del backend; pasa una vez fusionado el PR #11 del backend, que trae la respuesta 403 `INVALID_PASSWORD`. Los demás trabajos (lint, build, audit y pruebas) ya pasan.

Entrega continua sobre `develop`: la CD del [backend](https://github.com/henrrycoronado/uvoluntapp-backend/actions/runs/48691047382) construye y analiza la imagen con Trivy y la publica en GHCR; la del [móvil](https://github.com/henrrycoronado/uvoluntapp-mobile/actions/runs/48691149304) compila el APK.

## 2. Código, migraciones y endpoints

- Código de la API por capas: [`src/Uvoluntapp.Backend`](https://github.com/henrrycoronado/uvoluntapp-backend/tree/feat/PUCB-254-m1-m2-completo/src/Uvoluntapp.Backend) (Domain, Application, Infrastructure, Presentation).
- Contrato OpenAPI con 61 rutas bajo `/api/v1` (cuentas, roles, perfil, usuarios, auditoría, programas, actividades, periodos, catálogo e imágenes): [`contracts/openapi.yaml`](https://github.com/henrrycoronado/uvoluntapp-backend/blob/feat/PUCB-254-m1-m2-completo/contracts/openapi.yaml). La prueba `OpenApiContractTests` verifica que coincide con los controladores.
- Migraciones de EF Core en [`Infrastructure/Persistence/Migrations`](https://github.com/henrrycoronado/uvoluntapp-backend/tree/feat/PUCB-254-m1-m2-completo/src/Uvoluntapp.Backend/Infrastructure/Persistence/Migrations):
  - `20261119110940_InitialCreate`
  - `20261119172842_AccountVerification`
  - `20261119183952_PlanningConfiguration`
  - `20261123133218_ParticipationAndActivePeriod`
  - `20261123140730_ResourceImages`
  - `20261123141744_RecoveryMailbox`
  - `20261210230849_RecoveryOtpCode`
- Web: [`src/features`](https://github.com/henrrycoronado/uvoluntapp-web/tree/feat/PUCB-254-m1-m2-completo/src/features) (auth, console, planning, profile, landing). Móvil: [`src/features`](https://github.com/henrrycoronado/uvoluntapp-mobile/tree/feat/PUCB-254-m1-m2-completo/src/features).
- Entorno ejecutable: [`compose.yaml`](https://github.com/henrrycoronado/uvoluntapp-backend/blob/feat/PUCB-254-m1-m2-completo/compose.yaml) levanta API (`:5207`) y web (`:8080`) con sus servicios.

## 3. Resultados ejecutados

| Suite | Herramienta | Resultado | Cobertura de líneas | Archivos |
| --- | --- | --- | --- | --- |
| API: unitarias, integración y contrato | xUnit + Testcontainers | 348/348 | 91,5 % (ramas 77,1 %) | [`api-resumen.txt`](api-resumen.txt), [`api-resultados.trx.gz`](api-resultados.trx.gz), [`api-cobertura-resumen.txt`](api-cobertura-resumen.txt), [`api-cobertura.cobertura.xml.gz`](api-cobertura.cobertura.xml.gz) |
| Web | Vitest + Testing Library | 124/124 | 73,9 % | [`web-resumen.txt`](web-resumen.txt), [`web-resultados.junit.xml`](web-resultados.junit.xml) |
| Móvil | Jest + React Native Testing Library | 69/69 | 78,6 % | [`movil-resumen.txt`](movil-resumen.txt), [`movil-resultados.json.gz`](movil-resultados.json.gz) |
| Extremo a extremo contra el compose | Python (`scripts/e2e`, local) | 74/74 | — | [`e2e-e2e.txt`](e2e-e2e.txt) (33), [`e2e-e2e2.txt`](e2e-e2e2.txt) (20), [`e2e-e2e3_leaders.txt`](e2e-e2e3_leaders.txt) (21) |
| Zona horaria | Las tres suites en UTC y en America/La_Paz | Todas pasan en ambas | — | [`zona-horaria.txt`](zona-horaria.txt) |

La prueba que fallaba por zona horaria (observación DQ y RT) ya no falla: las suites pasan con `TZ=UTC` y con la hora de Bolivia.

## 4. Seguridad

- Dependencias: `dotnet list package --vulnerable --include-transitive` sin paquetes vulnerables; `npm audit` sin vulnerabilidades en web y móvil. Salida en [`seguridad-dependencias.txt`](seguridad-dependencias.txt).
- CI: trabajo `audit` en los tres repositorios, análisis de secretos con GitGuardian en cada PR y análisis de la imagen con Trivy en la CD del backend.
- Pruebas de seguridad dentro de la suite de la API: límites de intentos de inicio de sesión por correo e IP, bloqueo por intentos fallidos, OTP de un solo uso con vencimiento, respuestas que no revelan si un correo existe, revocación de sesiones, autorización contextual por recurso y auditoría de operaciones sensibles (ver `api-resumen.txt` y los reportes por historia).

## 5. Trazabilidad con los criterios de aceptación

Cada prueba de la API lleva `Trait("HU", "HU-Mx-yy")`, y en web y móvil la historia figura en el nombre de la prueba. Los reportes por historia listan cada prueba que respalda cada criterio:

- [Reporte de M1 (PUCB-253)](../../reporte-M1.md)
- [Reporte de M2 (PUCB-254)](../../reporte-M2.md)

Para ejecutar solo una historia en la API: `scripts/test-module.sh HU-M2-07`.

## 6. Capturas de los módulos funcionando

Web (compose local, cuenta ADMIN de prueba). El sufijo de cada archivo indica la historia que muestra.

| Captura | Qué muestra |
| --- | --- |
| [`web-01`](capturas/web-01-catalogo-publico-sin-sesion-m2-08.png) | Catálogo público sin sesión, filtrado por estado (HU-M2-08) |
| [`web-02`](capturas/web-02-calendario-publico-m2-08.png) | Calendario público (HU-M2-08) |
| [`web-03`](capturas/web-03-registro-m1-01.png) | Registro de cuenta (HU-M1-01) |
| [`web-04`](capturas/web-04-inicio-de-sesion-m1-02-m1-08.png) | Inicio de sesión con correo o Google (HU-M1-02, HU-M1-08) |
| [`web-05`](capturas/web-05-inicio-voluntario.png) | Inicio del voluntario |
| [`web-06`](capturas/web-06-consola-inicio.png) | Consola: resumen de roles y pendientes |
| [`web-07`](capturas/web-07-usuarios-m1-07-m1-13.png) | Usuarios: suspender, reactivar y cambiar correo (HU-M1-07, HU-M1-13) |
| [`web-08`](capturas/web-08-solicitudes-externas-m1-12.png) | Solicitudes de cuentas externas (HU-M1-12) |
| [`web-09`](capturas/web-09-roles-m1-03-m1-04.png) | Roles contextuales (HU-M1-03, HU-M1-04) |
| [`web-10`](capturas/web-10-promocion-admin-m1-11.png) | Promoción a ADMIN con doble aprobación (HU-M1-11) |
| [`web-11`](capturas/web-11-auditoria-m1-06.png) | Trazabilidad de operaciones sensibles (HU-M1-06) |
| [`web-12`](capturas/web-12-programas-m2-01-m2-11.png) | Programas y su estado (HU-M2-01, HU-M2-11) |
| [`web-13`](capturas/web-13-periodos-m2-14.png) | Periodos académicos (HU-M2-14) |
| [`web-14`](capturas/web-14-actividades-m2-02-m2-03.png) | Actividades del periodo (HU-M2-02, HU-M2-03) |
| [`web-15`](capturas/web-15-detalle-actividad-m2-04-a-m2-07-m2-10.png) | Detalle con edición, transiciones, grupos y reprogramación (HU-M2-04 a M2-07, HU-M2-10) |
| [`web-16`](capturas/web-16-equipo-del-programa-m2-12.png) | Equipo del programa y delegaciones (HU-M2-12) |
| [`web-17`](capturas/web-17-perfil-m1-05-m1-13.png) | Perfil, foto y correos (HU-M1-05, HU-M1-13) |

Móvil (TECNO LI7 conectado al compose por `adb reverse`):

| Captura | Qué muestra |
| --- | --- |
| [`movil-01`](capturas/movil-01-inicio-de-sesion-m1-02.png) | Inicio de sesión de la app (HU-M1-02) |

## 7. Fuera de este incremento

- Migración de datos históricos: no se ejecuta en este incremento; solo se usaron datos de prueba.
- Validación firmada por Pastoral, pruebas con usuarios y medición de la línea base: dependen de actividades con la institución y se documentan en el informe, no en el código.
