from pathlib import Path

lines = Path("Day01_2021.txt").read_text(encoding="utf-8").splitlines()
depths = [int(x.strip()) for x in lines if x.strip()]

part1 = sum(1 for a, b in zip(depths, depths[1:]) if b > a)

windows = [sum(depths[i : i + 3]) for i in range(len(depths) - 2)]
part2 = sum(1 for a, b in zip(windows, windows[1:]) if b > a)

print(f"Day 1 - Part 1: {part1}")
print(f"Day 1 - Part 2: {part2}")