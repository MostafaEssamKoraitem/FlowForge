import json
from urllib.request import urlopen

def get(route):
    with urlopen("http://localhost:5203" + route, timeout=5) as response:
        return json.load(response)

assert get("/health/live")["status"] == "live"
assert get("/api/v1/demo")["results"] == ['10000.00 SAR → Purchasing', '10000.01 SAR → Finance']
print("FlowForge smoke checks passed")
