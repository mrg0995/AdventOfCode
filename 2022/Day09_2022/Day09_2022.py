from pathlib import Path

DIRS = {"U": (0, 1), "D": (0, -1), "L": (-1, 0), "R": (1, 0)}

def sign(x: int) -> int:
    return (x > 0) - (x < 0)

def simulate(moves: list[tuple[str, int]], length: int) -> int:
    rope = [(0, 0) for _ in range(length)]
    visited = {rope[-1]}

    for d, steps in moves:
        dx, dy = DIRS[d]
        for _ in range(steps):
            hx, hy = rope[0]
            rope[0] = (hx + dx, hy + dy)

            for i in range(1, length):
                px, py = rope[i - 1]
                tx, ty = rope[i]
                ox, oy = px - tx, py - ty
                if abs(ox) > 1 or abs(oy) > 1:
                    tx += sign(ox)
                    ty += sign(oy)
                rope[i] = (tx, ty)

            visited.add(rope[-1])

    return len(visited)

def solve(data: str) -> tuple[int, int]:
    moves = []
    for line in data.splitlines():
        if line.strip():
            d, n = line.split()
            moves.append((d, int(n)))
    return simulate(moves, 2), simulate(moves, 10)

if __name__ == "__main__":
    raw = Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2022\input2022\Day09_2022.txt").read_text(encoding="utf-8")
    p1, p2 = solve(raw)
    print(f"Part 1: {p1} | Part 2: {p2}")