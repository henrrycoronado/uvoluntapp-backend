# Reporte de pruebas del incremento M1 (PUCB-253)

Ejecución del 11/12/2026 sobre `develop` de los tres repositorios, con las pruebas agrupadas por módulo (`scripts/test-module.sh M1` en la API, `npm run test:module -- M1` en web y móvil). Todas las pruebas listadas pasaron; ninguna se omitió.

Herramientas: xUnit con Testcontainers (PostgreSQL efímero) en la API, Vitest y Testing Library en la web, Jest y React Native Testing Library en el móvil. La CI (`ci.yml`) repite estas pruebas en cada pull request y exige `ci-gate`.

## Resumen por historia

| Historia | Jira | Descripción | API | Web | Móvil | Resultado |
| --- | --- | --- | ---: | ---: | ---: | --- |
| HU-M1-01 | PUCB-55 | Registrar cuenta y confirmar correo con OTP | 40 | 2 | 2 | Aprobado |
| HU-M1-02 | PUCB-56 | Iniciar y cerrar sesión | 24 | 2 | 18 | Aprobado |
| HU-M1-03 | PUCB-57 | Asignar y revocar responsabilidades contextuales | 11 | 1 | 0 | Aprobado |
| HU-M1-04 | PUCB-58 | Múltiples roles sin extender permisos | 12 | 10 | 0 | Aprobado |
| HU-M1-05 | PUCB-59 | Perfil propio y foto | 9 | 6 | 3 | Aprobado |
| HU-M1-06 | PUCB-60 | Auditoría de cambios administrativos | 28 | 0 | 0 | Aprobado |
| HU-M1-07 | PUCB-61 | Suspender y reactivar cuentas | 14 | 1 | 0 | Aprobado |
| HU-M1-08 | PUCB-104 | Acceso con Google | 12 | 3 | 3 | Aprobado |
| HU-M1-09 | PUCB-105 | Recuperar contraseña con OTP | 8 | 5 | 3 | Aprobado |
| HU-M1-10 | PUCB-106 | Dos administradores fundadores | 1 | 0 | 0 | Aprobado |
| HU-M1-11 | PUCB-107 | Doble aprobación de ADMIN | 7 | 0 | 0 | Aprobado |
| HU-M1-12 | PUCB-108 | Solicitudes de cuentas externas | 14 | 1 | 0 | Aprobado |
| HU-M1-13 | PUCB-109 | Correo institucional y cambio de correo | 33 | 2 | 0 | Aprobado |

Una misma prueba puede respaldar más de una historia cuando el criterio es compartido.

## Detalle por historia

### HU-M1-01 · Registrar cuenta y confirmar correo con OTP (PUCB-55)

- API: `AccountFieldLimitsTests › LoginRejectsOversizedPassword` — aprobada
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
- API: `AuthFlowTests › RegistrationStoresThePhoneInTheProfile` — aprobada
- API: `EmailAddressTests › ExternalAddressesAreNotInstitutional` — aprobada
- API: `EmailAddressTests › InstitutionalAddressesAreDetected` — aprobada
- API: `EmailAddressTests › InvalidAddressesAreRejected` — aprobada
- API: `EmailAddressTests › ValidAddressesAreNormalized` — aprobada
- API: `InstitutionalEmailDomainTests › OtherAddressesAreNotInstitutional` — aprobada
- API: `InstitutionalEmailDomainTests › UcbAddressesAreInstitutional` — aprobada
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
- Web: `features/auth/screens/RegisterPage.test.tsx › RegisterPage envía el teléfono y pasa a verificar el correo` — aprobada
- Web: `features/auth/screens/RegisterPage.test.tsx › RegisterPage valida en el cliente y enfoca el primer campo con error` — aprobada
- Móvil: `features/auth/__tests__/RegisterScreen.test.tsx › RegisterScreen (HU-M1-01) avisa cuando las contraseñas no coinciden` — aprobada
- Móvil: `features/auth/__tests__/RegisterScreen.test.tsx › RegisterScreen (HU-M1-01) registra con los datos limpios y pide el código OTP` — aprobada

### HU-M1-02 · Iniciar y cerrar sesión (PUCB-56)

