import json
import os
from pathlib import Path
import shutil
import subprocess

root = Path(__file__).resolve().parents[1]
project = root / "TaskFlow.Api"
dotnet = shutil.which("dotnet") or str(Path.home() / ".dotnet/dotnet")
profiles = {
    "User": ("student", []),
    "Manager": ("manager", ["--claim", "permission=tasks.write"]),
    "Admin": ("admin", ["--claim", "permission=tasks.write"])
}
tokens = {}

for role, (name, claims) in profiles.items():
    result = subprocess.run([
        dotnet, "user-jwts", "create", "--project", str(project),
        "--name", name, "--role", role, "--claim", f"userId=lab-{name}",
        "--audience", "http://127.0.0.1:5182", "--valid-for", "30m",
        "--output", "json", *claims
    ], cwd=root, capture_output=True, text=True)
    if result.returncode != 0:
        raise SystemExit("Nie udało się utworzyć tokenu. Sprawdź .NET SDK i uprawnienia do user-secrets.")
    data = json.loads(result.stdout)
    token = data.get("Token")
    if not token:
        raise SystemExit("Narzędzie nie zwróciło tokenu w formacie JSON.")
    tokens[role] = token

folder = root / ".local"
folder.mkdir(mode=0o700, exist_ok=True)
os.chmod(folder, 0o700)
path = folder / "tokens.json"
descriptor = os.open(path, os.O_WRONLY | os.O_CREAT | os.O_TRUNC, 0o600)
os.chmod(path, 0o600)
with os.fdopen(descriptor, "w", encoding="utf-8") as output:
    json.dump(tokens, output, ensure_ascii=False, indent=2)
    output.write("\n")

print("Utworzono lokalne tokeny User, Manager i Admin. Ważność wynosi 30 minut.")
print("Zapisano je w .local/tokens.json. Ten katalog jest pomijany przez Git.")
print("Klucz podpisujący przechowuje narzędzie .NET w user-secrets.")
print("Uruchom aplikację i otwórz http://127.0.0.1:5182/swagger.")
