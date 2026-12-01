from collections import deque
from pathlib import Path

lines = [
    line.strip()
    for line in Path("Day11_2021.txt").read_text(encoding="utf-8").splitlines()
    if line.strip()
]
base_grid = [[int(ch) for ch in row] for row in lines]
rows, cols = len(base_grid), len(base_grid[0])

def step_simulation(grid: list[list[int]]) -> int:
    flashed: set[tuple[int, int]] = set()
    q: deque[tuple[int, int]] = deque()

    for r in range(rows):
        for c in range(cols):
            grid[r][c] += 1
            if grid[r][c] > 9:
                flashed.add((r, c))
                q.append((r, c))

    while q:
        r, c = q.popleft()
        for dr in (-1, 0, 1):
            for dc in (-1, 0, 1):
                if dr == 0 and dc == 0:
                    continue
                nr, nc = r + dr, c + dc
                if 0 <= nr < rows and 0 <= nc < cols and (nr, nc) not in flashed:
                    grid[nr][nc] += 1
                    if grid[nr][nc] > 9:
                        flashed.add((nr, nc))
                        q.append((nr, nc))

    for r, c in flashed:
        grid[r][c] = 0

    return len(flashed)

grid_p1 = [row[:] for row in base_grid]
total_flashes_100 = sum(step_simulation(grid_p1) for _ in range(100))

grid_p2 = [row[:] for row in base_grid]
total_cells = rows * cols
sync_step = 0
while True:
    sync_step += 1
    if step_simulation(grid_p2) == total_cells:
        break

print(f"Day 11 - Part 1: {total_flashes_100}")
print(f"Day 11 - Part 2: {sync_step}")