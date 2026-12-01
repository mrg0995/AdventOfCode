from pathlib import Path

lines = [
    line.strip()
    for line in Path("Day25_2021.txt").read_text(encoding="utf-8").splitlines()
    if line.strip()
]

rows, cols = len(lines), len(lines[0])
grid = [list(row) for row in lines]

step = 0
while True:
    step += 1
    moved = False

    east_moves: list[tuple[int, int, int, int]] = []
    for r in range(rows):
        for c in range(cols):
            if grid[r][c] == ">":
                nc = (c + 1) % cols
                if grid[r][nc] == ".":
                    east_moves.append((r, c, r, nc))

    for r, c, nr, nc in east_moves:
        grid[r][c] = "."
        grid[nr][nc] = ">"
        moved = True

    south_moves: list[tuple[int, int, int, int]] = []
    for r in range(rows):
        for c in range(cols):
            if grid[r][c] == "v":
                nr = (r + 1) % rows
                if grid[nr][c] == ".":
                    south_moves.append((r, c, nr, c))

    for r, c, nr, nc in south_moves:
        grid[r][c] = "."
        grid[nr][nc] = "v"
        moved = True

    if not moved:
        break

print(f"Day 25 - Part 1: {step}")
print("Day 25 - Part 2: Merry Christmas!")