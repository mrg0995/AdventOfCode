from functools import lru_cache

INPUT_FILE = "Day19_2024.txt"

with open(INPUT_FILE, "r", encoding="utf-8") as f:
    raw = f.read().replace("\r\n", "\n").strip()

patterns_part, designs_part = raw.split("\n\n")
patterns = tuple(p.strip() for p in patterns_part.split(",") if p.strip())
designs = [line.strip() for line in designs_part.splitlines() if line.strip()]
max_len = max((len(p) for p in patterns), default=0)

@lru_cache(maxsize=None)
def count_ways(design: str) -> int:
    if not design:
        return 1
    total = 0
    limit = min(len(design), max_len)
    for length in range(1, limit + 1):
        prefix = design[:length]
        if prefix in patterns:
            total += count_ways(design[length:])
    return total

ways_per_design = [count_ways(d) for d in designs]
part1 = sum(1 for w in ways_per_design if w > 0)
part2 = sum(ways_per_design)

print("Part 1:", part1)
print("Part 2:", part2)