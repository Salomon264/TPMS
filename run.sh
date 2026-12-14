#!/usr/bin/env bash
# Запуск основного проекта TpmsGateway.
# Любые аргументы передаются приложению, например: ./run.sh --Tpms:Source=Stdin
set -euo pipefail

cd "$(dirname "$0")"

if ! command -v dotnet >/dev/null 2>&1; then
    echo "Не найден dotnet. Установите .NET 8 SDK: https://dotnet.microsoft.com/download" >&2
    exit 1
fi

exec dotnet run --project TpmsGateway "$@"
