from collections import deque

INPUT_FILE = "Day12_2024.txt"

with open(INPUT_FILE, "r", encoding="utf-8") as f:
    grid = [line.strip() for line in f if line.strip()]

rows = len(grid)
cols = len(grid[0])
dirs = [(-1, 0), (0, 1), (1, 0), (0, -1)]

visited: set[tuple[int, int]] = set()
part1 = 0
part2 = 0

for r in range(rows):
    for c in range(cols):
        if (r, c) in visited:
            continue

        plant = grid[r][c]
        region: set[tuple[int, int]] = set()
        q = deque([(r, c)])
        visited.add((r, c))

        while q:
            cr, cc = q.popleft()
            region.add((cr, cc))
            for dr, dc in dirs:
                nr, nc = cr + dr, cc + dc
                if 0 <= nr < rows and 0 <= nc < cols and grid[nr][nc] == plant:
                    if (nr, nc) not in visited:
                        visited.add((nr, nc))
                        q.append((nr, nc))

        area = len(region)
        perimeter = 0
        corners = 0

        for cr, cc in region:
            for dr, dc in dirs:
                nr, nc = cr + dr, cc + dc
                if (nr, nc) not in region:
                    perimeter += 1

            for d_idx in range(4):
                dr1, dc1 = dirs[d_idx]
                dr2, dc2 = dirs[(d_idx + 1) % 4]
                s1 = (cr + dr1, cc + dc1) in region
                s2 = (cr + dr2, cc + dc2) in region
                diag = (cr + dr1 + dr2, cc + dc1 + dc2) in region

                if not s1 and not s2:
                    corners += 1
                elif s1 and s2 and not diag:
                    corners += 1

        part1 += area * perimeter
        part2 += area * corners

print("Part 1:", part1)
print("Part 2:", part2)