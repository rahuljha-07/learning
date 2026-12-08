"""Build an original catalog expansion for review without overwriting an existing file."""

import argparse
import json
from pathlib import Path
import random
import re

from tools.levels import PATH, canonical_with_color_relabeling, require, solve, solved, verify_catalog


def build_expansion(base, count, color_count, seed, minimum_pours, maximum_pours,
                    max_attempts, max_states=20000):
    verify_catalog(base)
    require(count > 0, "Expansion count must be positive")
    require(3 <= color_count <= 6, "Use three to six colors")
    require(1 <= minimum_pours <= maximum_pours, "Invalid minimum-pour range")
    require(max_attempts >= count and max_states >= 1, "Invalid generation budget")

    existing = base["levels"]
    known = set()
    used_indices = []
    version = base["version"]
    prefix = f"v{version}-"
    for level in existing:
        state = tuple(tuple(tube["colors"]) for tube in level["tubes"])
        colors = sorted({color for tube in state for color in tube})
        if len(colors) == color_count:
            known.add(canonical_with_color_relabeling(state, colors))
        number = re.fullmatch(re.escape(prefix) + r"([0-9]+)", level["id"])
        if number:
            used_indices.append(int(number.group(1)))

    random_source = random.Random(seed)
    colors = list(range(1, color_count + 1))
    new_levels = []
    for _ in range(max_attempts):
        units = [color for color in colors for _ in range(4)]
        random_source.shuffle(units)
        state = tuple(tuple(units[offset:offset + 4]) for offset in range(0, len(units), 4)) + ((), ())
        key = canonical_with_color_relabeling(state, colors)
        if key in known or solved(state, 4):
            continue
        known.add(key)

        path = solve(state, 4, limit=max_states)
        if path is None or not minimum_pours <= len(path) <= maximum_pours:
            continue
        new_levels.append({
            "capacity": 4,
            "tubes": [{"colors": list(tube)} for tube in state],
            "solution": [{"from": source, "to": destination} for source, destination in path],
            "minimum_pours": len(path),
        })
        if len(new_levels) == count:
            break

    if len(new_levels) != count:
        raise ValueError(f"Generation budget found {len(new_levels)} of {count} requested levels")

    start = max(used_indices, default=0) + 1
    new_levels.sort(key=lambda level: level["minimum_pours"])
    for number, level in enumerate(new_levels, start):
        level["id"] = f"{prefix}{number:04d}"

    batch = {
        "first_id": new_levels[0]["id"],
        "last_id": new_levels[-1]["id"],
        "color_count": color_count,
        "seed": seed,
        "minimum_pours": minimum_pours,
        "maximum_pours": maximum_pours,
        "max_attempts": max_attempts,
        "max_states": max_states,
    }
    expanded = {**base, "levels": existing + new_levels, "expansions": base.get("expansions", []) + [batch]}
    verify_catalog(expanded)
    return expanded


def append_file(source, output, **options):
    if output.resolve() == PATH.resolve() or output.exists():
        raise ValueError("Choose a new output path for the reviewed expansion")
    original = json.loads(source.read_text(encoding="utf-8"))
    expanded = build_expansion(original, **options)
    contents = json.dumps(expanded, indent=2) + "\n"
    with output.open("x", encoding="utf-8", newline="\n") as handle:
        handle.write(contents)
    return len(expanded["levels"])


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--source", type=Path, default=PATH)
    parser.add_argument("--output", type=Path, required=True)
    parser.add_argument("--count", type=int, required=True)
    parser.add_argument("--colors", dest="color_count", type=int, required=True)
    parser.add_argument("--seed", type=int, required=True)
    parser.add_argument("--min-pours", dest="minimum_pours", type=int, required=True)
    parser.add_argument("--max-pours", dest="maximum_pours", type=int, required=True)
    parser.add_argument("--max-attempts", type=int, default=2000)
    parser.add_argument("--max-states", type=int, default=20000)
    try:
        total = append_file(**vars(parser.parse_args()))
    except (ValueError, OSError) as error:
        parser.error(str(error))
    print(f"PASS: Generated and independently replayed an expanded catalog of {total} levels.")


if __name__ == "__main__":
    main()
