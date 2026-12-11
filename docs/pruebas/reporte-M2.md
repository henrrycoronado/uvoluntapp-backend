# Reporte de pruebas del incremento M2 (PUCB-254)

Ejecución del 11/12/2026 sobre `develop` de los tres repositorios, con las pruebas agrupadas por módulo (`scripts/test-module.sh M2` en la API, `npm run test:module -- M2` en web y móvil). Todas las pruebas listadas pasaron; ninguna se omitió.

Herramientas: xUnit con Testcontainers (PostgreSQL efímero) en la API, Vitest y Testing Library en la web, Jest y React Native Testing Library en el móvil. La CI (`ci.yml`) repite estas pruebas en cada pull request y exige `ci-gate`.

## Resumen por historia

| Historia | Jira | Descripción | API | Web | Móvil | Resultado |
| --- | --- | --- | ---: | ---: | ---: | --- |
| HU-M2-01 | PUCB-45 | Fichas de programas | 2 | 4 | 0 | Aprobado |
| HU-M2-02 | PUCB-46 | Actividades por periodo | 1 | 2 | 0 | Aprobado |
| HU-M2-03 | PUCB-47 | Crear actividades vinculadas o independientes | 3 | 7 | 0 | Aprobado |
| HU-M2-04 | PUCB-48 | Editar planificación en estado permitido | 1 | 0 | 0 | Aprobado |
| HU-M2-05 | PUCB-49 | Cupo y condiciones informativas | 3 | 1 | 0 | Aprobado |
| HU-M2-06 | PUCB-50 | Transiciones de estado | 4 | 0 | 0 | Aprobado |
| HU-M2-07 | PUCB-51 | Reprogramar con historial | 3 | 1 | 0 | Aprobado |
| HU-M2-08 | PUCB-52 | Catálogo público y calendario | 1 | 1 | 5 | Aprobado |
| HU-M2-10 | PUCB-54 | Advertir solapamientos | 1 | 1 | 0 | Aprobado |
| HU-M2-11 | PUCB-103 | Activar, desactivar y archivar programas | 2 | 1 | 0 | Aprobado |
| HU-M2-12 | PUCB-122 | Equipos y delegaciones | 2 | 0 | 2 | Aprobado |
| HU-M2-14 | PUCB-124 | Cierre y sucesión de periodos | 3 | 4 | 0 | Aprobado |

Una misma prueba puede respaldar más de una historia cuando el criterio es compartido.

## Detalle por historia

### HU-M2-01 · Fichas de programas (PUCB-45)

- API: `PlanningFlowTests › CoverUsesPrivateStorageAndChecksResourceAccess` — aprobada
- API: `PlanningFlowTests › ProgramsFollowTheRoleMatrix` — aprobada
- Web: `features/console/sections/ProgramsSection.test.tsx › ProgramsSection abre la ficha de un programa que gestiona con sus acciones de estado` — aprobada
- Web: `features/console/sections/ProgramsSection.test.tsx › ProgramsSection crea un programa en borrador y sube la portada elegida` — aprobada
- Web: `features/console/sections/ProgramsSection.test.tsx › ProgramsSection filtra por estado y por nombre` — aprobada
- Web: `features/console/sections/ProgramsSection.test.tsx › ProgramsSection muestra las cifras por estado y una tarjeta por programa` — aprobada

### HU-M2-02 · Actividades por periodo (PUCB-46)

- API: `PlanningFlowTests › ActivitiesFollowTheRoleMatrixAndTheCatalogShowsOnlyPublicData` — aprobada
- Web: `features/console/sections/ActivitiesSection.test.tsx › ActivitiesSection el líder operativo solo consulta` — aprobada
- Web: `features/console/sections/ActivitiesSection.test.tsx › ActivitiesSection el líder que gestiona ve crear, editar y publicar, pero no mover` — aprobada

### HU-M2-03 · Crear actividades vinculadas o independientes (PUCB-47)

