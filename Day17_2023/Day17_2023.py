import heapq
from pathlib import Path

input_path = Path("Day17_2023.txt")
lines = [l for l in input_path.read_text(encoding="utf-8").splitlines() if l.strip()]

grid = [[int(ch) for ch in row] for row in lines]
rows, cols = len(grid), len(grid[0])

DIRS = [(0, 1), (1, 0), (0, -1), (-1, 0)]

def min_heat_loss(min_straight: int, max_straight: int) -> int:
    pq = [(0, 0, 0, -1, 0)]
    dist = {}

    while pq:
        cost, r, c, d_idx, steps = heapq.heappop(pq)
        if (r, c) == (rows - 1, cols - 1) and steps >= min_straight:
            return cost

        state = (r, c, d_idx, steps)
        if dist.get(state, float("inf")) < cost:
            continue

        for nd_idx, (dr, dc) in enumerate(DIRS):
            if d_idx != -1 and (nd_idx + 2) % 4 == d_idx:
                continue
            if nd_idx == d_idx and steps >= max_straight:
                continue
            if d_idx != -1 and nd_idx != d_idx and steps < min_straight:
                continue

            nr, nc = r + dr, c + dc
            if 0 <= nr < rows and 0 <= nc < cols:
                n_steps = steps + 1 if nd_idx == d_idx else 1
                n_cost = cost + grid[nr][nc]
                n_state = (nr, nc, nd_idx, n_steps)
                if n_cost < dist.get(n_state, float("inf")):
                    dist[n_state] = n_cost
                    heapq.heappush(pq, (n_cost, nr, nc, nd_idx, n_steps))

    return -1

print("Part 1:", min_heat_loss(1, 3))
print("Part 2:", min_heat_loss(4, 10))