from pathlib import Path

input_path = Path("Day04_2023.txt")
lines = [l for l in input_path.read_text(encoding="utf-8").splitlines() if l.strip()]

def get_matches(data: list[str]) -> list[int]:
    matches = []
    for line in data:
        _, nums = line.split(":", 1)
        win_str, mine_str = nums.split("|", 1)
        win_set = {int(x) for x in win_str.split()}
        mine_set = {int(x) for x in mine_str.split()}
        matches.append(len(win_set & mine_set))
    return matches

def part1(matches: list[int]) -> int:
    return sum(1 << (m - 1) for m in matches if m > 0)

def part2(matches: list[int]) -> int:
    counts = [1] * len(matches)
    for i, m in enumerate(matches):
        for j in range(i + 1, min(len(matches), i + 1 + m)):
            counts[j] += counts[i]
    return sum(counts)

matches = get_matches(lines)
print("Part 1:", part1(matches))
print("Part 2:", part2(matches))