from collections import Counter
from pathlib import Path

lines = []
for raw in Path("Day05_2021.txt").read_text(encoding="utf-8").splitlines():
    if not raw.strip():
        continue
    p1, p2 = raw.split(" -> ")
    x1, y1 = map(int, p1.split(","))
    x2, y2 = map(int, p2.split(","))
    lines.append((x1, y1, x2, y2))

def step(a: int, b: int) -> int:
    return 0 if a == b else (1 if b > a else -1)

def count_overlaps(include_diagonals: bool) -> int:
    grid: Counter[tuple[int, int]] = Counter()
    for x1, y1, x2, y2 in lines:
        dx, dy = step(x1, x2), step(y1, y2)
        if not include_diagonals and dx != 0 and dy != 0:
            continue
        steps = max(abs(x2 - x1), abs(y2 - y1))
        for i in range(steps + 1):
            grid[(x1 + i * dx, y1 + i * dy)] += 1
    return sum(1 for v in grid.values() if v >= 2)

print(f"Day 5 - Part 1: {count_overlaps(include_diagonals=False)}")
print(f"Day 5 - Part 2: {count_overlaps(include_diagonals=True)}")