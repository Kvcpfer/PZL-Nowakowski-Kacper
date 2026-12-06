import json
from datetime import datetime, timezone
from pathlib import Path
from urllib.error import HTTPError
from urllib.request import Request, urlopen

root = Path(__file__).resolve().parents[1]
token_file = root / ".local/tokens.json"
if not token_file.exists():
    raise SystemExit("Najpierw uruchom Demo-TaskFlow.command.")
tokens = json.loads(token_file.read_text())
base_url = "http://127.0.0.1:5182"
steps = []


def request(method, path, expected, role=None, body=None):
    headers = {}
    if role:
        headers["Authorization"] = "Bearer " + tokens[role]
    data = None
    if body is not None:
        data = json.dumps(body).encode()
        headers["Content-Type"] = "application/json"
    message = Request(base_url + path, data=data, headers=headers, method=method)
    try:
        response = urlopen(message, timeout=10)
    except HTTPError as error:
        response = error
    with response:
        status = response.status
        raw = response.read()
        result = json.loads(raw) if raw else None
        assert status == expected, (method, path, status, expected)
        if status >= 400:
            assert response.headers.get_content_type() == "application/problem+json"
            assert result["traceId"] == response.headers["X-Trace-Id"]
        steps.append({"method": method, "path": path, "status": status})
        print(f"{method} {path} -> {status}")
        return result


def snapshot(tasks):
    return [{key: value for key, value in task.items() if key != "priority"} for task in tasks]


request("GET", "/api/health", 200)
request("GET", "/api/tasks", 401)
identity = request("GET", "/api/me", 200, "Manager")
assert "Manager" in identity["roles"]
before = snapshot(request("GET", "/api/tasks", 200, "Manager"))
task_id = None
try:
    year = datetime.now(timezone.utc).year
    created = request("POST", "/api/tasks", 201, "User", {
        "title": "Zadanie do pokazu",
        "projectId": 1,
        "dueDate": f"{year}-12-25T12:00:00Z"
    })
    task_id = created["id"]
    path = f"/api/tasks/{task_id}"
    request("GET", path, 200, "User")
    updated = request("PUT", path, 200, "Manager", {
        "title": "Zadanie po zmianie",
        "projectId": 1,
        "status": "InProgress",
        "dueDate": f"{year}-12-25T12:00:00Z"
    })
    assert updated["title"] == "Zadanie po zmianie"
    request("DELETE", path, 403, "User")
    deadline = request("GET", path + "/deadline-info", 200, "Manager")
    assert deadline["isHoliday"] is True
    assert deadline["source"] == "Stub", "Uruchom wariant demo z kalendarzem Stub."
    request("PATCH", path + "/status", 200, "Manager", {"status": "Done"})
    problem = request("PATCH", path + "/status", 409, "Manager", {"status": "Todo"})
    assert problem["errorCode"] == "TASK_ALREADY_COMPLETED"
    request("POST", path + "/reopen", 200, "Manager")
    request("DELETE", path, 204, "Manager")
    task_id = None
    request("GET", path, 404, "User")
finally:
    if task_id is not None:
        request("DELETE", f"/api/tasks/{task_id}", 204, "Manager")

after = snapshot(request("GET", "/api/tasks", 200, "Manager"))
assert before == after, "Dane sprzed pokazu zmieniły się. Sprawdź równoległe operacje."
folder = root / ".local/temat-12"
folder.mkdir(parents=True, exist_ok=True)
(folder / "demo-wynik.json").write_text(json.dumps(steps, ensure_ascii=False, indent=2) + "\n")
print(f"Pokaz zakończony: {len(steps)} odpowiedzi zgodnych z oczekiwaniem. Własne zadanie usunięto.")
