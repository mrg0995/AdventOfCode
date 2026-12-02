from collections import deque
from math import gcd
from pathlib import Path

def lcm(a: int, b: int) -> int:
    return a * b // gcd(a, b)

def solve(data: str) -> tuple[int, int]:
    lines = [ln.rstrip("\r\n") for ln in data.splitlines() if ln.strip()]
    h = len(lines) - 2
    w = len(lines[0]) - 2
    period = lcm(h, w)

    blizzards: list[tuple[int, int, str]] = []
    for r in range(1, h + 1):
        for c in range(1, w + 1):
            ch = lines[r][c]
            if ch in ("^", "v", "<", ">"):
                blizzards.append((r - 1, c - 1, ch))

    blocked_at: list[set[tuple[int, int]]] = []
    for t in range(period):
        s: set[tuple[int, int]] = set()
        for br, bc, d in blizzards:
            if d == "^":
                s.add(((br - t) % h, bc))
            elif d == "v":
                s.add(((br + t) % h, bc))
            elif d == "<":
                s.add((br, (bc - t) % w))
            elif d == ">":
                s.add((br, (bc + t) % w))
        blocked_at.append(s)

    start = (-1, 0)
    goal = (h, w - 1)

    def bfs(src: tuple[int, int], dst: tuple[int, int], start_t: int) -> int:
        visited = {(start_t % period, src)}
        q = deque([(start_t, src)])
        while q:
            t, (r, c) = q.popleft()
            if (r, c) == dst:
                return t
            nt = t + 1
            blocked = blocked_at[nt % period]
            for dr, dc in ((0, 0), (-1, 0), (1, 0), (0, -1), (0, 1)):
                nr, nc = r + dr, c + dc
                if (nr, nc) == src or (nr, nc) == dst:
                    pass
                elif not (0 <= nr < h and 0 <= nc < w):
                    continue
                elif (nr, nc) in blocked:
                    continue
                state = (nt % period, (nr, nc))
                if state not in visited:
                    visited.add(state)
                    q.append((nt, (nr, nc)))
        return -1

    leg1 = bfs(start, goal, 0)
    leg2 = bfs(goal, start, leg1)
    leg3 = bfs(start, goal, leg2)
    return leg1, leg3

if __name__ == "__main__":
    raw = Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2022\input2022\Day24_2022.txt").read_text(encoding="utf-8")
    p1, p2 = solve(raw)
    print(f"Part 1: {p1} | Part 2: {p2}")