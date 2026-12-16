#!/usr/bin/env python3
"""Lightweight static validation for the WebXR page and its inline JavaScript."""
from html.parser import HTMLParser
from pathlib import Path
import subprocess
import tempfile

PAGE = Path("webxr/index.html")

class Scripts(HTMLParser):
    def __init__(self):
        super().__init__()
        self.inline = []
        self.ids = []
        self._script = False
        self._external = False
        self._parts = []

    def handle_starttag(self, tag, attrs):
        attrs = dict(attrs)
        if "id" in attrs:
            self.ids.append(attrs["id"])
        if tag == "script":
            self._script = True
            self._external = "src" in attrs
            self._parts = []

    def handle_data(self, data):
        if self._script and not self._external:
            self._parts.append(data)

    def handle_endtag(self, tag):
        if tag == "script" and self._script:
            if not self._external:
                self.inline.append("".join(self._parts))
            self._script = False
            self._external = False

page = PAGE.read_text(encoding="utf-8")
parser = Scripts()
parser.feed(page)
parser.close()

duplicates = sorted({item for item in parser.ids if parser.ids.count(item) > 1})
if duplicates:
    raise SystemExit("Duplicate HTML ids: " + ", ".join(duplicates))
if not parser.inline:
    raise SystemExit("No inline JavaScript found")

for index, script in enumerate(parser.inline):
    with tempfile.NamedTemporaryFile("w", suffix=".js", encoding="utf-8") as handle:
        handle.write(script)
        handle.flush()
        result = subprocess.run(["node", "--check", handle.name], text=True, capture_output=True)
        if result.returncode:
            raise SystemExit(f"Inline script {index + 1} failed node --check:\\n{result.stderr}")

required = ["playerRig", "leftHand", "rightHand", "lobby-ui", "winterHuntFound"]
missing = [item for item in required if item not in page]
if missing:
    raise SystemExit("Missing required WebXR elements/features: " + ", ".join(missing))

print(f"WebXR validation passed: {len(parser.inline)} inline script(s), {len(parser.ids)} unique id(s).")
