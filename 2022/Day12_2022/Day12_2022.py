from collections import deque
from pathlib import Path

def parse_grid(data: str) -> tuple[list[list[int]], tuple[int, int], tuple[int, int]]:
    grid: list[list[int]] = []
    start = end = (0, 0)
    for r, raw_line in enumerate(data.splitlines()):
        line = raw_line.strip()
        if not line:
            continue
        row: list[int] = []
        for c, ch in enumerate(line):
            if ch == "S":
                start = (r, c)
                row.append(0)
            elif ch == "E":
                end = (r, c)
                row.append(25)
            else:
                row.append(ord(ch) - ord("a"))
        grid.append(row)
    return grid, start, end

def bfs_from_end(grid: list[list[int]], end: tuple[int, int]) -> list[list[int]]:
    rows, cols = len(grid), len(grid[0])
    dist = [[-1] * cols for _ in range(rows)]
    er, ec = end
    dist[er][ec] = 0
    q = deque([(er, ec)])

    while q:
        r, c = q.popleft()
        cur_d = dist[r][c]
        cur_e = grid[r][c]
        for dr, dc in ((-1, 0), (1, 0), (0, -1), (0, 1)):
            nr, nc = r + dr, c + dc
            if 0 <= nr < rows and 0 <= nc < cols and dist[nr][nc] == -1:
                if grid[nr][nc] >= cur_e - 1:
                    dist[nr][nc] = cur_d + 1
                    q.append((nr, nc))
    return dist

def solve(data: str) -> tuple[int, int]:
    grid, start, end = parse_grid(data)
    dist = bfs_from_end(grid, end)

    sr, sc = start
    part1 = dist[sr][sc]

    best_a = None
    for r, row in enumerate(grid):
        for c, elev in enumerate(row):
            if elev == 0 and dist[r][c] != -1:
                if best_a is None or dist[r][c] < best_a:
                    best_a = dist[r][c]

    return part1, (best_a if best_a is not None else -1)

if __name__ == "__main__":
    raw = Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2022\input2022\Day12_2022.txt").read_text(encoding="utf-8")
    p1, p2 = solve(raw)
    print(f"Part 1: {p1} | Part 2: {p2}")