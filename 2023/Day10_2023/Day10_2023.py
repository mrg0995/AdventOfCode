from collections import deque
from pathlib import Path

input_path = Path("Day10_2023.txt")
grid = [l for l in input_path.read_text(encoding="utf-8").splitlines() if l.strip()]

rows, cols = len(grid), len(grid[0])

DIRS = {
    (-1, 0): {"|", "7", "F"},
    (1, 0): {"|", "L", "J"},
    (0, -1): {"-", "L", "F"},
    (0, 1): {"-", "J", "7"},
}

CAN_EXIT = {
    "|": {(-1, 0), (1, 0)},
    "-": {(0, -1), (0, 1)},
    "L": {(-1, 0), (0, 1)},
    "J": {(-1, 0), (0, -1)},
    "7": {(1, 0), (0, -1)},
    "F": {(1, 0), (0, 1)},
}

start = next((r, c) for r in range(rows) for c in range(cols) if grid[r][c] == "S")

loop = []
for dr, dc in DIRS:
    nr, nc = start[0] + dr, start[1] + dc
    if 0 <= nr < rows and 0 <= nc < cols and grid[nr][nc] in DIRS[(dr, dc)]:
        path = [start, (nr, nc)]
        prev = start
        cur = (nr, nc)
        while cur != start:
            ch = grid[cur[0]][cur[1]]
            nxt = None
            for ddr, ddc in CAN_EXIT[ch]:
                cand = (cur[0] + ddr, cur[1] + ddc)
                if cand != prev:
                    nxt = cand
                    break
            if nxt is None:
                break
            prev, cur = cur, nxt
            if cur != start:
                path.append(cur)
        if cur == start:
            loop = path
            break

part1 = len(loop) // 2

area2 = 0
n = len(loop)
for i in range(n):
    r1, c1 = loop[i]
    r2, c2 = loop[(i + 1) % n]
    area2 += c1 * r2 - c2 * r1

area = abs(area2) / 2.0
part2 = int(area - n / 2.0 + 1)

print("Part 1:", part1)
print("Part 2:", part2)