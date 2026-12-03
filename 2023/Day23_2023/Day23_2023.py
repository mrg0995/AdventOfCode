from pathlib import Path

input_path = Path("Day23_2023.txt")
grid = [l for l in input_path.read_text(encoding="utf-8").splitlines() if l.strip()]

rows, cols = len(grid), len(grid[0])
start = (0, grid[0].index("."))
end = (rows - 1, grid[rows - 1].index("."))

SLOPES = {"^": (-1, 0), "v": (1, 0), "<": (0, -1), ">": (0, 1)}

def longest_hike(ignore_slopes: bool) -> int:
    junctions = {start, end}
    for r in range(rows):
        for c in range(cols):
            if grid[r][c] == "#":
                continue
            neighbors = 0
            for dr, dc in [(-1, 0), (1, 0), (0, -1), (0, 1)]:
                nr, nc = r + dr, c + dc
                if 0 <= nr < rows and 0 <= nc < cols and grid[nr][nc] != "#":
                    neighbors += 1
            if neighbors >= 3:
                junctions.add((r, c))

    j_list = list(junctions)
    j_idx = {pos: i for i, pos in enumerate(j_list)}
    adj = [[] for _ in range(len(j_list))]

    for jr, jc in j_list:
        u = j_idx[(jr, jc)]
        stack = [(jr, jc, 0)]
        seen = {(jr, jc)}
        while stack:
            r, c, dist = stack.pop()
            if dist > 0 and (r, c) in junctions:
                adj[u].append((j_idx[(r, c)], dist))
                continue

            ch = grid[r][c]
            if not ignore_slopes and ch in SLOPES:
                dirs = [SLOPES[ch]]
            else:
                dirs = [(-1, 0), (1, 0), (0, -1), (0, 1)]

            for dr, dc in dirs:
                nr, nc = r + dr, c + dc
                if 0 <= nr < rows and 0 <= nc < cols and grid[nr][nc] != "#" and (nr, nc) not in seen:
                    seen.add((nr, nc))
                    stack.append((nr, nc, dist + 1))

    start_i = j_idx[start]
    end_i = j_idx[end]
    best = 0

    def dfs(u: int, visited_mask: int, total_dist: int):
        nonlocal best
        if u == end_i:
            if total_dist > best:
                best = total_dist
            return
        for v, w in adj[u]:
            bit = 1 << v
            if not (visited_mask & bit):
                dfs(v, visited_mask | bit, total_dist + w)

    dfs(start_i, 1 << start_i, 0)
    return best

print("Part 1:", longest_hike(False))
print("Part 2:", longest_hike(True))