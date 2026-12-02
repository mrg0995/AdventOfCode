from pathlib import Path

def priority(item: str) -> int:
    if "a" <= item <= "z":
        return ord(item) - ord("a") + 1
    return ord(item) - ord("A") + 27

def solve(data: str) -> tuple[int, int]:
    lines = [line.strip() for line in data.splitlines() if line.strip()]
    part1 = 0
    for line in lines:
        mid = len(line) // 2
        common = (set(line[:mid]) & set(line[mid:])).pop()
        part1 += priority(common)

    part2 = 0
    for i in range(0, len(lines), 3):
        badge = (set(lines[i]) & set(lines[i + 1]) & set(lines[i + 2])).pop()
        part2 += priority(badge)

    return part1, part2

if __name__ == "__main__":
    raw = Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2022\input2022\Day03_2022.txt").read_text(encoding="utf-8")
    p1, p2 = solve(raw)
    print(f"Part 1: {p1} | Part 2: {p2}")