- API: `CoreEntityTests › DraftAcceptsIncompleteDataButPublishingNeedsLocationOrLinkByModality` — aprobada
- API: `SchemaConstraintTests › ActivityRejectsInvalidScheduleOrCapacity` — aprobada
- API: `SchemaConstraintTests › IndependentActivityRejectsOrphanPeriod` — aprobada
- Web: `features/planning/ActivityForm.test.tsx › ActivityForm al crear acepta una imagen válida y la entrega junto con el borrador` — aprobada
- Web: `features/planning/ActivityForm.test.tsx › ActivityForm muestra lugar o enlace según la modalidad` — aprobada
- Web: `features/planning/ActivityForm.test.tsx › ActivityForm no envía si hay errores y envía la configuración limpia si es válida` — aprobada
- Web: `features/planning/ActivityForm.test.tsx › ActivityForm rechaza una imagen que no es JPG, PNG o WebP` — aprobada
- Web: `features/planning/ActivityForm.test.tsx › ActivityForm repite las reglas del dominio` — aprobada
- Web: `features/planning/ActivityForm.test.tsx › ActivityForm solo el ADMIN ve la opción de actividad libre y su etiqueta de grupo` — aprobada
- Web: `features/planning/ActivityForm.test.tsx › ActivityForm una actividad publicada bloquea título, horario, modalidad y registro` — aprobada

### HU-M2-04 · Editar planificación en estado permitido (PUCB-48)

- API: `CoreEntityTests › PublishedActivityOnlyChangesInformativeFieldsAndCapacityGrows` — aprobada

### HU-M2-05 · Cupo y condiciones informativas (PUCB-49)

- API: `CoreEntityTests › ConfigurationNeverContradictsItself` — aprobada
- API: `CoreEntityTests › SignupWindowEndsAtScheduledStartEvenIfWorkerHasNotRun` — aprobada
- API: `CoreEntityTests › SimpleActivityRejectsSignupConfigurationButAcceptsMapCoordinates` — aprobada
- Web: `features/planning/ActivityForm.test.tsx › ActivityForm el cupo solo se habilita con registro previo y se borra al desmarcarlo` — aprobada

### HU-M2-06 · Transiciones de estado (PUCB-50)

- API: `CoreEntityTests › ActivityRejectsInvalidCancellation` — aprobada
- API: `CoreEntityTests › OnlyDraftsCanBeDiscarded` — aprobada
- API: `CoreEntityTests › PublishedActivityCanBeCancelled` — aprobada
- API: `CoreEntityTests › PublishedActivityStartsAutomaticallyOnceAndFinishesOnlyByHand` — aprobada

### HU-M2-07 · Reprogramar con historial (PUCB-51)

- API: `CoreEntityTests › RescheduleKeepsBeforeAndAfterAndOnlyFromPublished` — aprobada
- API: `PlanningFlowTests › RescheduleWarnsAboutOverlapsAndPublishedActivitiesStartAutomaticallyOnce` — aprobada
- API: `SchemaConstraintTests › RescheduleRequiresTwoValidIntervals` — aprobada
- Web: `features/console/sections/ActivitiesSection.test.tsx › ActivitiesSection el ADMIN puede reprogramar una actividad publicada` — aprobada

### HU-M2-08 · Catálogo público y calendario (PUCB-52)

- API: `PlanningFlowTests › ActivitiesFollowTheRoleMatrixAndTheCatalogShowsOnlyPublicData` — aprobada
- Web: `features/planning/CatalogExplorer.test.tsx › catálogo público lista actividades publicadas sin enviar token` — aprobada
- Móvil: `features/activities/__tests__/CatalogScreen.test.tsx › CatalogScreen (HU-M2-08) lista las actividades publicadas con su fecha en hora de Bolivia` — aprobada
- Móvil: `features/activities/__tests__/CatalogScreen.test.tsx › CatalogScreen (HU-M2-08) muestra el estado sin conexión con opción de reintentar` — aprobada
- Móvil: `shared/format/__tests__/boliviaTime.test.ts › hora de Bolivia (UTC-4) agrupa el calendario por día en orden cronológico` — aprobada
- Móvil: `shared/format/__tests__/boliviaTime.test.ts › hora de Bolivia (UTC-4) calcula los límites del mes en UTC` — aprobada
- Móvil: `shared/format/__tests__/boliviaTime.test.ts › hora de Bolivia (UTC-4) muestra la hora local y cambia de día según Bolivia` — aprobada

