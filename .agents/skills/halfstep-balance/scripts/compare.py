"""Show per-strategy changes between two Halfstep duel-harness reports."""
import argparse
import json
from pathlib import Path


def read(path):
    text = path.read_text(encoding="utf-8-sig").strip()
    if text.startswith('"'):
        text = json.loads(text)
    lines = text.splitlines()
    header = next((i for i, line in enumerate(lines) if line.startswith("strategy | ")), None)
    if header is None:
        raise ValueError(f"{path} lacks the duel-harness table")
    columns = lines[header].split(" | ")
    rows = {}
    for line in lines[header + 1:]:
        name, *values = line.split(" | ")
        if name in rows or len(values) != len(columns) - 1:
            raise ValueError(f"{path} has a duplicate or incomplete row: {line}")
        rows[name] = values
    if not rows or len(columns) != 6 or columns[1] not in ("wins/50", "match wins/50"):
        raise ValueError(f"{path} has no data or an unknown report format")
    return lines[:header], columns, rows


def compare(before, after):
    config, columns, old = read(before)
    other, labels, new = read(after)
    if columns != labels or old.keys() != new.keys():
        raise ValueError("Different modes or strategies. Run the same suite on both sides.")
    if config != other:
        print("Check settings before interpreting changes.")
        print("Before", *config, sep="\n")
        print("After", *other, sep="\n")
    for title, rows in (("Before", old), ("After", new)):
        print(f"{title} unfinished: {sum(int(row[1]) for row in rows.values())}/{50 * len(rows)}")
    changes = [name for name in old if old[name] != new[name]]
    print(f"{len(changes)}/{len(old)} strategies changed")
    for name in sorted(changes, key=lambda n: abs(int(new[n][0]) - int(old[n][0])), reverse=True):
        print(name)
        for label, a, b in zip(columns[1:], old[name], new[name], strict=True):
            if a != b:
                print(f"  {label}: {a} -> {b}")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("baseline", type=Path)
    parser.add_argument("candidate", type=Path)
    args = parser.parse_args()
    try:
        compare(args.baseline, args.candidate)
    except (ValueError, OSError) as exc:
        parser.error(str(exc))

