from collections import defaultdict, deque
import heapq

INPUT_FILE = "Day16_2024.txt"

with open(INPUT_FILE, "r", encoding="utf-8") as f:
    grid = [line.strip() for line in f if line.strip()]

rows = len(grid)
cols = len(grid[0])
dirs = [(0, 1), (1, 0), (0, -1), (-1, 0)]

sr = sc = er = ec = 0
for r in range(rows):
    for c in range(cols):
        if grid[r][c] == "S":
            sr, sc = r, c
        elif grid[r][c] == "E":
            er, ec = r, c

start_state = (sr, sc, 0)
dist: dict[tuple[int, int, int], int] = {start_state: 0}
parents: dict[tuple[int, int, int], list[tuple[int, int, int]]] = defaultdict(list)
pq: list[tuple[int, int, int, int]] = [(0, sr, sc, 0)]

while pq:
    cost, r, c, d = heapq.heappop(pq)
    state = (r, c, d)
    if cost > dist.get(state, float("inf")):
        continue

    dr, dc = dirs[d]
    nr, nc = r + dr, c + dc
    if 0 <= nr < rows and 0 <= nc < cols and grid[nr][nc] != "#":
        ncost = cost + 1
        nstate = (nr, nc, d)
        old = dist.get(nstate)
        if old is None or ncost < old:
            dist[nstate] = ncost
            parents[nstate] = [state]
            heapq.heappush(pq, (ncost, nr, nc, d))
        elif ncost == old:
            parents[nstate].append(state)

    for nd in ((d + 1) % 4, (d + 3) % 4):
        ncost = cost + 1000
        nstate = (r, c, nd)
        old = dist.get(nstate)
        if old is None or ncost < old:
            dist[nstate] = ncost
            parents[nstate] = [state]
            heapq.heappush(pq, (ncost, r, c, nd))
        elif ncost == old:
            parents[nstate].append(state)

end_states = [(er, ec, d) for d in range(4) if (er, ec, d) in dist]
best_cost = min(dist[s] for s in end_states)

best_tiles: set[tuple[int, int]] = set()
visited_states: set[tuple[int, int, int]] = set()
q = deque(s for s in end_states if dist[s] == best_cost)

while q:
    st = q.popleft()
    if st in visited_states:
        continue
    visited_states.add(st)
    best_tiles.add((st[0], st[1]))
    for prev in parents[st]:
        if prev not in visited_states:
            q.append(prev)

print("Part 1:", best_cost)
print("Part 2:", len(best_tiles))