- API: `AuthFlowTests › ConcurrentRefreshHasOneWinnerAndLogoutRevokesOnlyItsSession` — aprobada
- API: `AuthFlowTests › ExpiredOrSuspendedSessionsCannotBeRenewed` — aprobada
- API: `AuthFlowTests › FailedLoginsAccumulateInIdentityAndLockOutTheAccount` — aprobada
- API: `AuthFlowTests › InstitutionalRegistrationCreatesOneSessionAndAUsedCodeCannotBeReplayed` — aprobada
- API: `AuthFlowTests › PasswordResetCodeWorksOnceRevokesEverySessionAndIsAudited` — aprobada
- API: `AuthFlowTests › PendingGoogleAccountCreatesItsPasswordWithoutASession` — aprobada
- API: `AuthFlowTests › ProfileAndAccessEmailChangesAreAuditedAndTheEmailChangeRevokesSessions` — aprobada
- API: `AuthFlowTests › SixthLoginIsLimitedIndependentlyByEmailAndIp` — aprobada
- API: `AuthSessionTests › ExpiredSessionIsNotActive` — aprobada
- API: `AuthSessionTests › RevokeKeepsTheSessionHistoryAndTheFirstRevocationTime` — aprobada
- API: `AuthSessionTests › RevokedSessionIsNotActive` — aprobada
- API: `AuthSessionTests › SessionIsActiveWhileNotRevokedAndNotExpired` — aprobada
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

- API: `AuditRecorderTests › AssigningARoleEmitsAnAuditEvent` — aprobada
- API: `AuditRecorderTests › RevokingARoleEmitsAnAuditEvent` — aprobada
- API: `LeaderAssignmentPolicyTests › ProgramLeaderCanAssignOperationalLeaderInProgramItLeads` — aprobada
- API: `LeaderAssignmentPolicyTests › ProgramLeaderCanRevokeOperationalLeaderOfItsProgram` — aprobada
- API: `LeaderAssignmentPolicyTests › ProgramLeaderCannotAssignActivityScopedRoles` — aprobada
- API: `LeaderAssignmentPolicyTests › ProgramLeaderCannotAssignAnotherProgramLeader` — aprobada
- API: `LeaderAssignmentPolicyTests › ProgramLeaderCannotAssignInAnotherProgram` — aprobada
- API: `LeaderAssignmentPolicyTests › ProgramLeaderCannotRevokeAnotherProgramLeader` — aprobada
- API: `LeaderAssignmentPolicyTests › ProgramLeaderCannotRevokeOperationalLeaderOfAnotherProgram` — aprobada
- API: `LeaderAssignmentPolicyTests › ProgramLeaderWithoutProgramCannotAssignAnything` — aprobada
- API: `LeaderAssignmentPolicyTests › RevokedLeadershipNoLongerGrantsRights` — aprobada
- Web: `features/console/sections/RolesSection.test.tsx › RolesSection el líder de programa delega a un operativo sobre una actividad, no sobre el programa` — aprobada

### HU-M1-04 · Múltiples roles sin extender permisos (PUCB-58)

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

- API: `AuthFlowTests › ProfileUpdateRejectsFieldsOverTheLimitWithProblemDetails` — aprobada
- API: `CareerPersistenceTests › CareerCanBeInsertedReadAndUpdated` — aprobada
- API: `CareerPersistenceTests › StaleCareerUpdateThrowsConcurrencyException` — aprobada
- API: `ImageProcessorTests › RegeneratesThumbnailAndValidatesDeclaredType` — aprobada
- API: `ImageProcessorTests › RejectsTextDisguisedAsImage` — aprobada
- API: `ProfileAndApprovalTests › OwnerCanUpdateAllowedProfileFields` — aprobada
- API: `ProfileAndApprovalTests › ProfileNeverUpdatesEmail` — aprobada
- API: `ProfileAndApprovalTests › ProfileRejectsFieldNotAllowedByRole` — aprobada
- API: `ProfileAndApprovalTests › ThirdPartyCannotUpdateProfile` — aprobada
- Web: `shared/api/http.test.ts › fetchImage descarga sin cookies y con la sesión en Authorization, para que R2 no exija Allow-Credentials` — aprobada
- Web: `shared/api/http.test.ts › fetchImage devuelve null si la imagen no existe` — aprobada
- Web: `shared/ui/ImageField/ImageField.test.tsx › ImageField rechaza un archivo que no es imagen sin llamar a la API` — aprobada
- Web: `shared/ui/ImageField/ImageField.test.tsx › ImageField sin imagen ofrece subir y envía el archivo por PUT multipart` — aprobada
- Web: `shared/ui/ImageField/ImageField.test.tsx › ImageField sin permiso de edición no muestra controles` — aprobada
- Web: `shared/ui/ImageField/ImageField.test.tsx › ImageField valida formato y peso antes de subir` — aprobada
- Móvil: `features/profile/__tests__/ProfilePhoto.test.tsx › Foto de perfil (HU-M1-05) ofrece cambiar o quitar cuando ya hay foto` — aprobada
- Móvil: `features/profile/__tests__/ProfilePhoto.test.tsx › Foto de perfil (HU-M1-05) rechaza formatos y tamaños que la API no acepta, sin llamarla` — aprobada
- Móvil: `features/profile/__tests__/ProfilePhoto.test.tsx › Foto de perfil (HU-M1-05) sube la foto elegida con multipart y el token de la sesión` — aprobada

