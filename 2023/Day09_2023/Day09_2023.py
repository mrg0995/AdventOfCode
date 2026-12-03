from pathlib import Path

input_path = Path("Day09_2023.txt")
lines = [l for l in input_path.read_text(encoding="utf-8").splitlines() if l.strip()]

histories = [[int(x) for x in line.split()] for line in lines]

def extrapolate(seq: list[int], backwards: bool = False) -> int:
    rows = [list(seq)]
    while any(v != 0 for v in rows[-1]):
        prev = rows[-1]
        rows.append([prev[i + 1] - prev[i] for i in range(len(prev) - 1)])

    if not backwards:
        val = 0
        for r in reversed(rows):
            val = r[-1] + val
        return val
    else:
        val = 0
        for r in reversed(rows):
            val = r[0] - val
        return val

part1 = sum(extrapolate(h, backwards=False) for h in histories)
part2 = sum(extrapolate(h, backwards=True) for h in histories)

print("Part 1:", part1)
print("Part 2:", part2)