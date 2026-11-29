#!/bin/bash
set -euo pipefail

cd "$(dirname "$0")"

if ! command -v dotnet >/dev/null 2>&1 && [ -x "$HOME/.dotnet/dotnet" ]; then
    export DOTNET_ROOT="$HOME/.dotnet"
    export PATH="$DOTNET_ROOT:$PATH"
fi

echo "Po uruchomieniu otwórz http://127.0.0.1:5182/swagger."
echo "Tokeny do ćwiczeń przygotujesz przez Przygotuj-tokeny.command."
echo "Control+C zatrzymuje aplikację."

exec dotnet run --project TaskFlow.Api
