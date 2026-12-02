from pathlib import Path

def find_marker(stream: str, length: int) -> int:
    for i in range(length, len(stream) + 1):
        if len(set(stream[i - length : i])) == length:
            return i
    return -1

def solve(data: str) -> tuple[int, int]:
    stream = data.strip()
    return find_marker(stream, 4), find_marker(stream, 14)

if __name__ == "__main__":
    raw = Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2022\input2022\Day06_2022.txt").read_text(encoding="utf-8")
    p1, p2 = solve(raw)
    print(f"Part 1: {p1} | Part 2: {p2}")