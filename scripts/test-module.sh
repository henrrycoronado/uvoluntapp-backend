#!/usr/bin/env bash
# Ejecuta las pruebas xUnit de un módulo y, opcionalmente, de una capa.
#   scripts/test-module.sh M1            -> todo M1 (unitarias e integración)
#   scripts/test-module.sh M2 unit       -> solo unitarias de M2
#   scripts/test-module.sh all integration
#   scripts/test-module.sh all contract  -> contrato OpenAPI frente a los controladores
#   scripts/test-module.sh HU-M1-01      -> solo las pruebas de una historia (también HU-M2-xx o Transversal)
#   COVERAGE=1 scripts/test-module.sh M2 -> además deja resultados .trx y cobertura Cobertura en TestResults/
# Módulos: M1, M2, M4 (inscripción previa), Core (persistencia y transversales), all.
# Las de integración levantan PostgreSQL con Testcontainers: Docker debe estar en marcha.
set -euo pipefail
module="${1:-all}"
layer="${2:-all}"

filters=()
case "$module" in
  all) ;;
  HU-*|Transversal) filters+=("HU=$module") ;;
  *) filters+=("Module=$module") ;;
esac
case "$layer" in
  all) ;;
  unit) filters+=("Layer=Unit") ;;
  integration) filters+=("Layer=Integration") ;;
  contract) filters+=("Layer=Contract") ;;
  *) echo "Capa no válida: $layer (unit | integration | contract | all)" >&2; exit 2 ;;
esac

args=(test Uvoluntapp.Backend.slnx --logger "console;verbosity=minimal")
if [[ "${COVERAGE:-0}" == "1" ]]; then
  args+=(--results-directory TestResults --logger "trx" --collect "XPlat Code Coverage" --settings coverage.runsettings)
fi
if ((${#filters[@]})); then
  args+=(--filter "$(IFS='&'; echo "${filters[*]}")")
fi
exec dotnet "${args[@]}"
