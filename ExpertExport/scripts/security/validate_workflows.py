#!/usr/bin/env python3
"""Validate all GitHub workflow YAML files with PyYAML."""

from __future__ import annotations

import sys
from pathlib import Path

import yaml

ROOT = Path(__file__).resolve().parents[2]
WORKFLOWS = ROOT / ".github" / "workflows"


def main() -> int:
    failures: list[str] = []
    files = sorted(WORKFLOWS.glob("*.yml")) + sorted(WORKFLOWS.glob("*.yaml"))
    if not files:
        print("ERROR: no workflow files found")
        return 1

    for path in files:
        try:
            with path.open("r", encoding="utf-8") as handle:
                document = yaml.safe_load(handle)
            if not isinstance(document, dict):
                failures.append(f"{path.name}: root must be a mapping")
                continue
            if "jobs" not in document or not isinstance(document["jobs"], dict):
                failures.append(f"{path.name}: jobs mapping is missing")
                continue
            print(f"WORKFLOW_OK {path.name}")
        except Exception as exc:
            failures.append(f"{path.name}: {exc}")

    if failures:
        print("RESULT: ERROR")
        for failure in failures:
            print(f"ERROR: {failure}")
        return 1

    print("RESULT: PASS")
    return 0


if __name__ == "__main__":
    sys.exit(main())
