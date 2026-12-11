# Reporte de pruebas del incremento M2 (PUCB-254)

Ejecución del 11/12/2026 sobre la rama `feat/PUCB-254-m1-m2-completo` de los tres repositorios (PR backend #11, web #11 y móvil #6), con las pruebas agrupadas por historia: en la API cada prueba lleva `Trait("HU", ...)` y se corre una historia con `scripts/test-module.sh HU-M1-01`; en web y móvil la historia figura en el nombre de la prueba. Todas las pruebas listadas pasaron; ninguna se omitió.

Herramientas: xUnit con Testcontainers (PostgreSQL efímero) en la API, Vitest y Testing Library en la web, Jest y React Native Testing Library en el móvil. La CI (`ci.yml`) repite estas pruebas en cada pull request y exige `ci-gate`. Además, los recorridos de extremo a extremo locales contra el compose (`scripts/e2e`) pasan 74 de 74.

Totales de la ejecución: API 348 pruebas (cobertura 91,5 % de líneas), web 124 (73,9 %) y móvil 69 (78,6 %).

## Resumen por historia

| Historia | Jira | Descripción | API | Web | Móvil | Resultado |
| --- | --- | --- | ---: | ---: | ---: | --- |
| HU-M2-01 | PUCB-45 | Fichas de programas | 4 | 4 | 0 | Aprobado |
| HU-M2-02 | PUCB-46 | Actividades por periodo | 2 | 2 | 5 | Aprobado |
| HU-M2-03 | PUCB-47 | Crear actividades vinculadas o independientes | 2 | 7 | 0 | Aprobado |
| HU-M2-04 | PUCB-48 | Editar planificación en estado permitido | 3 | 0 | 0 | Aprobado |
| HU-M2-05 | PUCB-49 | Cupo y condiciones informativas | 7 | 10 | 5 | Aprobado |
| HU-M2-06 | PUCB-50 | Transiciones de estado | 8 | 6 | 0 | Aprobado |
| HU-M2-07 | PUCB-51 | Reprogramar con historial | 3 | 3 | 0 | Aprobado |
| HU-M2-08 | PUCB-52 | Catálogo público y calendario | 2 | 7 | 13 | Aprobado |
| HU-M2-10 | PUCB-54 | Advertir solapamientos | 3 | 3 | 0 | Aprobado |
| HU-M2-11 | PUCB-103 | Activar, desactivar y archivar programas | 4 | 1 | 0 | Aprobado |
| HU-M2-12 | PUCB-122 | Equipos y delegaciones | 3 | 5 | 7 | Aprobado |
| HU-M2-14 | PUCB-124 | Cierre y sucesión de periodos | 5 | 4 | 0 | Aprobado |

Una misma prueba puede respaldar más de una historia cuando el criterio es compartido. Las historias sin parte móvil en Jira (administración y consola) no llevan pruebas móviles.

## Detalle por historia

### HU-M2-01 · Fichas de programas (PUCB-45)

- API: `ImageProcessorTests › RegeneratesThumbnailAndValidatesDeclaredType` — aprobada
- API: `ImageProcessorTests › RejectsTextDisguisedAsImage` — aprobada
- API: `PlanningFlowTests › CoverUsesPrivateStorageAndChecksResourceAccess` — aprobada
- API: `PlanningFlowTests › ProgramsFollowTheRoleMatrix` — aprobada
- Web: `features/console/sections/ProgramsSection.test.tsx › ProgramsSection abre la ficha de un programa que gestiona con sus acciones de estado` — aprobada
- Web: `features/console/sections/ProgramsSection.test.tsx › ProgramsSection crea un programa en borrador y sube la portada elegida` — aprobada
- Web: `features/console/sections/ProgramsSection.test.tsx › ProgramsSection filtra por estado y por nombre` — aprobada
- Web: `features/console/sections/ProgramsSection.test.tsx › ProgramsSection muestra las cifras por estado y una tarjeta por programa` — aprobada

### HU-M2-02 · Actividades por periodo (PUCB-46)

- API: `PlanningFlowTests › CatalogFiltersByProgramPeriodStatusAndDateAndNeverShowsDrafts` — aprobada
- API: `PlanningFlowTests › ProgramAndPeriodAreImmutableAndTerminalActivitiesAreNotEdited` — aprobada
- Web: `features/console/sections/ActivitiesSection.test.tsx › ActivitiesSection el líder operativo solo consulta` — aprobada
- Web: `features/console/sections/ActivitiesSection.test.tsx › ActivitiesSection el líder que gestiona ve crear, editar y publicar, pero no mover` — aprobada
- Móvil: `features/activities/__tests__/PlanningScreens.test.tsx › Programas (HU-M2-02, HU-M2-12) el responsable ve las actividades de su programa, más recientes primero, incluido el borrador` — aprobada
- Móvil: `features/activities/__tests__/PlanningScreens.test.tsx › Programas (HU-M2-02, HU-M2-12) la ficha del responsable muestra cancelación e historial de reprogramaciones` — aprobada
- Móvil: `features/activities/__tests__/PlanningScreens.test.tsx › Programas (HU-M2-02, HU-M2-12) lista los programas activos y abre sus actividades` — aprobada
- Móvil: `features/activities/__tests__/PlanningScreens.test.tsx › Programas (HU-M2-02, HU-M2-12) sin programas activos lo dice` — aprobada
- Móvil: `features/activities/__tests__/PlanningScreens.test.tsx › Programas (HU-M2-02, HU-M2-12) una actividad SIMPLE del responsable no muestra cupo` — aprobada

### HU-M2-03 · Crear actividades vinculadas o independientes (PUCB-47)

- API: `CoreEntityTests › DraftAcceptsIncompleteDataButPublishingNeedsLocationOrLinkByModality` — aprobada
- API: `PlanningFlowTests › ActivitiesFollowTheRoleMatrixAndTheCatalogShowsOnlyPublicData` — aprobada
- Web: `features/planning/ActivityForm.test.tsx › ActivityForm al crear acepta una imagen válida y la entrega junto con el borrador` — aprobada
- Web: `features/planning/ActivityForm.test.tsx › ActivityForm muestra lugar o enlace según la modalidad` — aprobada
- Web: `features/planning/ActivityForm.test.tsx › ActivityForm no envía si hay errores y envía la configuración limpia si es válida` — aprobada
- Web: `features/planning/ActivityForm.test.tsx › ActivityForm rechaza una imagen que no es JPG, PNG o WebP` — aprobada
- Web: `features/planning/ActivityForm.test.tsx › ActivityForm repite las reglas del dominio` — aprobada
- Web: `features/planning/ActivityForm.test.tsx › ActivityForm solo el ADMIN ve la opción de actividad libre y su etiqueta de grupo` — aprobada
- Web: `features/planning/ActivityForm.test.tsx › ActivityForm una actividad publicada bloquea título, horario, modalidad y registro` — aprobada

### HU-M2-04 · Editar planificación en estado permitido (PUCB-48)

- API: `CoreEntityTests › PublishedActivityOnlyChangesInformativeFieldsAndCapacityGrows` — aprobada
- API: `PlanningFlowTests › ActivityImageChangesOnlyWhileTheActivityIsEditable` — aprobada
- API: `PlanningFlowTests › ProgramAndPeriodAreImmutableAndTerminalActivitiesAreNotEdited` — aprobada

### HU-M2-05 · Cupo y condiciones informativas (PUCB-49)

- API: `CoreEntityTests › ConfigurationNeverContradictsItself` — aprobada
- API: `CoreEntityTests › SignupWindowEndsAtScheduledStartEvenIfWorkerHasNotRun` — aprobada
- API: `CoreEntityTests › SimpleActivityRejectsSignupConfigurationButAcceptsMapCoordinates` — aprobada
- API: `PlanningFlowTests › GroupEnrollmentChecksEveryActiveIntervalAndAllowsAdjacentSlots` — aprobada
- API: `PlanningFlowTests › LastSeatIsAtomicAndCancellationReleasesOnlyItsOwnSeat` — aprobada
- API: `PlanningFlowTests › ParticipationRulesSeparateSimpleFromSignupActivities` — aprobada
- API: `PlanningFlowTests › ZeroCapacityRejectsWithoutRecordingAnEnrollment` — aprobada
- Web: `features/console/sections/ActivityDetail.test.tsx › ActivityDetail · transiciones (HU-M2-06) con grupos el registro previo indica cupo por grupo (HU-M2-05)` — aprobada
- Web: `features/console/sections/ParticipationForm.test.tsx › ParticipationForm no envía con errores y guarda por PUT cuando es válido` — aprobada
- Web: `features/console/sections/ParticipationForm.test.tsx › validateParticipation acepta una configuración vacía o con turnos válidos` — aprobada
- Web: `features/console/sections/ParticipationForm.test.tsx › validateParticipation convierte el borrador al cuerpo de la API` — aprobada
- Web: `features/console/sections/ParticipationForm.test.tsx › validateParticipation exige coordenadas completas y en rango` — aprobada
- Web: `features/console/sections/ParticipationForm.test.tsx › validateParticipation rechaza turnos sin nombre, repetidos, invertidos o fuera del horario` — aprobada
- Web: `features/planning/ActivityForm.test.tsx › ActivityForm el cupo solo se habilita con registro previo y se borra al desmarcarlo` — aprobada
- Web: `features/planning/PlanningViews.test.tsx › ActivityDetailView (HU-M2-05, HU-M2-08) con grupos muestra disponibilidad por grupo y el multi-registro; sin sesión invita a iniciarla` — aprobada
- Web: `features/planning/PlanningViews.test.tsx › ActivityDetailView (HU-M2-05, HU-M2-08) una actividad SIMPLE no muestra cupos ni inscripción, y los requisitos vacíos dicen "Ninguna"` — aprobada
- Web: `features/planning/PlanningViews.test.tsx › ActivityDetailView (HU-M2-05, HU-M2-08) una actividad cancelada solo se consulta, y la virtual no muestra lugar` — aprobada
- Móvil: `features/activities/__tests__/PlanningScreens.test.tsx › ActivityDetailScreen (HU-M2-05, HU-M2-08) con coordenadas ofrece abrir el mapa` — aprobada
- Móvil: `features/activities/__tests__/PlanningScreens.test.tsx › ActivityDetailScreen (HU-M2-05, HU-M2-08) con inscripción sin grupos muestra el cupo de la actividad` — aprobada
- Móvil: `features/activities/__tests__/PlanningScreens.test.tsx › ActivityDetailScreen (HU-M2-05, HU-M2-08) con inscripción y grupos muestra cada turno con su cupo` — aprobada
- Móvil: `features/activities/__tests__/PlanningScreens.test.tsx › ActivityDetailScreen (HU-M2-05, HU-M2-08) si la actividad no existe lo dice y deja reintentar` — aprobada
- Móvil: `features/activities/__tests__/PlanningScreens.test.tsx › ActivityDetailScreen (HU-M2-05, HU-M2-08) una actividad SIMPLE no muestra cupo ni grupos` — aprobada

### HU-M2-06 · Transiciones de estado (PUCB-50)

- API: `CoreEntityTests › ActivityRejectsInvalidCancellation` — aprobada
- API: `CoreEntityTests › DraftAcceptsIncompleteDataButPublishingNeedsLocationOrLinkByModality` — aprobada
- API: `CoreEntityTests › OnlyDraftsCanBeDiscarded` — aprobada
- API: `CoreEntityTests › PublishedActivityCanBeCancelled` — aprobada
- API: `CoreEntityTests › PublishedActivityStartsAutomaticallyOnceAndFinishesOnlyByHand` — aprobada
- API: `PlanningFlowTests › DiscardIsALogicalDeleteOnlyForDrafts` — aprobada
- API: `PlanningFlowTests › InvalidTransitionsAreRejectedAuditedAndLeaveTheStateUntouched` — aprobada
- API: `PlanningFlowTests › RescheduleWarnsAboutOverlapsAndPublishedActivitiesStartAutomaticallyOnce` — aprobada
- Web: `features/console/sections/ActivityDetail.test.tsx › ActivityDetail · transiciones (HU-M2-06) cancelar exige motivo` — aprobada
- Web: `features/console/sections/ActivityDetail.test.tsx › ActivityDetail · transiciones (HU-M2-06) con grupos el registro previo indica cupo por grupo (HU-M2-05)` — aprobada
- Web: `features/console/sections/ActivityDetail.test.tsx › ActivityDetail · transiciones (HU-M2-06) en ejecución solo se finaliza; finalizada o cancelada no se edita` — aprobada
- Web: `features/console/sections/ActivityDetail.test.tsx › ActivityDetail · transiciones (HU-M2-06) quien no gestiona solo consulta` — aprobada
- Web: `features/console/sections/ActivityDetail.test.tsx › ActivityDetail · transiciones (HU-M2-06) un borrador se publica con doble confirmación y se descarta` — aprobada
- Web: `features/console/sections/ActivityDetail.test.tsx › ActivityDetail · transiciones (HU-M2-06) un rechazo del servidor se explica sin cambiar el estado` — aprobada

### HU-M2-07 · Reprogramar con historial (PUCB-51)

- API: `CoreEntityTests › RescheduleKeepsBeforeAndAfterAndOnlyFromPublished` — aprobada
- API: `PlanningFlowTests › RescheduleOnlyAppliesToOwnPublishedActivitiesAndKeepsTheHistory` — aprobada
- API: `PlanningFlowTests › RescheduleWarnsAboutOverlapsAndPublishedActivitiesStartAutomaticallyOnce` — aprobada
- Web: `features/console/sections/ActivitiesSection.test.tsx › ActivitiesSection el ADMIN puede reprogramar una actividad publicada` — aprobada
- Web: `features/console/sections/ActivityDetail.test.tsx › ActivityDetail · reprogramación (HU-M2-07, HU-M2-10) muestra el historial con horario anterior, nuevo y motivo` — aprobada
- Web: `features/console/sections/ActivityDetail.test.tsx › ActivityDetail · reprogramación (HU-M2-07, HU-M2-10) revisa conflictos, los muestra y reprograma con motivo` — aprobada

### HU-M2-08 · Catálogo público y calendario (PUCB-52)

- API: `PlanningFlowTests › ActivitiesFollowTheRoleMatrixAndTheCatalogShowsOnlyPublicData` — aprobada
- API: `PlanningFlowTests › CatalogFiltersByProgramPeriodStatusAndDateAndNeverShowsDrafts` — aprobada
- Web: `features/planning/CatalogExplorer.test.tsx › catálogo público lista actividades publicadas sin enviar token` — aprobada
- Web: `features/planning/PlanningViews.test.tsx › ActivityCalendar (HU-M2-08) navega entre meses` — aprobada
- Web: `features/planning/PlanningViews.test.tsx › ActivityCalendar (HU-M2-08) ubica cada actividad en su día en hora de Bolivia y abre su detalle` — aprobada
- Web: `features/planning/PlanningViews.test.tsx › ActivityDetailView (HU-M2-05, HU-M2-08) con grupos muestra disponibilidad por grupo y el multi-registro; sin sesión invita a iniciarla` — aprobada
- Web: `features/planning/PlanningViews.test.tsx › ActivityDetailView (HU-M2-05, HU-M2-08) una actividad SIMPLE no muestra cupos ni inscripción, y los requisitos vacíos dicen "Ninguna"` — aprobada
- Web: `features/planning/PlanningViews.test.tsx › ActivityDetailView (HU-M2-05, HU-M2-08) una actividad cancelada solo se consulta, y la virtual no muestra lugar` — aprobada
- Web: `features/planning/PlanningViews.test.tsx › LandingPage · catálogo público sin sesión (HU-M2-08) muestra actividades y programas publicados sin enviar token y lleva al registro` — aprobada
- Móvil: `features/activities/__tests__/CatalogScreen.test.tsx › CatalogScreen (HU-M2-08) filtra por estado público y vuelve a pedir el catálogo` — aprobada
- Móvil: `features/activities/__tests__/CatalogScreen.test.tsx › CatalogScreen (HU-M2-08) lista las actividades publicadas con su fecha en hora de Bolivia` — aprobada
- Móvil: `features/activities/__tests__/CatalogScreen.test.tsx › CatalogScreen (HU-M2-08) muestra el estado sin conexión con opción de reintentar` — aprobada
- Móvil: `features/activities/__tests__/PlanningScreens.test.tsx › ActivityDetailScreen (HU-M2-05, HU-M2-08) con coordenadas ofrece abrir el mapa` — aprobada
- Móvil: `features/activities/__tests__/PlanningScreens.test.tsx › ActivityDetailScreen (HU-M2-05, HU-M2-08) con inscripción sin grupos muestra el cupo de la actividad` — aprobada
- Móvil: `features/activities/__tests__/PlanningScreens.test.tsx › ActivityDetailScreen (HU-M2-05, HU-M2-08) con inscripción y grupos muestra cada turno con su cupo` — aprobada
- Móvil: `features/activities/__tests__/PlanningScreens.test.tsx › ActivityDetailScreen (HU-M2-05, HU-M2-08) si la actividad no existe lo dice y deja reintentar` — aprobada
- Móvil: `features/activities/__tests__/PlanningScreens.test.tsx › ActivityDetailScreen (HU-M2-05, HU-M2-08) una actividad SIMPLE no muestra cupo ni grupos` — aprobada
- Móvil: `features/activities/__tests__/PlanningScreens.test.tsx › CalendarScreen y PeriodFilter (HU-M2-08) agrupa por día en orden, marca las canceladas y filtra por periodo y programa` — aprobada
- Móvil: `features/activities/__tests__/PlanningScreens.test.tsx › CalendarScreen y PeriodFilter (HU-M2-08) cambia de mes y pide el nuevo rango` — aprobada
- Móvil: `shared/format/__tests__/boliviaTime.test.ts › hora de Bolivia (UTC-4) agrupa el calendario por día en orden cronológico` — aprobada
- Móvil: `shared/format/__tests__/boliviaTime.test.ts › hora de Bolivia (UTC-4) calcula los límites del mes en UTC` — aprobada
- Móvil: `shared/format/__tests__/boliviaTime.test.ts › hora de Bolivia (UTC-4) muestra la hora local y cambia de día según Bolivia` — aprobada

### HU-M2-10 · Advertir solapamientos (PUCB-54)

- API: `PlanningFlowTests › EndBeforeStartIsRejectedWithoutAPartialRecord` — aprobada
- API: `PlanningFlowTests › OverlapWarningsUseBoliviaTimeDoNotBlockAndDoNotTouchOtherActivities` — aprobada
- API: `PlanningFlowTests › RescheduleWarnsAboutOverlapsAndPublishedActivitiesStartAutomaticallyOnce` — aprobada
- Web: `features/console/sections/ActivityDetail.test.tsx › ActivityDetail · reprogramación (HU-M2-07, HU-M2-10) muestra el historial con horario anterior, nuevo y motivo` — aprobada
- Web: `features/console/sections/ActivityDetail.test.tsx › ActivityDetail · reprogramación (HU-M2-07, HU-M2-10) revisa conflictos, los muestra y reprograma con motivo` — aprobada
- Web: `features/planning/ActivityForm.test.tsx › ActivityForm advierte solapamientos y guarda solo al confirmar` — aprobada

### HU-M2-11 · Activar, desactivar y archivar programas (PUCB-103)

- API: `CoreEntityTests › ArchivedProgramIsReadOnly` — aprobada
- API: `CoreEntityTests › ProgramCanActivateAndDeactivate` — aprobada
- API: `PlanningFlowTests › InactiveProgramsLeaveTheCatalogAndLiveActivitiesBlockArchiving` — aprobada
- API: `PlanningFlowTests › ProgramsFollowTheRoleMatrix` — aprobada
- Web: `features/console/sections/ProgramsSection.test.tsx › ProgramsSection solo el ADMIN ve "Crear programa"; el líder solo gestiona los suyos` — aprobada

### HU-M2-12 · Equipos y delegaciones (PUCB-122)

- API: `PlanningFlowTests › IndependentActivitiesNeedAnExplicitActivityAssignment` — aprobada
- API: `PlanningFlowTests › OperativesAreDelegatedOnlyWithinTheirLeadersProgram` — aprobada
- API: `PlanningFlowTests › RevokingTheProgramAssignmentRemovesManagementImmediately` — aprobada
- Web: `features/console/sections/ActivityDetail.test.tsx › Equipo y delegaciones (HU-M2-12) el ADMIN suma un líder de programa` — aprobada
- Web: `features/console/sections/ActivityDetail.test.tsx › Equipo y delegaciones (HU-M2-12) el líder ve líderes de programa y delegaciones; solo revoca delegaciones y no suma líderes` — aprobada
- Web: `features/console/sections/ActivityDetail.test.tsx › Equipo y delegaciones (HU-M2-12) en un programa ajeno solo consulta` — aprobada
- Web: `features/console/sections/ActivityDetail.test.tsx › Equipo y delegaciones (HU-M2-12) en una actividad del programa se delega como líder operativo a una cuenta activa` — aprobada
- Web: `features/console/sections/ActivityDetail.test.tsx › Equipo y delegaciones (HU-M2-12) en una actividad libre el ADMIN asigna un líder responsable` — aprobada
- Móvil: `features/activities/__tests__/PlanningScreens.test.tsx › Programas (HU-M2-02, HU-M2-12) el responsable ve las actividades de su programa, más recientes primero, incluido el borrador` — aprobada
- Móvil: `features/activities/__tests__/PlanningScreens.test.tsx › Programas (HU-M2-02, HU-M2-12) la ficha del responsable muestra cancelación e historial de reprogramaciones` — aprobada
- Móvil: `features/activities/__tests__/PlanningScreens.test.tsx › Programas (HU-M2-02, HU-M2-12) lista los programas activos y abre sus actividades` — aprobada
- Móvil: `features/activities/__tests__/PlanningScreens.test.tsx › Programas (HU-M2-02, HU-M2-12) sin programas activos lo dice` — aprobada
- Móvil: `features/activities/__tests__/PlanningScreens.test.tsx › Programas (HU-M2-02, HU-M2-12) una actividad SIMPLE del responsable no muestra cupo` — aprobada
- Móvil: `features/programs/__tests__/MyProgramsScreen.test.ts › A mi cargo (HU-M2-12) solo muestra los programas que la API marca como gestionables y el rol en cada uno` — aprobada
- Móvil: `features/programs/__tests__/MyProgramsScreen.test.ts › A mi cargo (HU-M2-12) usa el rol global cuando no hay uno del programa` — aprobada

### HU-M2-14 · Cierre y sucesión de periodos (PUCB-124)

- API: `AcademicPeriodApiTests › AdminClosesThePeriodOnceEverythingIsTerminalAndTheClosedPeriodIsFrozen` — aprobada
- API: `AcademicPeriodClosureTests › ClosingAndRetryingReturnsTheSameActiveSuccessor` — aprobada
- API: `CoreEntityTests › PeriodClosesOnlyAfterItsConfiguredEndAndCreatesAnOpenSuccessor` — aprobada
- API: `PlanningFlowTests › OnlyAdminsChangeOrCloseThePeriod` — aprobada
- API: `PlanningFlowTests › OpenDraftBlocksManualPeriodClosure` — aprobada
- Web: `features/console/sections/PeriodsSection.test.tsx › PeriodsSection cierra el periodo activo con el nombre del sucesor tras confirmar` — aprobada
- Web: `features/console/sections/PeriodsSection.test.tsx › PeriodsSection muestra el motivo cuando el servidor bloquea el cierre` — aprobada
- Web: `features/console/sections/PeriodsSection.test.tsx › PeriodsSection no permite un sucesor con el mismo nombre` — aprobada
- Web: `features/console/sections/PeriodsSection.test.tsx › PeriodsSection sugiere el nombre del sucesor` — aprobada
