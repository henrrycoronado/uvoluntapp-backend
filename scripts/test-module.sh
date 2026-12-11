#!/usr/bin/env bash
# Ejecuta las pruebas xUnit de un módulo y, opcionalmente, de una capa.
#   scripts/test-module.sh M1            -> todo M1 (unitarias e integración)
#   scripts/test-module.sh M2 unit       -> solo unitarias de M2
#   scripts/test-module.sh all integration
#   scripts/test-module.sh all contract  -> contrato OpenAPI frente a los controladores
# Módulos: M1, M2, M4 (inscripción previa), Core (persistencia y transversales), all.
# Las de integración levantan PostgreSQL con Testcontainers: Docker debe estar en marcha.
set -euo pipefail
module="${1:-all}"
layer="${2:-all}"

filters=()
[[ "$module" != "all" ]] && filters+=("Module=$module")
case "$layer" in
  all) ;;
  unit) filters+=("Layer=Unit") ;;
  integration) filters+=("Layer=Integration") ;;
  contract) filters+=("Layer=Contract") ;;
  *) echo "Capa no válida: $layer (unit | integration | contract | all)" >&2; exit 2 ;;
esac

args=(test Uvoluntapp.Backend.slnx --logger "console;verbosity=minimal")
if ((${#filters[@]})); then
  args+=(--filter "$(IFS='&'; echo "${filters[*]}")")
fi
exec dotnet "${args[@]}"
