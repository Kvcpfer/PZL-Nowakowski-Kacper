#!/bin/bash
set -euo pipefail

cd "$(dirname "$0")"

if ! command -v dotnet >/dev/null 2>&1 && [ -x "$HOME/.dotnet/dotnet" ]; then
    export DOTNET_ROOT="$HOME/.dotnet"
    export PATH="$DOTNET_ROOT:$PATH"
fi

if lsof -nP -iTCP:5182 -sTCP:LISTEN >/dev/null 2>&1; then
    echo "Port 5182 jest zajęty. Zatrzymaj poprzednie API przed uruchomieniem demo."
    exit 1
fi

mkdir -p .local/demo
python3 scripts/przygotuj_tokeny.py
export ConnectionStrings__TaskFlow="Data Source=$PWD/.local/demo/taskflow.db;Foreign Keys=True"

echo "Demo używa osobnej bazy .local/demo/taskflow.db i kalendarza Stub."
echo "Otwórz http://127.0.0.1:5182/swagger w przeglądarce Codex."
echo "W drugim terminalu uruchom: python3 scripts/demo_final.py"
echo "Control+C zatrzymuje demo."

exec dotnet run --project TaskFlow.Api -- --ExternalServices:Calendar:UseStub=true
