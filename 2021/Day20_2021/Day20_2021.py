from pathlib import Path

raw = Path("Day20_2021.txt").read_text(encoding="utf-8").replace("\r\n", "\n").strip()
algo_raw, img_raw = raw.split("\n\n")
algo = [1 if ch == "#" else 0 for ch in algo_raw.replace("\n", "").strip()]

img_lines = [line.strip() for line in img_raw.splitlines() if line.strip()]
rows, cols = len(img_lines), len(img_lines[0])
grid = [[1 if img_lines[r][c] == "#" else 0 for c in range(cols)] for r in range(rows)]

def enhance(curr: list[list[int]], outside: int) -> tuple[list[list[int]], int]:
    r_len, c_len = len(curr), len(curr[0])
    next_grid = [[0] * (c_len + 2) for _ in range(r_len + 2)]

    for nr in range(r_len + 2):
        for nc in range(c_len + 2):
            idx = 0
            for dr in (-1, 0, 1):
                for dc in (-1, 0, 1):
                    or_r = nr + dr - 1
                    or_c = nc + dc - 1
                    if 0 <= or_r < r_len and 0 <= or_c < c_len:
                        bit = curr[or_r][or_c]
                    else:
                        bit = outside
                    idx = (idx << 1) | bit
            next_grid[nr][nc] = algo[idx]

    next_outside = algo[511] if outside == 1 else algo[0]
    return next_grid, next_outside

curr_grid = [row[:] for row in grid]
outside_val = 0
lit_after_2 = 0

for step in range(1, 51):
    curr_grid, outside_val = enhance(curr_grid, outside_val)
    if step == 2:
        lit_after_2 = sum(sum(row) for row in curr_grid)

lit_after_50 = sum(sum(row) for row in curr_grid)

print(f"Day 20 - Part 1: {lit_after_2}")
print(f"Day 20 - Part 2: {lit_after_50}")