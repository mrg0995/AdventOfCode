from pathlib import Path

raw = Path("Day06_2021.txt").read_text(encoding="utf-8").strip()
initial = [int(x) for x in raw.split(",") if x.strip()]

def simulate_days(days: int) -> int:
    counts = [0] * 9
    for timer in initial:
        counts[timer] += 1
    for _ in range(days):
        spawning = counts[0]
        for age in range(8):
            counts[age] = counts[age + 1]
        counts[6] += spawning
        counts[8] = spawning
    return sum(counts)

print(f"Day 6 - Part 1: {simulate_days(80)}")
print(f"Day 6 - Part 2: {simulate_days(256)}")