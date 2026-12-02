from pathlib import Path

def solve(data: str) -> tuple[int, int]:
    part1 = 0
    part2 = 0
    for line in data.splitlines():
        if not line.strip():
            continue
        left, right = line.split(",")
        a1, a2 = map(int, left.split("-"))
        b1, b2 = map(int, right.split("-"))

        if (a1 <= b1 and a2 >= b2) or (b1 <= a1 and b2 >= a2):
            part1 += 1
        if max(a1, b1) <= min(a2, b2):
            part2 += 1
    return part1, part2

if __name__ == "__main__":
    raw = Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2022\input2022\Day04_2022.txt").read_text(encoding="utf-8")
    p1, p2 = solve(raw)
    print(f"Part 1: {p1} | Part 2: {p2}")