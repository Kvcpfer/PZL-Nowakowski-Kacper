import json
import sys
import time
from urllib.error import HTTPError, URLError
from urllib.request import urlopen

base_url = sys.argv[1] if len(sys.argv) > 1 else "http://127.0.0.1:5184"

for attempt in range(30):
    try:
        with urlopen(base_url + "/api/health", timeout=2) as response:
            data = json.load(response)
            assert response.status == 200
            assert data == {"application": "TaskFlow", "status": "ok"}
        break
    except (URLError, TimeoutError, ConnectionError):
        if attempt == 29:
            raise SystemExit("API nie wystartowało. Sprawdź docker compose logs api.")
        time.sleep(1)

for path, expected in [("/api/tasks", 401), ("/swagger/index.html", 404), ("/openapi/v1.json", 404)]:
    try:
        with urlopen(base_url + path, timeout=5) as response:
            raise SystemExit(f"Nieoczekiwany sukces dla {path}: {response.status}")
    except HTTPError as error:
        assert error.code == expected, (path, error.code, expected)
        assert error.headers.get_content_type() == "application/problem+json"
        problem = json.load(error)
        assert problem["status"] == expected
        assert problem["traceId"] == error.headers["X-Trace-Id"]

print("Kontener: health 200, chronione API 401, dokumentacja w Production 404. Poprawne 4/4.")