### HU-M1-06 · Auditoría de cambios administrativos (PUCB-60)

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
- Web: `features/console/sections/UsersSection.test.tsx › UsersSection el ADMIN suspende con motivo y reactiva una cuenta` — aprobada

### HU-M1-08 · Acceso con Google (PUCB-104)

- API: `AuthFlowTests › GoogleAccountWithoutPasswordProvesItsMailboxOnceToCreateOne` — aprobada
- API: `AuthFlowTests › PendingGoogleAccountCreatesItsPasswordWithoutASession` — aprobada
- API: `AuthFlowTests › RegisteringTheEmailOfAGoogleAccountSendsTheCodeToCreateItsPassword` — aprobada
- API: `GoogleAndRecoveryTests › AllowsLinkingOnlyWhenBothEmailsAreVerified` — aprobada
- API: `GoogleAndRecoveryTests › InstitutionalGoogleAccountNeedsNoApprovalData` — aprobada
- API: `GoogleAndRecoveryTests › InstitutionalGoogleAccountOpensASession` — aprobada
- API: `GoogleAndRecoveryTests › InstitutionalGoogleSignupRequiresContactDataBeforeIssuingSession` — aprobada
- API: `GoogleAndRecoveryTests › InstitutionalHostedDomainIsActive` — aprobada
- API: `GoogleAndRecoveryTests › NewExternalGoogleAccountAsksForApprovalDataWithGoogleNames` — aprobada
- API: `GoogleAndRecoveryTests › NewExternalGoogleAccountWaitsForApprovalWithoutSession` — aprobada
- API: `GoogleAndRecoveryTests › RejectsAnAudienceNotInTheConfiguredList` — aprobada
- API: `GoogleAndRecoveryTests › RejectsAnUnverifiedGoogleEmail` — aprobada
- Web: `features/auth/screens/CompleteGoogleProfilePage.test.tsx › CompleteGoogleProfilePage sin token de Google pide volver a iniciar sesión` — aprobada
- Web: `features/auth/screens/CompleteGoogleProfilePage.test.tsx › CompleteGoogleProfilePage valida el teléfono y repite la solicitud con el mismo token y los datos completados` — aprobada
- Web: `features/auth/screens/LoginPage.test.tsx › LoginPage lleva a crear contraseña cuando la cuenta se creó con Google` — aprobada
- Móvil: `features/auth/__tests__/GoogleSignIn.test.tsx › Acceso con Google (HU-M1-08) envía el ID token a la API y abre la sesión` — aprobada
- Móvil: `features/auth/__tests__/GoogleSignIn.test.tsx › Acceso con Google (HU-M1-08) informa cuando Google no verifica la cuenta` — aprobada
- Móvil: `features/auth/__tests__/GoogleSignIn.test.tsx › Acceso con Google (HU-M1-08) no llama a la API si la persona cancela el selector de cuentas` — aprobada

### HU-M1-09 · Recuperar contraseña con OTP (PUCB-105)

