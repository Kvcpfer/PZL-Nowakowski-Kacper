import json
from collections import Counter
from pathlib import Path
from urllib.error import HTTPError, URLError
from urllib.request import Request, urlopen

repo = Path(__file__).resolve().parents[2]
base = "http://127.0.0.1:5182"
tokens = json.loads((repo / ".local/tokens.json").read_text())
counts = Counter()
trace_ids = set()


def call(method, path, expected, data=None, raw=None, profile="Manager",
         content_type="application/json", accept="application/json"):
    headers = {"Content-Type": content_type, "Accept": accept}
    if profile is not None:
        headers["Authorization"] = "Bearer " + tokens[profile]
    body = raw if raw is not None else (None if data is None else json.dumps(data).encode())
    request = Request(base + path, method=method, headers=headers, data=body)
    try:
        response = urlopen(request, timeout=10)
    except HTTPError as error:
        response = error
    content = response.read()
    assert response.status == expected, (method, path, response.status, expected)
    counts[expected] += 1
    result = json.loads(content) if content else None

    if expected >= 400:
        assert response.headers.get_content_type() == "application/problem+json"
        assert {"type", "title", "status", "detail", "instance", "errorCode", "traceId"} <= result.keys()
        assert result["status"] == expected
        assert result["instance"] == path.split("?")[0]
        assert result["traceId"] == response.headers["X-Trace-Id"]
        assert result["traceId"] not in trace_ids
        trace_ids.add(result["traceId"])
        assert result["type"] == "urn:taskflow:error:" + result["errorCode"]
        for forbidden in ("stackTrace", "exception", "Authorization", *tokens.values()):
            assert forbidden not in content.decode()
    return result, response.headers


def problem(method, path, expected, code, **kwargs):
    result, headers = call(method, path, expected, **kwargs)
    assert result["errorCode"] == code, (method, path, result["errorCode"], code)
    return result, headers


def main():
    initial, _ = call("GET", "/api/tasks", 200)
    call("GET", "/api/health", 200, profile=None)
    _, headers = problem("GET", "/api/tasks", 401, "UNAUTHORIZED", profile=None)
    assert headers["WWW-Authenticate"] == "Bearer"
    problem("DELETE", "/api/tasks/2147483647", 403, "FORBIDDEN", profile="User")
    for prefix in ("/api/tasks", "/tasks", "/api/controller/tasks"):
        problem("GET", prefix + "/2147483647", 404, "TASK_NOT_FOUND")
    problem("GET", "/api/tasks?projectId=0", 400, "INVALID_PROJECT_ID")
    problem("GET", "/api/tasks?status=99", 400, "INVALID_TASK_STATUS")
    problem("GET", "/api/tasks?status=Unknown", 400, "INVALID_REQUEST")
    problem("GET", "/api/tasks?orderByDueDate=wrong", 400, "INVALID_REQUEST")
    problem("GET", "/api/controller/tasks?projectId=0", 400, "INVALID_REQUEST")
    problem("GET", "/api/controller/tasks?status=Unknown", 400, "INVALID_REQUEST")
    for body in (b"", b"{", b"{}"):
        problem("POST", "/api/tasks", 400, "INVALID_REQUEST", raw=body)
    problem("POST", "/api/tasks", 415, "UNSUPPORTED_MEDIA_TYPE",
            raw=b"text", content_type="text/plain")
    problem("POST", "/api/tasks", 400, "INVALID_TASK_DATA",
            data={"title": " ", "projectId": 1})
    problem("POST", "/api/tasks", 404, "PROJECT_NOT_FOUND",
            data={"title": "Test", "projectId": 2147483647})
    problem("GET", "/api/adres-ktorego-nie-ma", 404, "ENDPOINT_NOT_FOUND", profile=None)
    problem("POST", "/api/health", 405, "METHOD_NOT_ALLOWED", profile=None)

    task, _ = call("POST", "/api/tasks", 201, data={"title": "Test błędów", "projectId": 1})
    path = "/api/tasks/" + str(task["id"])
    try:
        problem("POST", path + "/reopen", 409, "TASK_NOT_COMPLETED")
        changed, _ = call("PATCH", path + "/status", 200, data={"status": "Done"})
        assert changed["status"] == "Done"
        problem("PATCH", path + "/status", 409, "TASK_ALREADY_COMPLETED", data={"status": "Todo"})
        problem("PUT", path, 409, "TASK_ALREADY_COMPLETED",
                data={"title": "Nie zapisywać", "projectId": 1, "status": "Todo"})
        unchanged, _ = call("GET", path, 200)
        assert unchanged == changed
        reopened, _ = call("POST", path + "/reopen", 200)
        assert reopened["status"] == "Todo"

        problem("GET", "/api/diagnostics/error", 401, "UNAUTHORIZED", profile=None)
        problem("GET", "/api/diagnostics/error", 403, "FORBIDDEN", profile="User")
        for accept in ("application/json", "text/html"):
            result, _ = problem("GET", "/api/diagnostics/error", 500, "INTERNAL_ERROR",
                                profile="Admin", accept=accept)
            assert "Kontrolowany wyjątek" not in result["detail"]
            (repo / ".local/problem-500.json").write_text(
                json.dumps(result, ensure_ascii=False, indent=2) + "\n")
    finally:
        call("DELETE", path, 204)

    final, _ = call("GET", "/api/tasks", 200)
    assert final == initial
    print("OK -", sum(counts.values()), "odpowiedzi HTTP, statusy:", dict(sorted(counts.items())))
    print("OK - format Problem Details, errorCode, traceId i brak zmiany istniejących zadań")
    print("Przykład 500 zapisano w .local/problem-500.json. Ten katalog nie trafia do Git.")


if __name__ == "__main__":
    try:
        main()
    except URLError:
        raise SystemExit("Uruchom API na porcie 5182 z --ErrorDemo=true.") from None
