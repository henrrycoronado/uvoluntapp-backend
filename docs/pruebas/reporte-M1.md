# Reporte de pruebas del incremento M1 (PUCB-253)

Ejecución del 11/12/2026 sobre la rama `feat/PUCB-254-m1-m2-completo` de los tres repositorios (PR backend #11, web #11 y móvil #6), con las pruebas agrupadas por historia: en la API cada prueba lleva `Trait("HU", ...)` y se corre una historia con `scripts/test-module.sh HU-M1-01`; en web y móvil la historia figura en el nombre de la prueba. Todas las pruebas listadas pasaron; ninguna se omitió.

Herramientas: xUnit con Testcontainers (PostgreSQL efímero) en la API, Vitest y Testing Library en la web, Jest y React Native Testing Library en el móvil. La CI (`ci.yml`) repite estas pruebas en cada pull request y exige `ci-gate`. Además, los recorridos de extremo a extremo locales contra el compose (`scripts/e2e`) pasan 74 de 74.

Totales de la ejecución: API 348 pruebas (cobertura 91,5 % de líneas), web 124 (73,9 %) y móvil 69 (78,6 %).

## Resumen por historia

| Historia | Jira | Descripción | API | Web | Móvil | Resultado |
| --- | --- | --- | ---: | ---: | ---: | --- |
| HU-M1-01 | PUCB-55 | Registrar cuenta y confirmar correo con OTP | 39 | 9 | 6 | Aprobado |
| HU-M1-02 | PUCB-56 | Iniciar y cerrar sesión | 23 | 6 | 18 | Aprobado |
| HU-M1-03 | PUCB-57 | Asignar y revocar responsabilidades contextuales | 22 | 1 | 0 | Aprobado |
| HU-M1-04 | PUCB-58 | Múltiples roles sin extender permisos | 13 | 10 | 0 | Aprobado |
| HU-M1-05 | PUCB-59 | Perfil propio y foto | 10 | 10 | 7 | Aprobado |
| HU-M1-06 | PUCB-60 | Auditoría de cambios administrativos | 30 | 3 | 0 | Aprobado |
| HU-M1-07 | PUCB-61 | Suspender y reactivar cuentas | 18 | 1 | 0 | Aprobado |
| HU-M1-08 | PUCB-104 | Acceso con Google | 13 | 6 | 6 | Aprobado |
| HU-M1-09 | PUCB-105 | Recuperar contraseña con OTP | 13 | 8 | 6 | Aprobado |
| HU-M1-10 | PUCB-106 | Dos administradores fundadores | 1 | 0 | 0 | Aprobado |
| HU-M1-11 | PUCB-107 | Doble aprobación de ADMIN | 7 | 3 | 0 | Aprobado |
| HU-M1-12 | PUCB-108 | Solicitudes de cuentas externas | 11 | 13 | 2 | Aprobado |
| HU-M1-13 | PUCB-109 | Correo institucional y cambio de correo | 43 | 5 | 5 | Aprobado |

Una misma prueba puede respaldar más de una historia cuando el criterio es compartido. Las historias sin parte móvil en Jira (administración y consola) no llevan pruebas móviles.

## Detalle por historia

### HU-M1-01 · Registrar cuenta y confirmar correo con OTP (PUCB-55)

- API: `AccountFieldLimitsTests › ReapplyAndCompleteRegistrationRejectOversizedRelationship` — aprobada
- API: `AccountFieldLimitsTests › RegisterAcceptsValuesAtTheLimit` — aprobada
- API: `AccountFieldLimitsTests › RegisterRejectsValuesOverTheLimit` — aprobada
- API: `AuthContractSerializationTests › RegisterRequestUsesContractPropertyNames` — aprobada
- API: `AuthContractSerializationTests › RegisterResponseDeserializesFromContract` — aprobada
- API: `AuthContractSerializationTests › RequestsDeserializeFromCamelCase` — aprobada
- API: `AuthContractSerializationTests › TokenResponseDeserializesFromContract` — aprobada
- API: `AuthContractSerializationTests › VerifyOtpResponseDeserializesTokens` — aprobada
- API: `AuthFlowTests › ExternalRegistrationRequiresMailboxProofAndCreatesOneApprovalWithAllFields` — aprobada
- API: `AuthFlowTests › FiveWrongOtpsExhaustTheCodeAndResendStartsANewChallenge` — aprobada
- API: `AuthFlowTests › InstitutionalRegistrationCreatesOneSessionAndAUsedCodeCannotBeReplayed` — aprobada
- API: `AuthFlowTests › InvalidBodyReturnsValidationProblemDetails` — aprobada
- API: `AuthFlowTests › OtpExpiresInTenMinutesAndUnknownAddressesHaveTheSameFailureBudget` — aprobada
- API: `AuthFlowTests › PreRegisteredInstitutionalAccountIsClaimedKeepingItsProfile` — aprobada
- API: `AuthFlowTests › RegisteringTheEmailOfAGoogleAccountSendsTheCodeToCreateItsPassword` — aprobada
- API: `AuthFlowTests › RegistrationStoresThePhoneInTheProfile` — aprobada
- API: `CompleteRegistrationRequestValidatorTests › AcceptsCompleteExternalRequest` — aprobada
- API: `CompleteRegistrationRequestValidatorTests › RejectsInvalidEmail` — aprobada
- API: `CompleteRegistrationRequestValidatorTests › RejectsMissingNames` — aprobada
- API: `CompleteRegistrationRequestValidatorTests › RejectsMissingPastoralRelation` — aprobada
- API: `CompleteRegistrationRequestValidatorTests › RejectsMissingPhone` — aprobada
- API: `InstitutionalEmailPolicyTests › InstitutionalDomainIsRecognized` — aprobada
- API: `InstitutionalEmailPolicyTests › OtherDomainsAreExternal` — aprobada
- API: `OneTimeCodeTests › AcceptsTheCorrectCodeAndStoresOnlyItsHash` — aprobada
- API: `OneTimeCodeTests › RejectsAnExpiredCode` — aprobada
- API: `OneTimeCodeTests › RejectsAnIncorrectCodeAndCountsTheAttempt` — aprobada
- API: `OneTimeCodeTests › RejectsReuseAfterSuccessfulVerification` — aprobada
- API: `OneTimeCodeTests › RejectsTheSixthAttempt` — aprobada
- API: `RegisterRequestValidatorTests › AcceptsExternalEmail` — aprobada
- API: `RegisterRequestValidatorTests › AcceptsInstitutionalEmail` — aprobada
- API: `RegisterRequestValidatorTests › RejectsInvalidEmail` — aprobada
- API: `RegisterRequestValidatorTests › RejectsMissingName` — aprobada
- API: `RegisterRequestValidatorTests › RejectsNullRequest` — aprobada
- API: `RegisterRequestValidatorTests › RejectsPasswordShorterThanEightCharacters` — aprobada
- API: `RegisterRequestValidatorTests › RequiresPhone` — aprobada
- API: `RegistrationProofTests › ProofIsBoundToTheVerifiedAddress` — aprobada
- API: `VerifyOtpRequestValidatorTests › AcceptsSixDigitCode` — aprobada
- API: `VerifyOtpRequestValidatorTests › RejectsInvalidCode` — aprobada
- API: `VerifyOtpRequestValidatorTests › RejectsInvalidEmail` — aprobada
- Web: `features/auth/screens/AuthFlows.test.tsx › CompleteRegistrationPage (HU-M1-01, HU-M1-12) exige los datos de la solicitud y los envía limpios` — aprobada
- Web: `features/auth/screens/AuthFlows.test.tsx › CompleteRegistrationPage (HU-M1-01, HU-M1-12) si la verificación venció pide iniciar sesión de nuevo` — aprobada
- Web: `features/auth/screens/AuthFlows.test.tsx › CompleteRegistrationPage (HU-M1-01, HU-M1-12) sin correo verificado manda a iniciar sesión` — aprobada
- Web: `features/auth/screens/AuthFlows.test.tsx › OtpPage (HU-M1-01) sin registro en curso pide crear la cuenta primero` — aprobada
- Web: `features/auth/screens/AuthFlows.test.tsx › OtpPage (HU-M1-01) un código incorrecto o vencido lo explica` — aprobada
- Web: `features/auth/screens/AuthFlows.test.tsx › OtpPage (HU-M1-01) una cuenta externa pasa a completar sus datos sin sesión` — aprobada
- Web: `features/auth/screens/AuthFlows.test.tsx › OtpPage (HU-M1-01) una cuenta institucional verificada entra con sesión` — aprobada
- Web: `features/auth/screens/RegisterPage.test.tsx › RegisterPage envía el teléfono y pasa a verificar el correo` — aprobada
- Web: `features/auth/screens/RegisterPage.test.tsx › RegisterPage valida en el cliente y enfoca el primer campo con error` — aprobada
- Móvil: `features/auth/__tests__/AuthFlows.test.tsx › CompleteRegistrationScreen (HU-M1-01, HU-M1-12) exige teléfono y relación, y envía la solicitud` — aprobada
- Móvil: `features/auth/__tests__/AuthFlows.test.tsx › VerifyOtpScreen (HU-M1-01) sin datos pendientes queda en revisión, y un código vencido lo explica` — aprobada
- Móvil: `features/auth/__tests__/AuthFlows.test.tsx › VerifyOtpScreen (HU-M1-01) solo admite seis dígitos y con una cuenta institucional abre la sesión` — aprobada
- Móvil: `features/auth/__tests__/AuthFlows.test.tsx › VerifyOtpScreen (HU-M1-01) una cuenta externa pasa a completar la solicitud con sus datos del registro` — aprobada
- Móvil: `features/auth/__tests__/RegisterScreen.test.tsx › RegisterScreen (HU-M1-01) avisa cuando las contraseñas no coinciden` — aprobada
- Móvil: `features/auth/__tests__/RegisterScreen.test.tsx › RegisterScreen (HU-M1-01) registra con los datos limpios y pide el código OTP` — aprobada

### HU-M1-02 · Iniciar y cerrar sesión (PUCB-56)

- API: `AccountFieldLimitsTests › LoginRejectsOversizedPassword` — aprobada
- API: `AuthContractSerializationTests › RegisterRequestUsesContractPropertyNames` — aprobada
- API: `AuthContractSerializationTests › RegisterResponseDeserializesFromContract` — aprobada
- API: `AuthContractSerializationTests › RequestsDeserializeFromCamelCase` — aprobada
- API: `AuthContractSerializationTests › TokenResponseDeserializesFromContract` — aprobada
- API: `AuthContractSerializationTests › VerifyOtpResponseDeserializesTokens` — aprobada
- API: `AuthFlowTests › ConcurrentRefreshHasOneWinnerAndLogoutRevokesOnlyItsSession` — aprobada
- API: `AuthFlowTests › ExpiredOrSuspendedSessionsCannotBeRenewed` — aprobada
- API: `AuthFlowTests › FailedLoginsAccumulateInIdentityAndLockOutTheAccount` — aprobada
- API: `AuthFlowTests › RateWindowAdmitsAttemptsAgainAfterExpiry` — aprobada
- API: `AuthFlowTests › SixthLoginIsLimitedIndependentlyByEmailAndIp` — aprobada
- API: `SessionRequestValidatorTests › AcceptsLogoutToken` — aprobada
- API: `SessionRequestValidatorTests › AcceptsRefreshToken` — aprobada
- API: `SessionRequestValidatorTests › AcceptsResendOtpEmail` — aprobada
- API: `SessionRequestValidatorTests › AcceptsValidLogin` — aprobada
- API: `SessionRequestValidatorTests › RejectsEmptyLogoutToken` — aprobada
- API: `SessionRequestValidatorTests › RejectsEmptyRefreshToken` — aprobada
- API: `SessionRequestValidatorTests › RejectsInvalidResendOtpEmail` — aprobada
- API: `SessionRequestValidatorTests › RejectsLoginWithInvalidEmail` — aprobada
- API: `SessionRequestValidatorTests › RejectsLoginWithoutPassword` — aprobada
- API: `SessionTokenTests › AccessTokenRejectsAnotherAudienceAndAnExpiredLifetime` — aprobada
- API: `SessionTokenTests › IssuanceBindsTheSignedTokenToTheAccountAndSessionAndStoresOnlyTheRefreshHash` — aprobada
- API: `SessionTokenTests › SigningRequiresAConfiguredKeyOfAtLeast256Bits` — aprobada
- Web: `features/auth/screens/LoginPage.test.tsx › LoginPage guarda la sesión cuando el inicio de sesión es correcto` — aprobada
- Web: `features/auth/screens/LoginPage.test.tsx › LoginPage muestra un mensaje claro cuando las credenciales no son válidas` — aprobada
- Web: `shared/api/http.test.ts › fetchImage descarga sin cookies y con la sesión en Authorization, para que R2 no exija Allow-Credentials` — aprobada
- Web: `shared/api/http.test.ts › fetchImage devuelve null si la imagen no existe` — aprobada
- Web: `shared/api/http.test.ts › request no rompe con respuestas que no son JSON` — aprobada
- Web: `shared/api/http.test.ts › request renueva la sesión una vez ante un 401 y reintenta con el token nuevo` — aprobada
- Móvil: `app/__tests__/App.test.tsx › navegación según sesión con sesión guardada muestra Home` — aprobada
- Móvil: `app/__tests__/App.test.tsx › navegación según sesión sin sesión muestra inicio de sesión` — aprobada
- Móvil: `features/auth/__tests__/SignInScreen.test.tsx › SignInScreen inicia la sesión segura con los tokens recibidos` — aprobada
- Móvil: `features/auth/__tests__/SignInScreen.test.tsx › SignInScreen muestra un mensaje claro con credenciales incorrectas` — aprobada
- Móvil: `features/auth/__tests__/SignInScreen.test.tsx › SignInScreen valida el formulario antes de llamar a la API` — aprobada
- Móvil: `shared/api/__tests__/transport.test.ts › transport 426 se informa como versión incompatible` — aprobada
- Móvil: `shared/api/__tests__/transport.test.ts › transport ante 401 renueva y reintenta una vez` — aprobada
- Móvil: `shared/api/__tests__/transport.test.ts › transport envía el Bearer en operaciones autenticadas` — aprobada
- Móvil: `shared/api/__tests__/transport.test.ts › transport error 500 muestra mensaje comprensible sin detalles técnicos` — aprobada
- Móvil: `shared/api/__tests__/transport.test.ts › transport respuesta 200 que no es JSON se trata como API incompatible` — aprobada
- Móvil: `shared/api/__tests__/transport.test.ts › transport si el refresh falla, lanza SessionExpiredError y cierra la sesión` — aprobada
- Móvil: `shared/api/__tests__/transport.test.ts › transport sin conexión lanza OfflineError y no reintenta ni encola` — aprobada
- Móvil: `shared/session/__tests__/sessionManager.test.ts › SessionManager renueva el token vencido, guarda el par rotado y devuelve el nuevo` — aprobada
- Móvil: `shared/session/__tests__/sessionManager.test.ts › SessionManager restaura la sesión guardada` — aprobada
- Móvil: `shared/session/__tests__/sessionManager.test.ts › SessionManager si el refresh es rechazado borra la sesión y vuelve a unauthenticated` — aprobada
- Móvil: `shared/session/__tests__/sessionManager.test.ts › SessionManager si el refresh falla por falta de red conserva la sesión` — aprobada
- Móvil: `shared/session/__tests__/sessionManager.test.ts › SessionManager sin sesión guardada queda unauthenticated` — aprobada
- Móvil: `shared/session/__tests__/sessionManager.test.ts › SessionManager una sola renovación en vuelo ante llamadas concurrentes` — aprobada

### HU-M1-03 · Asignar y revocar responsabilidades contextuales (PUCB-57)

- API: `LeaderAssignmentPolicyTests › ProgramLeaderCanAssignOperationalLeaderInProgramItLeads` — aprobada
- API: `LeaderAssignmentPolicyTests › ProgramLeaderCanRevokeOperationalLeaderOfItsProgram` — aprobada
- API: `LeaderAssignmentPolicyTests › ProgramLeaderCannotAssignActivityScopedRoles` — aprobada
- API: `LeaderAssignmentPolicyTests › ProgramLeaderCannotAssignAnotherProgramLeader` — aprobada
- API: `LeaderAssignmentPolicyTests › ProgramLeaderCannotAssignInAnotherProgram` — aprobada
- API: `LeaderAssignmentPolicyTests › ProgramLeaderCannotRevokeAnotherProgramLeader` — aprobada
- API: `LeaderAssignmentPolicyTests › ProgramLeaderCannotRevokeOperationalLeaderOfAnotherProgram` — aprobada
- API: `LeaderAssignmentPolicyTests › ProgramLeaderWithoutProgramCannotAssignAnything` — aprobada
- API: `LeaderAssignmentPolicyTests › RevokedLeadershipNoLongerGrantsRights` — aprobada
- API: `PlanningFlowTests › RevokingTheProgramAssignmentRemovesManagementImmediately` — aprobada
- API: `RoleAssignmentAuthorizationTests › ActivityAssignmentDoesNotCoverAnotherActivity` — aprobada
- API: `RoleAssignmentAuthorizationTests › AdminAssignmentCanBeGlobal` — aprobada
- API: `RoleAssignmentAuthorizationTests › ExpiredAssignmentDoesNotAuthorize` — aprobada
- API: `RoleAssignmentAuthorizationTests › GlobalAssignmentRejectsScopeId` — aprobada
- API: `RoleAssignmentAuthorizationTests › MultipleRolesCanBeHeldWithoutCrossResourcePermissions` — aprobada
- API: `RoleAssignmentAuthorizationTests › NonActiveAccountDoesNotAuthorize` — aprobada
- API: `RoleAssignmentAuthorizationTests › ProgramAndActivityAssignmentsRequireScopeId` — aprobada
- API: `RoleAssignmentAuthorizationTests › ProgramLeaderCoversActivityBelongingToAssignedProgram` — aprobada
- API: `RoleAssignmentAuthorizationTests › ProgramLeaderInProgramADoesNotAccessProgramB` — aprobada
- API: `RoleAssignmentAuthorizationTests › ResourceStateMustAllowOperation` — aprobada
- API: `RoleAssignmentAuthorizationTests › RevokingAssignmentLeavesHistory` — aprobada
- API: `RoleAssignmentAuthorizationTests › SecondActiveAssignmentCanAuthorizeADifferentProgram` — aprobada
- Web: `features/console/sections/RolesSection.test.tsx › RolesSection el líder de programa delega a un operativo sobre una actividad, no sobre el programa` — aprobada

### HU-M1-04 · Múltiples roles sin extender permisos (PUCB-58)

- API: `PlanningFlowTests › IndependentActivitiesNeedAnExplicitActivityAssignment` — aprobada
- API: `RoleAssignmentAuthorizationTests › ActivityAssignmentDoesNotCoverAnotherActivity` — aprobada
- API: `RoleAssignmentAuthorizationTests › AdminAssignmentCanBeGlobal` — aprobada
- API: `RoleAssignmentAuthorizationTests › ExpiredAssignmentDoesNotAuthorize` — aprobada
- API: `RoleAssignmentAuthorizationTests › GlobalAssignmentRejectsScopeId` — aprobada
- API: `RoleAssignmentAuthorizationTests › MultipleRolesCanBeHeldWithoutCrossResourcePermissions` — aprobada
- API: `RoleAssignmentAuthorizationTests › NonActiveAccountDoesNotAuthorize` — aprobada
- API: `RoleAssignmentAuthorizationTests › ProgramAndActivityAssignmentsRequireScopeId` — aprobada
- API: `RoleAssignmentAuthorizationTests › ProgramLeaderCoversActivityBelongingToAssignedProgram` — aprobada
- API: `RoleAssignmentAuthorizationTests › ProgramLeaderInProgramADoesNotAccessProgramB` — aprobada
- API: `RoleAssignmentAuthorizationTests › ResourceStateMustAllowOperation` — aprobada
- API: `RoleAssignmentAuthorizationTests › RevokingAssignmentLeavesHistory` — aprobada
- API: `RoleAssignmentAuthorizationTests › SecondActiveAssignmentCanAuthorizeADifferentProgram` — aprobada
- Web: `features/console/access.test.ts › matriz de acceso de la consola M2: actividades y agregación están activas; gestionan ADMIN y PL, el operativo revisa` — aprobada
- Web: `features/console/access.test.ts › matriz de acceso de la consola el ADMIN gestiona todo y revisa la auditoría` — aprobada
- Web: `features/console/access.test.ts › matriz de acceso de la consola el líder de programa gestiona roles de su programa pero no aprueba cuentas ni promueve administradores` — aprobada
- Web: `features/console/access.test.ts › matriz de acceso de la consola el líder operativo revisa y registra, sin reportes` — aprobada
- Web: `features/console/access.test.ts › matriz de acceso de la consola periodos es solo del ADMIN e inscripciones está activa para quien gestiona` — aprobada
- Web: `features/console/access.test.ts › matriz de acceso de la consola un voluntario no ve secciones de la consola` — aprobada
- Web: `shared/session/capabilities.test.ts › capabilitiesOf el líder de programa conoce los programas que lidera` — aprobada
- Web: `shared/session/capabilities.test.ts › capabilitiesOf un líder sin programa abre la consola pero no lidera ningún programa` — aprobada
- Web: `shared/session/capabilities.test.ts › capabilitiesOf un rol revocado no da capacidades` — aprobada
- Web: `shared/session/capabilities.test.ts › capabilitiesOf un voluntario sin roles no abre la consola` — aprobada

### HU-M1-05 · Perfil propio y foto (PUCB-59)

- API: `AuthFlowTests › ProfileAndAccessEmailChangesAreAuditedAndTheEmailChangeRevokesSessions` — aprobada
- API: `AuthFlowTests › ProfileUpdateRejectsFieldsOverTheLimitWithProblemDetails` — aprobada
- API: `CareerPersistenceTests › CareerCanBeInsertedReadAndUpdated` — aprobada
- API: `CareerPersistenceTests › StaleCareerUpdateThrowsConcurrencyException` — aprobada
- API: `ImageProcessorTests › RegeneratesThumbnailAndValidatesDeclaredType` — aprobada
- API: `ImageProcessorTests › RejectsTextDisguisedAsImage` — aprobada
- API: `ProfileAndApprovalTests › OwnerCanUpdateAllowedProfileFields` — aprobada
- API: `ProfileAndApprovalTests › ProfileNeverUpdatesEmail` — aprobada
- API: `ProfileAndApprovalTests › ProfileRejectsFieldNotAllowedByRole` — aprobada
- API: `ProfileAndApprovalTests › ThirdPartyCannotUpdateProfile` — aprobada
- Web: `features/profile/ProfileSection.test.tsx › ProfileSection (HU-M1-05) guarda solo los campos autorizados, limpios, y avisa al terminar` — aprobada
- Web: `features/profile/ProfileSection.test.tsx › ProfileSection (HU-M1-05) muestra estado, verificación y roles vigentes por jerarquía` — aprobada
- Web: `features/profile/ProfileSection.test.tsx › ProfileSection (HU-M1-05) un error del servidor se muestra legible` — aprobada
- Web: `features/profile/ProfileSection.test.tsx › ProfileSection (HU-M1-05) valida nombres y teléfono antes de llamar a la API` — aprobada
- Web: `shared/api/http.test.ts › fetchImage descarga sin cookies y con la sesión en Authorization, para que R2 no exija Allow-Credentials` — aprobada
- Web: `shared/api/http.test.ts › fetchImage devuelve null si la imagen no existe` — aprobada
- Web: `shared/ui/ImageField/ImageField.test.tsx › ImageField rechaza un archivo que no es imagen sin llamar a la API` — aprobada
- Web: `shared/ui/ImageField/ImageField.test.tsx › ImageField sin imagen ofrece subir y envía el archivo por PUT multipart` — aprobada
- Web: `shared/ui/ImageField/ImageField.test.tsx › ImageField sin permiso de edición no muestra controles` — aprobada
- Web: `shared/ui/ImageField/ImageField.test.tsx › ImageField valida formato y peso antes de subir` — aprobada
- Móvil: `features/profile/__tests__/ProfilePhoto.test.tsx › Foto de perfil (HU-M1-05) ofrece cambiar o quitar cuando ya hay foto` — aprobada
- Móvil: `features/profile/__tests__/ProfilePhoto.test.tsx › Foto de perfil (HU-M1-05) rechaza formatos y tamaños que la API no acepta, sin llamarla` — aprobada
- Móvil: `features/profile/__tests__/ProfilePhoto.test.tsx › Foto de perfil (HU-M1-05) sube la foto elegida con multipart y el token de la sesión` — aprobada
- Móvil: `features/profile/__tests__/ProfileScreen.test.tsx › ProfileScreen (HU-M1-05) carga los datos, muestra solo roles vigentes y guarda los campos autorizados` — aprobada
- Móvil: `features/profile/__tests__/ProfileScreen.test.tsx › ProfileScreen (HU-M1-05) cerrar sesión termina la sesión` — aprobada
- Móvil: `features/profile/__tests__/ProfileScreen.test.tsx › ProfileScreen (HU-M1-05) lleva a cambiar el correo de acceso y a verificar el institucional` — aprobada
- Móvil: `features/profile/__tests__/ProfileScreen.test.tsx › ProfileScreen (HU-M1-05) valida antes de enviar y muestra el error del servidor` — aprobada

### HU-M1-06 · Auditoría de cambios administrativos (PUCB-60)

- API: `AdministrationApiTests › AdminApprovesOrRejectsExternalAccountsOnceAndEveryDecisionIsAudited` — aprobada
- API: `AdministrationApiTests › PromotionToAdminNeedsTwoDistinctActiveAdminsAndNeverTheBeneficiary` — aprobada
- API: `AuditEventFilterTests › NormalizeAppliesContractDefaults` — aprobada
- API: `AuditEventFilterTests › NormalizeRejectsEmptyIdentifiers` — aprobada
- API: `AuditEventFilterTests › NormalizeRejectsPaginationOutsideContract` — aprobada
- API: `AuditEventFilterTests › NormalizeRejectsReversedDateRange` — aprobada
- API: `AuditEventFilterTests › NormalizeTrimsFiltersAndConvertsDatesToUtc` — aprobada
- API: `AuditEventFilterTests › NormalizeTurnsBlankFiltersIntoNull` — aprobada
- API: `AuditEventTests › CreateNeverStoresPasswordsOrTokens` — aprobada
- API: `AuditEventTests › CreateRejectsBlankAction` — aprobada
- API: `AuditEventTests › CreateRejectsBlankResourceTypeAndEmptyResourceId` — aprobada
- API: `AuditEventTests › CreateRejectsEmptyActor` — aprobada
- API: `AuditEventTests › CreateStoresActorActionResourceAndUtcTimestamp` — aprobada
- API: `AuditEventTests › CreateSystemHasNoActor` — aprobada
- API: `AuditEventTests › CreateTreatsUnspecifiedTimeAsUtc` — aprobada
- API: `AuditEventTests › CreateWithoutDetailsStoresEmptyObject` — aprobada
- API: `AuditQueryServiceTests › AdminGetsPaginatedEventsWithNormalizedFilters` — aprobada
- API: `AuditQueryServiceTests › AdminWithoutActiveGlobalAssignmentCannotQuery` — aprobada
- API: `AuditQueryServiceTests › EmptyResultHasZeroPages` — aprobada
- API: `AuditQueryServiceTests › FilterValidationRunsAfterAuthorization` — aprobada
- API: `AuditQueryServiceTests › OnlyAdminWithActiveGlobalAssignmentCanQuery` — aprobada
- API: `AuditQueryServiceTests › SystemEventsHaveNoActor` — aprobada
- API: `AuditRecorderTests › ApprovingAnAccountEmitsAnAuditEvent` — aprobada
- API: `AuditRecorderTests › AssigningARoleEmitsAnAuditEvent` — aprobada
- API: `AuditRecorderTests › ChangingAccountStatusEmitsAnAuditEvent` — aprobada
- API: `AuditRecorderTests › ChangingStatusToTheSameValueIsRejected` — aprobada
- API: `AuditRecorderTests › RejectingAnAccountEmitsAnAuditEventWithTheReason` — aprobada
- API: `AuditRecorderTests › RejectingAnAccountRequiresAReason` — aprobada
- API: `AuditRecorderTests › RevokingARoleEmitsAnAuditEvent` — aprobada
- API: `AuditRecorderTests › SystemActionsAreRecordedWithoutActor` — aprobada
- Web: `features/console/sections/AdminSections.test.tsx › AuditSection (HU-M1-06) las acciones de planificación de M2 también se leen en español (PUCB-125)` — aprobada
- Web: `features/console/sections/AdminSections.test.tsx › AuditSection (HU-M1-06) sin permiso muestra el error del servidor` — aprobada
- Web: `features/console/sections/AdminSections.test.tsx › AuditSection (HU-M1-06) traduce operación, recurso, responsable y motivo` — aprobada

### HU-M1-07 · Suspender y reactivar cuentas (PUCB-61)

- API: `AccountStatusTransitionsTests › ActiveAccountCanBeSuspended` — aprobada
- API: `AccountStatusTransitionsTests › ReactivateRejectsAnyOtherStatus` — aprobada
- API: `AccountStatusTransitionsTests › SuspendRejectsAnyOtherStatus` — aprobada
- API: `AccountStatusTransitionsTests › SuspendedAccountCanBeReactivated` — aprobada
- API: `AccountSuspensionServiceTests › ReactivateDeniesNonAdminActors` — aprobada
- API: `AccountSuspensionServiceTests › ReactivateRejectsAccountsThatAreNotSuspended` — aprobada
- API: `AccountSuspensionServiceTests › ReactivateRejectsAnUnknownAccount` — aprobada
- API: `AccountSuspensionServiceTests › ReactivateSuspendedAccountReturnsItToActive` — aprobada
- API: `AccountSuspensionServiceTests › SuspendActiveAccountRevokesOnlyItsActiveSessions` — aprobada
- API: `AccountSuspensionServiceTests › SuspendDeniesActorsWithoutAnActiveGlobalAdminRole` — aprobada
- API: `AccountSuspensionServiceTests › SuspendRejectsAccountsThatAreNotActive` — aprobada
- API: `AccountSuspensionServiceTests › SuspendRejectsAnUnknownAccount` — aprobada
- API: `AccountSuspensionServiceTests › SuspendRequiresAReason` — aprobada
- API: `AuthFlowTests › ExpiredOrSuspendedSessionsCannotBeRenewed` — aprobada
- API: `AuthSessionTests › ExpiredSessionIsNotActive` — aprobada
- API: `AuthSessionTests › RevokeKeepsTheSessionHistoryAndTheFirstRevocationTime` — aprobada
- API: `AuthSessionTests › RevokedSessionIsNotActive` — aprobada
- API: `AuthSessionTests › SessionIsActiveWhileNotRevokedAndNotExpired` — aprobada
- Web: `features/console/sections/UsersSection.test.tsx › UsersSection el ADMIN suspende con motivo y reactiva una cuenta` — aprobada

### HU-M1-08 · Acceso con Google (PUCB-104)

- API: `AuthFlowTests › GoogleAccountWithoutPasswordProvesItsMailboxOnceToCreateOne` — aprobada
- API: `AuthFlowTests › PendingGoogleAccountCreatesItsPasswordWithoutASession` — aprobada
- API: `AuthFlowTests › RegisteringTheEmailOfAGoogleAccountSendsTheCodeToCreateItsPassword` — aprobada
- API: `GoogleAndRecoveryTests › AllowsLinkingOnlyWhenBothEmailsAreVerified` — aprobada
- API: `GoogleAndRecoveryTests › FirstExternalLoginIsPendingApproval` — aprobada
- API: `GoogleAndRecoveryTests › InstitutionalGoogleAccountNeedsNoApprovalData` — aprobada
- API: `GoogleAndRecoveryTests › InstitutionalGoogleAccountOpensASession` — aprobada
- API: `GoogleAndRecoveryTests › InstitutionalGoogleSignupRequiresContactDataBeforeIssuingSession` — aprobada
- API: `GoogleAndRecoveryTests › InstitutionalHostedDomainIsActive` — aprobada
- API: `GoogleAndRecoveryTests › NewExternalGoogleAccountAsksForApprovalDataWithGoogleNames` — aprobada
- API: `GoogleAndRecoveryTests › NewExternalGoogleAccountWaitsForApprovalWithoutSession` — aprobada
- API: `GoogleAndRecoveryTests › RejectsAnAudienceNotInTheConfiguredList` — aprobada
- API: `GoogleAndRecoveryTests › RejectsAnUnverifiedGoogleEmail` — aprobada
- Web: `features/auth/screens/AuthFlows.test.tsx › CreatePasswordPage (HU-M1-08) no envía si las contraseñas no coinciden` — aprobada
- Web: `features/auth/screens/AuthFlows.test.tsx › CreatePasswordPage (HU-M1-08) toma el correo del enlace, admite solo dígitos en el código y abre sesión` — aprobada
- Web: `features/auth/screens/AuthFlows.test.tsx › CreatePasswordPage (HU-M1-08) una cuenta externa pendiente queda en revisión, y un código vencido lo explica` — aprobada
- Web: `features/auth/screens/CompleteGoogleProfilePage.test.tsx › CompleteGoogleProfilePage sin token de Google pide volver a iniciar sesión` — aprobada
- Web: `features/auth/screens/CompleteGoogleProfilePage.test.tsx › CompleteGoogleProfilePage valida el teléfono y repite la solicitud con el mismo token y los datos completados` — aprobada
- Web: `features/auth/screens/LoginPage.test.tsx › LoginPage lleva a crear contraseña cuando la cuenta se creó con Google` — aprobada
- Móvil: `features/auth/__tests__/AuthFlows.test.tsx › CompleteGoogleProfileScreen (HU-M1-08) exige el teléfono y reenvía el token de Google con los datos de contacto` — aprobada
- Móvil: `features/auth/__tests__/AuthFlows.test.tsx › CreatePasswordScreen (HU-M1-08) crea la contraseña con el código y abre la sesión` — aprobada
- Móvil: `features/auth/__tests__/AuthFlows.test.tsx › CreatePasswordScreen (HU-M1-08) no envía si las contraseñas no coinciden; una cuenta externa queda en revisión` — aprobada
- Móvil: `features/auth/__tests__/GoogleSignIn.test.tsx › Acceso con Google (HU-M1-08) envía el ID token a la API y abre la sesión` — aprobada
- Móvil: `features/auth/__tests__/GoogleSignIn.test.tsx › Acceso con Google (HU-M1-08) informa cuando Google no verifica la cuenta` — aprobada
- Móvil: `features/auth/__tests__/GoogleSignIn.test.tsx › Acceso con Google (HU-M1-08) no llama a la API si la persona cancela el selector de cuentas` — aprobada

### HU-M1-09 · Recuperar contraseña con OTP (PUCB-105)

- API: `AuthFlowTests › OtpExpiresInTenMinutesAndUnknownAddressesHaveTheSameFailureBudget` — aprobada
- API: `AuthFlowTests › PasswordResetCodeWorksOnceRevokesEverySessionAndIsAudited` — aprobada
- API: `GoogleAndRecoveryTests › RecoveryCodeExpiresAndCannotBeReused` — aprobada
- API: `GoogleAndRecoveryTests › RecoveryCodeValidityIsConfigurable` — aprobada
- API: `GoogleAndRecoveryTests › RecoveryResponseIsIdenticalWhetherAccountExists` — aprobada
- API: `GoogleAndRecoveryTests › ResetRejectsWrongCodesSavesAttemptsAndLocksOut` — aprobada
- API: `GoogleAndRecoveryTests › ResetWithTheMailedCodeChangesThePasswordOnce` — aprobada
- API: `GoogleAndRecoveryTests › WrongRecoveryCodesAddUpToLockout` — aprobada
- API: `OneTimeCodeTests › AcceptsTheCorrectCodeAndStoresOnlyItsHash` — aprobada
- API: `OneTimeCodeTests › RejectsAnExpiredCode` — aprobada
- API: `OneTimeCodeTests › RejectsAnIncorrectCodeAndCountsTheAttempt` — aprobada
- API: `OneTimeCodeTests › RejectsReuseAfterSuccessfulVerification` — aprobada
- API: `OneTimeCodeTests › RejectsTheSixthAttempt` — aprobada
- Web: `features/auth/CodeBoxes.test.tsx › CodeBoxes Backspace en una casilla vacía vuelve a la anterior y la borra` — aprobada
- Web: `features/auth/CodeBoxes.test.tsx › CodeBoxes al pegar un código completo reparte los seis dígitos` — aprobada
- Web: `features/auth/CodeBoxes.test.tsx › CodeBoxes escribe un dígito por casilla, avanza solo e ignora lo que no es número` — aprobada
- Web: `features/auth/screens/AuthFlows.test.tsx › ForgotPasswordPage (HU-M1-09) con demasiados intentos pide esperar` — aprobada
- Web: `features/auth/screens/AuthFlows.test.tsx › ForgotPasswordPage (HU-M1-09) envía el correo y sigue a restablecer con el correo en el enlace` — aprobada
- Web: `features/auth/screens/AuthFlows.test.tsx › ForgotPasswordPage (HU-M1-09) valida el correo sin llamar a la API` — aprobada
- Web: `features/auth/screens/ResetPasswordPage.test.tsx › ResetPasswordPage avisa cuando el código es incorrecto o venció` — aprobada
- Web: `features/auth/screens/ResetPasswordPage.test.tsx › ResetPasswordPage envía correo, código y contraseña nueva, y confirma el cambio` — aprobada
- Móvil: `features/auth/__tests__/AuthFlows.test.tsx › ForgotPasswordScreen (HU-M1-09) con demasiados intentos pide esperar` — aprobada
- Móvil: `features/auth/__tests__/AuthFlows.test.tsx › ForgotPasswordScreen (HU-M1-09) pide el código y pasa a restablecer con el correo limpio` — aprobada
- Móvil: `features/auth/__tests__/AuthFlows.test.tsx › ForgotPasswordScreen (HU-M1-09) valida el correo sin llamar a la API` — aprobada
- Móvil: `features/auth/__tests__/ResetPasswordScreen.test.tsx › ResetPasswordScreen (HU-M1-09) envía correo, código OTP y contraseña nueva` — aprobada
- Móvil: `features/auth/__tests__/ResetPasswordScreen.test.tsx › ResetPasswordScreen (HU-M1-09) informa el código inválido o vencido y el bloqueo por intentos` — aprobada
- Móvil: `features/auth/__tests__/ResetPasswordScreen.test.tsx › ResetPasswordScreen (HU-M1-09) no llama a la API si el código no tiene seis dígitos` — aprobada

### HU-M1-10 · Dos administradores fundadores (PUCB-106)

- API: `FounderAdminsTests › ProductionStartCreatesExactlyTwoActiveAdminsAndARestartAddsNoMore` — aprobada

### HU-M1-11 · Doble aprobación de ADMIN (PUCB-107)

- API: `AdminGrantPolicyTests › BeneficiaryCannotApprove` — aprobada
- API: `AdminGrantPolicyTests › InactiveApproverIsRejected` — aprobada
- API: `AdminGrantPolicyTests › RemovingAdminIsAllowedWhenThreeAreActive` — aprobada
- API: `AdminGrantPolicyTests › RemovingAdminIsRejectedWhenOnlyTwoRemain` — aprobada
- API: `AdminGrantPolicyTests › SameApproverTwiceIsRejected` — aprobada
- API: `AdminGrantPolicyTests › TwoDistinctActiveAdminsCanApprove` — aprobada
- API: `AdministrationApiTests › PromotionToAdminNeedsTwoDistinctActiveAdminsAndNeverTheBeneficiary` — aprobada
- Web: `features/console/sections/AdminSections.test.tsx › AdminGrantsSection (HU-M1-11) cuenta las aprobaciones y no deja aprobar dos veces al mismo ADMIN` — aprobada
- Web: `features/console/sections/AdminSections.test.tsx › AdminGrantsSection (HU-M1-11) otro ADMIN registra su aprobación` — aprobada
- Web: `features/console/sections/AdminSections.test.tsx › AdminGrantsSection (HU-M1-11) solo ofrece promover a cuentas activas distintas de la propia y crea la solicitud` — aprobada

### HU-M1-12 · Solicitudes de cuentas externas (PUCB-108)

- API: `AccountFieldLimitsTests › ReapplyAndCompleteRegistrationRejectOversizedRelationship` — aprobada
- API: `AdministrationApiTests › AdminApprovesOrRejectsExternalAccountsOnceAndEveryDecisionIsAudited` — aprobada
- API: `AuthFlowTests › ExternalRegistrationRequiresMailboxProofAndCreatesOneApprovalWithAllFields` — aprobada
- API: `AuthFlowTests › PendingGoogleAccountCreatesItsPasswordWithoutASession` — aprobada
- API: `AuthFlowTests › RejectedAccountSeesWhenItCanReapplyAndReappliesKeepingTheHistory` — aprobada
- API: `GoogleAndRecoveryTests › FirstExternalLoginIsPendingApproval` — aprobada
- API: `GoogleAndRecoveryTests › NewExternalGoogleAccountAsksForApprovalDataWithGoogleNames` — aprobada
- API: `GoogleAndRecoveryTests › NewExternalGoogleAccountWaitsForApprovalWithoutSession` — aprobada
- API: `ProfileAndApprovalTests › OnlyActiveGlobalAdminCanApprove` — aprobada
- API: `ProfileAndApprovalTests › RejectedRequestCanBeResubmittedTheFollowingDayAndHistoryRemains` — aprobada
- API: `ProfileAndApprovalTests › RejectionRequiresReason` — aprobada
- Web: `features/auth/screens/AuthFlows.test.tsx › CompleteRegistrationPage (HU-M1-01, HU-M1-12) exige los datos de la solicitud y los envía limpios` — aprobada
- Web: `features/auth/screens/AuthFlows.test.tsx › CompleteRegistrationPage (HU-M1-01, HU-M1-12) si la verificación venció pide iniciar sesión de nuevo` — aprobada
- Web: `features/auth/screens/AuthFlows.test.tsx › CompleteRegistrationPage (HU-M1-01, HU-M1-12) sin correo verificado manda a iniciar sesión` — aprobada
- Web: `features/auth/screens/AuthFlows.test.tsx › PendingReviewPage (HU-M1-12) explica que la cuenta espera revisión y vuelve al acceso` — aprobada
- Web: `features/auth/screens/AuthFlows.test.tsx › ReapplyPage (HU-M1-12) antes de las 12 h indica desde cuándo puede volver a postular` — aprobada
- Web: `features/auth/screens/AuthFlows.test.tsx › ReapplyPage (HU-M1-12) muestra el motivo del rechazo y reenvía con la contraseña recibida del inicio de sesión` — aprobada
- Web: `features/auth/screens/AuthFlows.test.tsx › ReapplyPage (HU-M1-12) sin contraseña no envía, y con una incorrecta lo dice` — aprobada
- Web: `features/auth/screens/AuthFlows.test.tsx › ReapplyPage (HU-M1-12) sin cuenta en curso pide iniciar sesión` — aprobada
- Web: `features/auth/screens/LoginPage.test.tsx › LoginPage informa cuándo podrá volver a postular una cuenta rechazada` — aprobada
- Web: `features/console/sections/AdminSections.test.tsx › ApprovalsSection (HU-M1-12) avisa si la solicitud ya fue resuelta por otro ADMIN` — aprobada
- Web: `features/console/sections/AdminSections.test.tsx › ApprovalsSection (HU-M1-12) el rechazo exige motivo y lo envía` — aprobada
- Web: `features/console/sections/AdminSections.test.tsx › ApprovalsSection (HU-M1-12) muestra los datos de la solicitud y aprueba con doble confirmación` — aprobada
- Web: `features/console/sections/AdminSections.test.tsx › ApprovalsSection (HU-M1-12) sin solicitudes lo dice` — aprobada
- Móvil: `features/auth/__tests__/AuthFlows.test.tsx › CompleteRegistrationScreen (HU-M1-01, HU-M1-12) exige teléfono y relación, y envía la solicitud` — aprobada
- Móvil: `features/auth/__tests__/AuthFlows.test.tsx › PendingReviewScreen (HU-M1-12) explica la revisión y vuelve al inicio de sesión` — aprobada

### HU-M1-13 · Correo institucional y cambio de correo (PUCB-109)

- API: `AccountEmailServiceTests › ConfirmEmailChangeAppliesTheNewAddressAndRevokesEveryActiveSession` — aprobada
- API: `AccountEmailServiceTests › ConfirmEmailChangeRejectsAnAddressTakenAfterTheRequest` — aprobada
- API: `AccountEmailServiceTests › ConfirmEmailChangeRejectsAnExpiredCode` — aprobada
- API: `AccountEmailServiceTests › ConfirmEmailChangeRejectsAnInvalidCodeAndKeepsTheAccountUntouched` — aprobada
- API: `AccountEmailServiceTests › ConfirmEmailChangeRejectsAnUnknownAccount` — aprobada
- API: `AccountEmailServiceTests › ConfirmEmailChangeStopsAfterFiveWrongAttempts` — aprobada
- API: `AccountEmailServiceTests › ConfirmEmailChangeWithoutAPendingRequestIsRejected` — aprobada
- API: `AccountEmailServiceTests › ConfirmInstitutionalEmailMarksTheAddressAsVerifiedWithoutRevokingSessions` — aprobada
- API: `AccountEmailServiceTests › ConfirmInstitutionalEmailRejectsAnAddressTakenAfterTheRequest` — aprobada
- API: `AccountEmailServiceTests › ConfirmInstitutionalEmailRejectsAnInvalidCode` — aprobada
- API: `AccountEmailServiceTests › ConfirmInstitutionalEmailWithoutAPendingRequestIsRejected` — aprobada
- API: `AccountEmailServiceTests › PendingInstitutionalVerificationCannotBeUsedToChangeTheAccessEmail` — aprobada
- API: `AccountEmailServiceTests › RequestEmailChangeRejectsAWrongPassword` — aprobada
- API: `AccountEmailServiceTests › RequestEmailChangeRejectsAnAddressAlreadyInUse` — aprobada
- API: `AccountEmailServiceTests › RequestEmailChangeRejectsAnInvalidAddress` — aprobada
- API: `AccountEmailServiceTests › RequestEmailChangeRejectsAnUnknownAccount` — aprobada
- API: `AccountEmailServiceTests › RequestEmailChangeRejectsTheCurrentAddress` — aprobada
- API: `AccountEmailServiceTests › RequestEmailChangeStoresAPendingVerificationForTheNewAddress` — aprobada
- API: `AccountEmailServiceTests › RequestInstitutionalEmailRejectsANonInstitutionalDomain` — aprobada
- API: `AccountEmailServiceTests › RequestInstitutionalEmailRejectsAnAddressAlreadyInUse` — aprobada
- API: `AccountEmailServiceTests › RequestInstitutionalEmailStoresAPendingVerification` — aprobada
- API: `AccountEmailTests › ConfirmEmailChangeRejectsAChallengeForAnotherPurpose` — aprobada
- API: `AccountEmailTests › ConfirmEmailChangeWithAValidCodeUpdatesTheAddressAndMarksItVerified` — aprobada
- API: `AccountEmailTests › ConfirmEmailChangeWithAnInvalidCodeKeepsTheCurrentAddress` — aprobada
- API: `AccountEmailTests › ConfirmInstitutionalEmailMarksItVerifiedAndEnablesHourCommitments` — aprobada
- API: `AccountEmailTests › ConfirmInstitutionalEmailRejectsAPendingExternalAddress` — aprobada
- API: `AccountEmailTests › RequestEmailChangeRejectsTheCurrentAddress` — aprobada
- API: `AccountEmailTests › RequestInstitutionalEmailRejectsOtherDomains` — aprobada
- API: `AccountVerificationTests › AdminReplacesLostEmailWithoutManualVerification` — aprobada
- API: `AccountVerificationTests › InstitutionalAccountIsVerifiedAndLosesItWhenTheAccessEmailBecomesExternal` — aprobada
- API: `AccountVerificationTests › WrongCurrentPasswordOnEmailChangeIsForbiddenAndKeepsTheSession` — aprobada
- API: `AuthFlowTests › ProfileAndAccessEmailChangesAreAuditedAndTheEmailChangeRevokesSessions` — aprobada
- API: `EmailAddressTests › ExternalAddressesAreNotInstitutional` — aprobada
- API: `EmailAddressTests › InstitutionalAddressesAreDetected` — aprobada
- API: `EmailAddressTests › InvalidAddressesAreRejected` — aprobada
- API: `EmailAddressTests › ValidAddressesAreNormalized` — aprobada
- API: `InstitutionalEmailDomainTests › OtherAddressesAreNotInstitutional` — aprobada
- API: `InstitutionalEmailDomainTests › UcbAddressesAreInstitutional` — aprobada
- API: `InstitutionalEmailPolicyTests › InstitutionalDomainIsRecognized` — aprobada
- API: `InstitutionalEmailPolicyTests › OtherDomainsAreExternal` — aprobada
- API: `PendingEmailVerificationTests › CreateKeepsThePurposeAndHashesTheCode` — aprobada
- API: `PendingEmailVerificationTests › RestoredChallengeStillVerifiesTheCode` — aprobada
- API: `PendingEmailVerificationTests › WrongCodeIsRejectedAndCountsTheAttempt` — aprobada
- Web: `features/console/sections/UsersSection.test.tsx › UsersSection un líder solo revisa: ve la verificación pero no las acciones` — aprobada
- Web: `features/console/sections/UsersSection.test.tsx › UsersSection ya no ofrece verificación manual: la verificación es automática o por reemplazo de correo` — aprobada
- Web: `features/profile/EmailSettings.test.tsx › EmailSettings · cambio de correo de acceso con contraseña incorrecta (403 INVALID_PASSWORD) avisa sin renovar ni cerrar la sesión` — aprobada
- Web: `features/profile/EmailSettings.test.tsx › EmailSettings · cambio de correo de acceso un 403 sin el código INVALID_PASSWORD muestra el mensaje del servidor` — aprobada
- Web: `features/profile/ProfileSection.test.tsx › ChangeEmailAction · cambio de correo por ADMIN (HU-M1-13) exige un correo válido distinto del actual y un motivo` — aprobada
- Móvil: `features/profile/__tests__/ChangeEmailScreen.test.tsx › ChangeEmailScreen (HU-M1-13) con contraseña incorrecta (403 INVALID_PASSWORD) avisa sin renovar ni cerrar la sesión` — aprobada
- Móvil: `features/profile/__tests__/ChangeEmailScreen.test.tsx › ChangeEmailScreen (HU-M1-13) un 403 sin el código INVALID_PASSWORD muestra el mensaje del servidor` — aprobada
- Móvil: `features/profile/__tests__/EmailScreens.test.tsx › Cambio del correo de acceso (HU-M1-13) valida el correo antes de llamar a la API` — aprobada
- Móvil: `features/profile/__tests__/EmailScreens.test.tsx › Correo institucional (HU-M1-13) pide el código y luego lo verifica` — aprobada
- Móvil: `features/profile/__tests__/EmailScreens.test.tsx › Correo institucional (HU-M1-13) rechaza un correo que no es @ucb.edu.bo sin llamar a la API` — aprobada
