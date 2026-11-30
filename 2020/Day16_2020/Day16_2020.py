import re
from math import prod
from pathlib import Path

raw_rules, raw_mine, raw_nearby = Path("Day16_2020.txt").read_text().replace("\r\n", "\n").strip().split("\n\n")

rules: dict[str, list[tuple[int, int]]] = {}
for line in raw_rules.splitlines():
    name, rest = line.split(": ")
    ranges = [(int(a), int(b)) for a, b in re.findall(r"(\d+)-(\d+)", rest)]
    rules[name] = ranges

def fits_any_rule(v: int) -> bool:
    return any(lo <= v <= hi for ranges in rules.values() for lo, hi in ranges)

def fits_rule(v: int, ranges: list[tuple[int, int]]) -> bool:
    return any(lo <= v <= hi for lo, hi in ranges)

my_ticket = [int(x) for x in raw_mine.splitlines()[1].split(",")]
nearby = [[int(x) for x in line.split(",")] for line in raw_nearby.splitlines()[1:]]

p1 = sum(v for ticket in nearby for v in ticket if not fits_any_rule(v))
valid_tickets = [t for t in nearby if all(fits_any_rule(v) for v in t)]

n_fields = len(my_ticket)
candidates: list[set[str]] = []
for col in range(n_fields):
    col_vals = [t[col] for t in valid_tickets]
    valid_names = {name for name, rngs in rules.items() if all(fits_rule(v, rngs) for v in col_vals)}
    candidates.append(valid_names)

assigned: dict[int, str] = {}
while len(assigned) < n_fields:
    for col, opts in enumerate(candidates):
        if col not in assigned and len(opts) == 1:
            chosen = next(iter(opts))
            assigned[col] = chosen
            for s in candidates:
                s.discard(chosen)

p2 = prod(my_ticket[col] for col, name in assigned.items() if name.startswith("departure"))

print("Parte 1:", p1)
print("Parte 2:", p2)