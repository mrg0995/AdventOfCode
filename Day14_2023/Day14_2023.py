from pathlib import Path

input_path = Path("Day14_2023.txt")
lines = [l for l in input_path.read_text(encoding="utf-8").splitlines() if l.strip()]

grid = [list(r) for r in lines]
rows, cols = len(grid), len(grid[0])

def tilt_north(g: list[list[str]]) -> None:
    for c in range(cols):
        write_r = 0
        for r in range(rows):
            if g[r][c] == "#":
                write_r = r + 1
            elif g[r][c] == "O":
                g[r][c] = "."
                g[write_r][c] = "O"
                write_r += 1

def rotate_cw(g: list[list[str]]) -> list[list[str]]:
    return [list(row) for row in zip(*g[::-1])]

def spin_cycle(g: list[list[str]]) -> list[list[str]]:
    cur = g
    for _ in range(4):
        tilt_north(cur)
        cur = rotate_cw(cur)
    return cur

def north_load(g: list[list[str]]) -> int:
    total = 0
    for r in range(rows):
        weight = rows - r
        for c in range(cols):
            if g[r][c] == "O":
                total += weight
    return total

p1_grid = [row[:] for row in grid]
tilt_north(p1_grid)
part1 = north_load(p1_grid)

p2_grid = [row[:] for row in grid]
seen = {}
target_cycles = 1_000_000_000
cycle = 0
while cycle < target_cycles:
    key = tuple("".join(r) for r in p2_grid)
    if key in seen:
        period = cycle - seen[key]
        remaining = (target_cycles - cycle) % period
        for _ in range(remaining):
            p2_grid = spin_cycle(p2_grid)
        break
    seen[key] = cycle
    p2_grid = spin_cycle(p2_grid)
    cycle += 1

part2 = north_load(p2_grid)

print("Part 1:", part1)
print("Part 2:", part2)