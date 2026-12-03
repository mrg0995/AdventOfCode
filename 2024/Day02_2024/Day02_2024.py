INPUT_FILE = "Day02_2024.txt"

def is_safe(levels: list[int]) -> bool:
    diffs = [levels[i] - levels[i - 1] for i in range(1, len(levels))]
    all_inc = all(1 <= d <= 3 for d in diffs)
    all_dec = all(-3 <= d <= -1 for d in diffs)
    return all_inc or all_dec

def is_safe_dampened(levels: list[int]) -> bool:
    if is_safe(levels):
        return True
    return any(is_safe(levels[:i] + levels[i + 1 :]) for i in range(len(levels)))

with open(INPUT_FILE, "r", encoding="utf-8") as f:
    reports = [
        list(map(int, line.split())) for line in f if line.strip()
    ]

part1 = sum(1 for r in reports if is_safe(r))
part2 = sum(1 for r in reports if is_safe_dampened(r))

print("Part 1:", part1)
print("Part 2:", part2)