import argparse
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
import json
import time

scenarios = ("ok", "not-found", "rate-limit", "server-error", "unavailable", "timeout",
             "slow-body", "invalid-json", "invalid-data", "empty", "null", "redirect")


class CalendarHandler(BaseHTTPRequestHandler):
    def do_GET(self):
        parts = self.path.strip("/").split("/")
        if len(parts) != 3 or parts[0] != "holidays" or not parts[1].isdigit():
            self.send_error(404)
            return
        year, country = int(parts[1]), parts[2]
        if year < 1 or year > 9999 or country != "PL":
            self.send_error(404)
            return
        scenario = self.server.scenario
        self.server.calls.append((self.path, self.headers.get("Authorization")))
        status = {"not-found": 404, "rate-limit": 429, "server-error": 500,
                  "unavailable": 503, "redirect": 302}.get(scenario, 200)
        data = [
            {"holiday_date": f"{year:04d}-01-01", "holiday_name": "Nowy Rok - dane testowe", "country_code": country},
            {"holiday_date": f"{year:04d}-12-25", "holiday_name": "Boże Narodzenie - dane testowe", "country_code": country}
        ]
        if scenario == "empty":
            data = []
        if scenario == "null":
            data = None
        if scenario == "invalid-data":
            data[0]["holiday_date"] = "zla-data"
        body = b"{" if scenario == "invalid-json" else json.dumps(data).encode()
        if status != 200:
            body = b'{"error":"SZCZEGOLY_DOSTAWCY_NIE_DLA_KLIENTA"}'
        try:
            if scenario == "timeout":
                time.sleep(8)
            self.send_response(status)
            self.send_header("Content-Type", "application/json")
            self.send_header("Content-Length", str(len(body)))
            if status == 429:
                self.send_header("Retry-After", "30")
            if status == 302:
                self.send_header("Location", "/holidays/2026/PL")
            self.end_headers()
            if scenario == "slow-body":
                self.wfile.flush()
                time.sleep(8)
            self.wfile.write(body)
        except (BrokenPipeError, ConnectionResetError):
            pass

    def log_message(self, format, *args):
        pass


def create_server(port=5190, scenario="ok"):
    server = ThreadingHTTPServer(("127.0.0.1", port), CalendarHandler)
    server.scenario = scenario
    server.calls = []
    return server


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description="Testowy kalendarz z dwoma świętami. Bez prywatnych danych.")
    parser.add_argument("--scenario", choices=scenarios, default="ok")
    parser.add_argument("--port", type=int, default=5190)
    args = parser.parse_args()
    server = create_server(args.port, args.scenario)
    print(f"Kalendarz testowy: http://127.0.0.1:{args.port}/, scenariusz: {args.scenario}", flush=True)
    try:
        server.serve_forever()
    except KeyboardInterrupt:
        pass
    finally:
        server.server_close()
