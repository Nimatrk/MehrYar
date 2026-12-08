#!/bin/sh
set -eu
if [ "$#" -gt 0 ]; then exec dotnet MehrYar.Api.dll "$@"; fi
case "${Deployment__Profile:-PortableCrud}" in
  PortableCrud|LiaraCrud)
    # explicit first-deploy or upgrade opt-in; production restarts do not regenerate models
    if [ "${Deployment__MigrateOnStart:-false}" = true ]; then
        dotnet MehrYar.Api.dll --migrate
    fi
    ;;
esac
exec dotnet MehrYar.Api.dll
