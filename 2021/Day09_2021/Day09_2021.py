from collections import deque
from math import prod
from pathlib import Path

lines = [
    line.strip()
    for line in Path("Day09_2021.txt").read_text(encoding="utf-8").splitlines()
    if line.strip()
]
grid = [[int(ch) for ch in row] for row in lines]
rows, cols = len(grid), len(grid[0])

def neighbors(r: int, c: int):
    for dr, dc in ((-1, 0), (1, 0), (0, -1), (0, 1)):
        nr, nc = r + dr, c + dc
        if 0 <= nr < rows and 0 <= nc < cols:
            yield nr, nc

low_points: list[tuple[int, int]] = []
risk_sum = 0

for r in range(rows):
    for c in range(cols):
        val = grid[r][c]
        if all(grid[nr][nc] > val for nr, nc in neighbors(r, c)):
            low_points.append((r, c))
            risk_sum += val + 1

basin_sizes: list[int] = []
for start in low_points:
    visited = {start}
    q = deque([start])
    while q:
        r, c = q.popleft()
        for nr, nc in neighbors(r, c):
            if (nr, nc) not in visited and grid[nr][nc] < 9:
                visited.add((nr, nc))
                q.append((nr, nc))
    basin_sizes.append(len(visited))

top3_basins = prod(sorted(basin_sizes, reverse=True)[:3])

print(f"Day 9 - Part 1: {risk_sum}")
print(f"Day 9 - Part 2: {top3_basins}")