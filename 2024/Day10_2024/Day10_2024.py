INPUT_FILE = "Day10_2024.txt"

with open(INPUT_FILE, "r", encoding="utf-8") as f:
    grid = [[int(ch) for ch in line.strip()] for line in f if line.strip()]

rows = len(grid)
cols = len(grid[0])
dirs = [(-1, 0), (1, 0), (0, -1), (0, 1)]

def score_and_rating(sr: int, sc: int) -> tuple[int, int]:
    reached_nines: set[tuple[int, int]] = set()
    memo: dict[tuple[int, int], int] = {}

    def dfs(r: int, c: int) -> int:
        h = grid[r][c]
        if h == 9:
            reached_nines.add((r, c))
            return 1
        if (r, c) in memo:
            return memo[(r, c)]

        total_paths = 0
        for dr, dc in dirs:
            nr, nc = r + dr, c + dc
            if 0 <= nr < rows and 0 <= nc < cols and grid[nr][nc] == h + 1:
                total_paths += dfs(nr, nc)

        memo[(r, c)] = total_paths
        return total_paths

    rating = dfs(sr, sc)
    return len(reached_nines), rating

part1 = 0
part2 = 0
for r in range(rows):
    for c in range(cols):
        if grid[r][c] == 0:
            s, rt = score_and_rating(r, c)
            part1 += s
            part2 += rt

print("Part 1:", part1)
print("Part 2:", part2)