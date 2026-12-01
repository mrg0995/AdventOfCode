import heapq
from pathlib import Path

lines = [
    line.strip()
    for line in Path("Day15_2021.txt").read_text(encoding="utf-8").splitlines()
    if line.strip()
]
base = [[int(ch) for ch in row] for row in lines]
base_r, base_c = len(base), len(base[0])

def lowest_risk(tile_factor: int) -> int:
    rows, cols = base_r * tile_factor, base_c * tile_factor

    def risk_at(r: int, c: int) -> int:
        tr, br = divmod(r, base_r)
        tc, bc = divmod(c, base_c)
        val = base[br][bc] + tr + tc
        return ((val - 1) % 9) + 1

    dist = [[float("inf")] * cols for _ in range(rows)]
    dist[0][0] = 0
    pq: list[tuple[int, int, int]] = [(0, 0, 0)]

    while pq:
        cost, r, c = heapq.heappop(pq)
        if r == rows - 1 and c == cols - 1:
            return cost
        if cost > dist[r][c]:
            continue
        for dr, dc in ((-1, 0), (1, 0), (0, -1), (0, 1)):
            nr, nc = r + dr, c + dc
            if 0 <= nr < rows and 0 <= nc < cols:
                ncost = cost + risk_at(nr, nc)
                if ncost < dist[nr][nc]:
                    dist[nr][nc] = ncost
                    heapq.heappush(pq, (ncost, nr, nc))

    return -1

print(f"Day 15 - Part 1: {lowest_risk(1)}")
print(f"Day 15 - Part 2: {lowest_risk(5)}")