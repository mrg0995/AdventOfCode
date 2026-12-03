INPUT_FILE = "Day04_2024.txt"

with open(INPUT_FILE, "r", encoding="utf-8") as f:
    grid = [line.strip() for line in f if line.strip()]

rows = len(grid)
cols = len(grid[0])

dirs = [
    (-1, 0), (-1, 1), (0, 1), (1, 1),
    (1, 0), (1, -1), (0, -1), (-1, -1),
]
target = "XMAS"
part1 = 0

for r in range(rows):
    for c in range(cols):
        if grid[r][c] != "X":
            continue
        for dr, dc in dirs:
            if all(
                0 <= r + dr * k < rows
                and 0 <= c + dc * k < cols
                and grid[r + dr * k][c + dc * k] == target[k]
                for k in range(len(target))
            ):
                part1 += 1

part2 = 0
for r in range(1, rows - 1):
    for c in range(1, cols - 1):
        if grid[r][c] != "A":
            continue
        d1 = {grid[r - 1][c - 1], grid[r + 1][c + 1]}
        d2 = {grid[r - 1][c + 1], grid[r + 1][c - 1]}
        if d1 == {"M", "S"} and d2 == {"M", "S"}:
            part2 += 1

print("Part 1:", part1)
print("Part 2:", part2)