from collections import Counter
import json
from pathlib import Path
import threading
import time
from urllib.error import HTTPError
from urllib.request import Request, urlopen
from mock_calendar import create_server

repo = Path(__file__).resolve().parents[2]
tokens = json.loads((repo / ".local/tokens.json").read_text())
counts = Counter()
base = "http://127.0.0.1:5182"


def call(method, path, expected, data=None, profile="Manager"):
    headers = {"Content-Type": "application/json"}
    if profile:
        headers["Authorization"] = "Bearer " + tokens[profile]
    request = Request(base + path, method=method, headers=headers,
                      data=None if data is None else json.dumps(data).encode())
    try:
        response = urlopen(request, timeout=10)
    except HTTPError as error:
        response = error
    body = response.read()
    assert response.status == expected, (method, path, response.status, expected)
    counts[expected] += 1
    result = json.loads(body) if body else None
    if expected >= 400:
        assert response.headers.get_content_type() == "application/problem+json"
        assert result["status"] == expected
        assert result["traceId"] == response.headers["X-Trace-Id"]
        assert "SZCZEGOLY_DOSTAWCY_NIE_DLA_KLIENTA" not in body.decode()
        assert all(token not in body.decode() for token in tokens.values())
    return result


def main():
    server = create_server()
    thread = threading.Thread(target=server.serve_forever, daemon=True)
    thread.start()
    created = []
    try:
        initial = call("GET", "/api/tasks", 200)
        path = "/api/tasks/2147483647/deadline-info"
        assert call("GET", path, 401, profile=None)["errorCode"] == "UNAUTHORIZED"
        assert call("GET", path, 404)["errorCode"] == "TASK_NOT_FOUND"
        assert not server.calls
        for date, expected_holiday in [(None, None), ("2026-01-01T10:00:00Z", True), ("2026-02-02T10:00:00Z", False)]:
            task = call("POST", "/api/tasks", 201, {"title": "Test kalendarza", "projectId": 1, "dueDate": date})
            created.append(task["id"])
            count = len(server.calls)
            info = call("GET", f"/api/tasks/{task['id']}/deadline-info", 200, profile="User")
            assert info["source"] == "Http", "Test wymaga klienta HTTP, wyłącz UseStub."
            assert info["isHoliday"] == expected_holiday
            assert info["status"] == ("NoDueDate" if date is None else "Checked")
            assert len(server.calls) == count + (0 if date is None else 1)
            assert info["holidayName"] is not None if expected_holiday else info["holidayName"] is None
        path = f"/api/tasks/{created[1]}/deadline-info"
        for scenario, status, code in [
            ("not-found", 404, "CALENDAR_NOT_FOUND"),
            ("rate-limit", 503, "CALENDAR_RATE_LIMITED"),
            ("server-error", 503, "CALENDAR_UNAVAILABLE"),
            ("unavailable", 503, "CALENDAR_UNAVAILABLE"),
            ("invalid-json", 502, "CALENDAR_INVALID_RESPONSE"),
            ("invalid-data", 502, "CALENDAR_INVALID_RESPONSE"),
            ("null", 502, "CALENDAR_INVALID_RESPONSE"),
            ("redirect", 502, "CALENDAR_INVALID_RESPONSE"),
            ("timeout", 504, "CALENDAR_TIMEOUT"),
            ("slow-body", 504, "CALENDAR_TIMEOUT")
        ]:
            server.scenario = scenario
            before = len(server.calls)
            start = time.monotonic()
            result = call("GET", path, status)
            assert result["errorCode"] == code
            assert len(server.calls) == before + 1, "Klient nie powinien automatycznie ponawiać żądania."
            if status == 504:
                assert time.monotonic() - start < 7, "Timeout powinien przerwać oczekiwanie przed 8 sekundami."
            assert call("GET", "/api/tasks/" + str(created[1]), 200)["dueDate"] == "2026-01-01T10:00:00Z"
            print("OK -", scenario, status)
        server.scenario = "empty"
        assert call("GET", path, 200)["isHoliday"] is False
        assert all(auth is None for _, auth in server.calls), "JWT nie może trafiać do kalendarza."
        server.shutdown()
        server.server_close()
        assert call("GET", path, 503)["errorCode"] == "CALENDAR_UNAVAILABLE"
    finally:
        server.shutdown()
        server.server_close()
        for task_id in created:
            call("DELETE", f"/api/tasks/{task_id}", 204)
    assert call("GET", "/api/tasks", 200) == initial
    print("OK - niedostępna usługa, zachowane zadania i brak JWT w żądaniach zewnętrznych")
    print("Wynik:", sum(counts.values()), "odpowiedzi HTTP", dict(sorted(counts.items())))


if __name__ == "__main__":
    main()
