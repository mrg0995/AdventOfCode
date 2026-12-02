from pathlib import Path

def solve(data: str) -> tuple[int, int]:
    totals = [
        sum(int(line) for line in block.splitlines() if line.strip())
        for block in data.strip().split("\n\n")
    ]
    totals.sort(reverse=True)
    return totals[0], sum(totals[:3])

if __name__ == "__main__":
    raw = Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2022\input2022\Day01_2022.txt").read_text(encoding="utf-8")
    p1, p2 = solve(raw)
    print(f"Part 1: {p1} | Part 2: {p2}")