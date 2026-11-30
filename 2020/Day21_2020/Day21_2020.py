from collections import Counter
from pathlib import Path

lines = [l for l in Path("Day21_2020.txt").read_text().splitlines() if l]
possible: dict[str, set[str]] = {}
ing_counts: Counter[str] = Counter()

for line in lines:
    left, right = line.rstrip(")").split(" (contains ")
    ings = set(left.split())
    allergens = right.split(", ")
    ing_counts.update(ings)
    for a in allergens:
        if a not in possible:
            possible[a] = set(ings)
        else:
            possible[a] &= ings

mapped: dict[str, str] = {}
while len(mapped) < len(possible):
    for a, candidates in possible.items():
        rem = candidates - set(mapped.values())
        if len(rem) == 1:
            mapped[a] = next(iter(rem))

dangerous = set(mapped.values())
p1 = sum(cnt for ing, cnt in ing_counts.items() if ing not in dangerous)
p2 = ",".join(mapped[a] for a in sorted(mapped))

print("Parte 1:", p1)
print("Parte 2:", p2)