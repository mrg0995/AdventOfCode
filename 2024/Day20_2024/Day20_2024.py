from collections import deque

INPUT_FILE = "Day20_2024.txt"

with open(INPUT_FILE, "r", encoding="utf-8") as f:
    grid = [line.strip() for line in f if line.strip()]

rows = len(grid)
cols = len(grid[0])
sr = sc = er = ec = 0

for r in range(rows):
    for c in range(cols):
        if grid[r][c] == "S":
            sr, sc = r, c
        elif grid[r][c] == "E":
            er, ec = r, c

dist_from_start: dict[tuple[int, int], int] = {(sr, sc): 0}
q = deque([(sr, sc)])
dirs = [(1, 0), (-1, 0), (0, 1), (0, -1)]

while q:
    r, c = q.popleft()
    for dr, dc in dirs:
        nr, nc = r + dr, c + dc
        if 0 <= nr < rows and 0 <= nc < cols and grid[nr][nc] != "#" and (nr, nc) not in dist_from_start:
            dist_from_start[(nr, nc)] = dist_from_start[(r, c)] + 1
            q.append((nr, nc))

def count_cheats(max_cheat_dist: int, min_saving: int = 100) -> int:
    cheat_count = 0
    cells = list(dist_from_start.keys())
    n = len(cells)

    for i in range(n):
        r1, c1 = cells[i]
        d1 = dist_from_start[(r1, c1)]
        for j in range(n):
            if i == j:
                continue
            r2, c2 = cells[j]
            manhattan = abs(r1 - r2) + abs(c1 - c2)
            if manhattan <= max_cheat_dist:
                d2 = dist_from_start[(r2, c2)]
                saving = d2 - (d1 + manhattan)
                if saving >= min_saving:
                    cheat_count += 1
    return cheat_count

part1 = count_cheats(2, 100)
part2 = count_cheats(20, 100)

print("Part 1:", part1)
print("Part 2:", part2)