- API: `AuthFlowTests › PasswordResetCodeWorksOnceRevokesEverySessionAndIsAudited` — aprobada
- API: `AuthFlowTests › RateWindowAdmitsAttemptsAgainAfterExpiry` — aprobada
- API: `GoogleAndRecoveryTests › RecoveryCodeExpiresAndCannotBeReused` — aprobada
- API: `GoogleAndRecoveryTests › RecoveryCodeValidityIsConfigurable` — aprobada
- API: `GoogleAndRecoveryTests › RecoveryResponseIsIdenticalWhetherAccountExists` — aprobada
- API: `GoogleAndRecoveryTests › ResetRejectsWrongCodesSavesAttemptsAndLocksOut` — aprobada
- API: `GoogleAndRecoveryTests › ResetWithTheMailedCodeChangesThePasswordOnce` — aprobada
- API: `GoogleAndRecoveryTests › WrongRecoveryCodesAddUpToLockout` — aprobada
- Web: `features/auth/CodeBoxes.test.tsx › CodeBoxes Backspace en una casilla vacía vuelve a la anterior y la borra` — aprobada
- Web: `features/auth/CodeBoxes.test.tsx › CodeBoxes al pegar un código completo reparte los seis dígitos` — aprobada
- Web: `features/auth/CodeBoxes.test.tsx › CodeBoxes escribe un dígito por casilla, avanza solo e ignora lo que no es número` — aprobada
- Web: `features/auth/screens/ResetPasswordPage.test.tsx › ResetPasswordPage avisa cuando el código es incorrecto o venció` — aprobada
- Web: `features/auth/screens/ResetPasswordPage.test.tsx › ResetPasswordPage envía correo, código y contraseña nueva, y confirma el cambio` — aprobada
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
- API: `SchemaConstraintTests › GrantRequestRejectsASecondApprovalByTheSameAdmin` — aprobada

### HU-M1-12 · Solicitudes de cuentas externas (PUCB-108)

- API: `AuthFlowTests › ExternalRegistrationRequiresMailboxProofAndCreatesOneApprovalWithAllFields` — aprobada
- API: `AuthFlowTests › RejectedAccountSeesWhenItCanReapplyAndReappliesKeepingTheHistory` — aprobada
- API: `CompleteRegistrationRequestValidatorTests › AcceptsCompleteExternalRequest` — aprobada
- API: `CompleteRegistrationRequestValidatorTests › RejectsInvalidEmail` — aprobada
- API: `CompleteRegistrationRequestValidatorTests › RejectsMissingNames` — aprobada
- API: `CompleteRegistrationRequestValidatorTests › RejectsMissingPastoralRelation` — aprobada
- API: `CompleteRegistrationRequestValidatorTests › RejectsMissingPhone` — aprobada
- API: `GoogleAndRecoveryTests › FirstExternalLoginIsPendingApproval` — aprobada
- API: `GoogleAndRecoveryTests › NewExternalGoogleAccountAsksForApprovalDataWithGoogleNames` — aprobada
- API: `GoogleAndRecoveryTests › NewExternalGoogleAccountWaitsForApprovalWithoutSession` — aprobada
- API: `ProfileAndApprovalTests › OnlyActiveGlobalAdminCanApprove` — aprobada
- API: `ProfileAndApprovalTests › ProfileRejectsFieldNotAllowedByRole` — aprobada
- API: `ProfileAndApprovalTests › RejectedRequestCanBeResubmittedTheFollowingDayAndHistoryRemains` — aprobada
- API: `ProfileAndApprovalTests › RejectionRequiresReason` — aprobada
- Web: `features/auth/screens/LoginPage.test.tsx › LoginPage informa cuándo podrá volver a postular una cuenta rechazada` — aprobada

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
- API: `PendingEmailVerificationTests › CreateKeepsThePurposeAndHashesTheCode` — aprobada
- API: `PendingEmailVerificationTests › RestoredChallengeStillVerifiesTheCode` — aprobada
- API: `PendingEmailVerificationTests › WrongCodeIsRejectedAndCountsTheAttempt` — aprobada
- Web: `features/console/sections/UsersSection.test.tsx › UsersSection un líder solo revisa: ve la verificación pero no las acciones` — aprobada
- Web: `features/console/sections/UsersSection.test.tsx › UsersSection ya no ofrece verificación manual: la verificación es automática o por reemplazo de correo` — aprobada

## Totales del módulo

- API: 243 pruebas · Web: 27 · Móvil: 14.
- Pruebas transversales (módulo Core: contrato OpenAPI, esquema, migraciones, cliente HTTP y sesión) se reportan aparte y también pasan.

## Alcance por plataforma y brechas

- **Móvil:** cubre la experiencia del voluntario (TRD, DT-03). Las historias de administración (HU-M1-03, 04, 06, 07, 10, 11 y 12) quedan en la consola web por diseño. HU-M1-13 tiene pantallas en el móvil (verificación institucional y cambio de correo) pero aún no tiene pruebas automatizadas propias.
- **Web:** HU-M1-06 (consulta de auditoría), HU-M1-10, HU-M1-11 (doble aprobación) y HU-M1-12 (aprobaciones) se respaldan con pruebas de la API; sus pantallas de consola no tienen pruebas de componentes todavía.
- Las pruebas manuales en el teléfono (acceso con correo y con Google, registro y foto de perfil) se registran como evidencia aparte.
