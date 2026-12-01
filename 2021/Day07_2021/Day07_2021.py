from pathlib import Path

raw = Path("Day07_2021.txt").read_text(encoding="utf-8").strip()
positions = [int(x) for x in raw.split(",") if x.strip()]

lo, hi = min(positions), max(positions)

part1 = min(
    sum(abs(p - target) for p in positions)
    for target in range(lo, hi + 1)
)

part2 = min(
    sum(
        abs(p - target) * (abs(p - target) + 1) // 2
        for p in positions
    )
    for target in range(lo, hi + 1)
)

print(f"Day 7 - Part 1: {part1}")
print(f"Day 7 - Part 2: {part2}")
