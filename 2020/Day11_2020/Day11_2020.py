from pathlib import Path

grid = [list(line) for line in Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2020\Day11_2020\Day11_2020.txt").read_text().splitlines() if line]
rows, cols = len(grid), len(grid[0])
dirs = [(-1, -1), (-1, 0), (-1, 1), (0, -1), (0, 1), (1, -1), (1, 0), (1, 1)]

def step(board: list[list[str]], sight: bool, threshold: int) -> tuple[list[list[str]], bool]:
    nxt = [row[:] for row in board]
    changed = False
    for r in range(rows):
        for c in range(cols):
            ch = board[r][c]
            if ch == ".":
                continue
            occ = 0
            for dr, dc in dirs:
                nr, nc = r + dr, c + dc
                if sight:
                    while 0 <= nr < rows and 0 <= nc < cols and board[nr][nc] == ".":
                        nr += dr
                        nc += dc
                if 0 <= nr < rows and 0 <= nc < cols and board[nr][nc] == "#":
                    occ += 1
            if ch == "L" and occ == 0:
                nxt[r][c] = "#"
                changed = True
            elif ch == "#" and occ >= threshold:
                nxt[r][c] = "L"
                changed = True
    return nxt, changed

def simulate(sight: bool, threshold: int) -> int:
    cur = [row[:] for row in grid]
    while True:
        cur, changed = step(cur, sight, threshold)
        if not changed:
            break
    return sum(row.count("#") for row in cur)

print("Parte 1:", simulate(False, 4))
print("Parte 2:", simulate(True, 5))