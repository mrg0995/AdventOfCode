INPUT_FILE = "Day06_2024.txt"

with open(INPUT_FILE, "r", encoding="utf-8") as f:
    grid = [list(line.strip()) for line in f if line.strip()]

rows = len(grid)
cols = len(grid[0])

dirs = [(-1, 0), (0, 1), (1, 0), (0, -1)]
dir_chars = {"^": 0, ">": 1, "v": 2, "<": 3}

start_r = start_c = start_d = 0
for r in range(rows):
    for c in range(cols):
        if grid[r][c] in dir_chars:
            start_r, start_c = r, c
            start_d = dir_chars[grid[r][c]]
            grid[r][c] = "."

def simulate(extra_obs: tuple[int, int] | None = None) -> tuple[set[tuple[int, int]], bool]:
    r, c, d = start_r, start_c, start_d
    visited_cells: set[tuple[int, int]] = set()
    visited_states: set[tuple[int, int, int]] = set()

    while 0 <= r < rows and 0 <= c < cols:
        state = (r, c, d)
        if state in visited_states:
            return visited_cells, True
        visited_states.add(state)
        visited_cells.add((r, c))

        dr, dc = dirs[d]
        nr, nc = r + dr, c + dc
        if 0 <= nr < rows and 0 <= nc < cols and (
            grid[nr][nc] == "#" or (nr, nc) == extra_obs
        ):
            d = (d + 1) % 4
        else:
            r, c = nr, nc

    return visited_cells, False

path_cells, _ = simulate()
part1 = len(path_cells)

part2 = 0
for obs in path_cells:
    if obs == (start_r, start_c):
        continue
    _, loop = simulate(obs)
    if loop:
        part2 += 1

print("Part 1:", part1)
print("Part 2:", part2)