### HU-M2-10 · Advertir solapamientos (PUCB-54)

- API: `PlanningFlowTests › RescheduleWarnsAboutOverlapsAndPublishedActivitiesStartAutomaticallyOnce` — aprobada
- Web: `features/planning/ActivityForm.test.tsx › ActivityForm advierte solapamientos y guarda solo al confirmar` — aprobada

### HU-M2-11 · Activar, desactivar y archivar programas (PUCB-103)

- API: `CoreEntityTests › ArchivedProgramIsReadOnly` — aprobada
- API: `CoreEntityTests › ProgramCanActivateAndDeactivate` — aprobada
- Web: `features/console/sections/ProgramsSection.test.tsx › ProgramsSection solo el ADMIN ve "Crear programa"; el líder solo gestiona los suyos` — aprobada

### HU-M2-12 · Equipos y delegaciones (PUCB-122)

- API: `PlanningFlowTests › OperativesAreDelegatedOnlyWithinTheirLeadersProgram` — aprobada
- API: `PlanningFlowTests › RevokingTheProgramAssignmentRemovesManagementImmediately` — aprobada
- Móvil: `features/programs/__tests__/MyProgramsScreen.test.ts › A mi cargo (HU-M2-12) solo muestra los programas que la API marca como gestionables y el rol en cada uno` — aprobada
- Móvil: `features/programs/__tests__/MyProgramsScreen.test.ts › A mi cargo (HU-M2-12) usa el rol global cuando no hay uno del programa` — aprobada

### HU-M2-14 · Cierre y sucesión de periodos (PUCB-124)

- API: `AcademicPeriodClosureTests › ClosingAndRetryingReturnsTheSameActiveSuccessor` — aprobada
- API: `CoreEntityTests › PeriodClosesOnlyAfterItsConfiguredEndAndCreatesAnOpenSuccessor` — aprobada
- API: `PlanningFlowTests › OpenDraftBlocksManualPeriodClosure` — aprobada
- Web: `features/console/sections/PeriodsSection.test.tsx › PeriodsSection cierra el periodo activo con el nombre del sucesor tras confirmar` — aprobada
- Web: `features/console/sections/PeriodsSection.test.tsx › PeriodsSection muestra el motivo cuando el servidor bloquea el cierre` — aprobada
- Web: `features/console/sections/PeriodsSection.test.tsx › PeriodsSection no permite un sucesor con el mismo nombre` — aprobada
- Web: `features/console/sections/PeriodsSection.test.tsx › PeriodsSection sugiere el nombre del sucesor` — aprobada

## Totales del módulo

- API: 24 pruebas · Web: 22 · Móvil: 7.
- Pruebas transversales (módulo Core: contrato OpenAPI, esquema, migraciones, cliente HTTP y sesión) se reportan aparte y también pasan.

## Alcance por plataforma y brechas

- **Móvil:** cubre la consulta del voluntario (HU-M2-08) y la vista de lo que el responsable tiene a cargo (HU-M2-12). La planificación y la gestión quedan en la consola web por diseño.
- **Web:** HU-M2-04 (edición en estado permitido), HU-M2-06 (transiciones) y HU-M2-12 (equipo del programa) se respaldan con pruebas de la API; sus pantallas de consola no tienen pruebas de componentes propias todavía.
- Las pruebas de inscripción con cupo y turnos que aparecen en el flujo de planificación pertenecen a M4 (HU-M4-01 a 03) y se reportan en ese incremento.
