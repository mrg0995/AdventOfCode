from collections import deque
import heapq
import os
import sys

INF = 10**15

def bfs_flat(start_idx, walkable, rows, cols):
    n = rows * cols
    dist = [-1] * n
    dist[start_idx] = 0
    q = deque([start_idx])
    while q:
        idx = q.popleft()
        nd = dist[idx] + 1
        r, c = divmod(idx, cols)
        if r > 0:
            nxt = idx - cols
            if walkable[nxt] and dist[nxt] == -1:
                dist[nxt] = nd
                q.append(nxt)
        if r + 1 < rows:
            nxt = idx + cols
            if walkable[nxt] and dist[nxt] == -1:
                dist[nxt] = nd
                q.append(nxt)
        if c > 0:
            nxt = idx - 1
            if walkable[nxt] and dist[nxt] == -1:
                dist[nxt] = nd
                q.append(nxt)
        if c + 1 < cols:
            nxt = idx + 1
            if walkable[nxt] and dist[nxt] == -1:
                dist[nxt] = nd
                q.append(nxt)
    return dist

def make_heuristic(shelter_dists, k, broadcast_mode=False):
    s_count = len(shelter_dists)
    cache = {}

    def h(state):
        cached = cache.get(state)
        if cached is not None:
            return cached

        costs = []
        for i in range(k):
            pos = state[i]
            row = [shelter_dists[s][pos] for s in range(s_count)]
            if all(d == -1 for d in row):
                cache[state] = INF
                return INF
            costs.append(row)

        used = [False] * s_count
        best = INF

        def bt(idx, acc):
            nonlocal best
            if acc >= best:
                return
            if idx == k:
                best = acc
                return
            row = costs[idx]
            for s in range(s_count):
                d = row[s]
                if not used[s] and d != -1:
                    nacc = max(acc, d) if broadcast_mode else (acc + d)
                    if nacc < best:
                        used[s] = True
                        bt(idx + 1, nacc)
                        used[s] = False

        bt(0, 0)
        cache[state] = best
        return best

    return h

def parse_region_data(grid):
    rows = len(grid)
    cols = len(grid[0])
    n = rows * cols
    walkable = [False] * n
    is_shelter = [False] * n
    robots = []
    shelters = []

    for r in range(rows):
        line = grid[r]
        base = r * cols
        for c in range(cols):
            ch = line[c]
            idx = base + c
            if ch != "#":
                walkable[idx] = True
            if ch == "@":
                robots.append(idx)
            elif ch == "S":
                is_shelter[idx] = True
                shelters.append(idx)

    return rows, cols, walkable, is_shelter, tuple(sorted(robots)), shelters

def is_goal(state, is_shelter):
    for i in range(len(state)):
        pos = state[i]
        if not is_shelter[pos]:
            return False
        if i > 0 and state[i] == state[i - 1]:
            return False
    return True

def solve_part1_region(rows, cols, walkable, is_shelter, start, shelters):
    k = len(start)
    if k == 0 or is_goal(start, is_shelter):
        return 0
    if len(shelters) < k:
        raise ValueError("No hay suficientes refugios.")

    shelter_dists = [bfs_flat(s, walkable, rows, cols) for s in shelters]
    heuristic = make_heuristic(shelter_dists, k, broadcast_mode=False)

    h0 = heuristic(start)
    if h0 >= INF:
        raise ValueError("Algún robot no puede alcanzar ningún refugio.")

    pq = [(h0, h0, 0, 0, start)]
    g_score = {start: 0}
    heappop = heapq.heappop
    heappush = heapq.heappush

    while pq:
        _, _, _, g, state = heappop(pq)
        if g > g_score.get(state, INF):
            continue
        if is_goal(state, is_shelter):
            return g

        occupied = set(state)
        ng = g + 1

        for i in range(k):
            idx = state[i]
            r, c = divmod(idx, cols)
            for dr, dc in ((-1, 0), (1, 0), (0, -1), (0, 1)):
                nr, nc = r + dr, c + dc
                if 0 <= nr < rows and 0 <= nc < cols:
                    nxt = nr * cols + nc
                    if walkable[nxt] and nxt not in occupied:
                        ns_list = list(state)
                        ns_list[i] = nxt
                        ns_list.sort()
                        ns = tuple(ns_list)
                        if ng < g_score.get(ns, INF):
                            g_score[ns] = ng
                            h = heuristic(ns)
                            if h < INF:
                                heappush(pq, (ng + h, h, -ng, ng, ns))

    raise RuntimeError("No se encontró solución en Parte 1.")

def broadcast_step(state, dr, dc, rows, cols, walkable):
    pos_to_idx = {pos: i for i, pos in enumerate(state)}
    k = len(state)
    memo = [0] * k

    def can_move(i):
        if memo[i] != 0:
            return memo[i] == 1
        r, c = divmod(state[i], cols)
        nr, nc = r + dr, c + dc
        if not (0 <= nr < rows and 0 <= nc < cols):
            memo[i] = -1
            return False
        nxt = nr * cols + nc
        if not walkable[nxt]:
            memo[i] = -1
            return False
        other = pos_to_idx.get(nxt)
        if other is None:
            memo[i] = 1
            return True
        res = can_move(other)
        memo[i] = 1 if res else -1
        return res

    delta = dr * cols + dc
    moved_any = False
    ns = list(state)
    for i in range(k):
        if can_move(i):
            ns[i] += delta
            moved_any = True

    if not moved_any:
        return state
    ns.sort()
    return tuple(ns)

def solve_part2_region(rows, cols, walkable, is_shelter, start, shelters):
    k = len(start)
    if k == 0 or is_goal(start, is_shelter):
        return 0
    if len(shelters) < k:
        raise ValueError("No hay suficientes refugios.")

    shelter_dists = [bfs_flat(s, walkable, rows, cols) for s in shelters]
    heuristic = make_heuristic(shelter_dists, k, broadcast_mode=True)

    h0 = heuristic(start)
    if h0 >= INF:
        raise ValueError("Algún robot no puede alcanzar ningún refugio.")

    pq = [(h0, h0, 0, start)]
    g_score = {start: 0}
    heappop = heapq.heappop
    heappush = heapq.heappush
    dirs = ((-1, 0), (1, 0), (0, -1), (0, 1))

    while pq:
        _, _, g, state = heappop(pq)
        if g > g_score.get(state, INF):
            continue
        if is_goal(state, is_shelter):
            return g

        ng = g + 1
        for dr, dc in dirs:
            ns = broadcast_step(state, dr, dc, rows, cols, walkable)
            if ns != state and ng < g_score.get(ns, INF):
                g_score[ns] = ng
                h = heuristic(ns)
                if h < INF:
                    heappush(pq, (ng + h, h, ng, ns))

    raise RuntimeError("No se encontró solución en Parte 2.")

def parse_regions(raw_text):
    regions = []
    current = []
    for line in raw_text.splitlines():
        stripped = line.strip()
        if not stripped:
            if current:
                regions.append(current)
                current = []
        else:
            current.append(stripped)
    if current:
        regions.append(current)
    return regions

def load_input(default_path="Day10_2026.txt"):
    if not sys.stdin.isatty():
        data = sys.stdin.read()
        if data.strip():
            return data
    if os.path.exists(default_path):
        with open(default_path, "r", encoding="utf-8") as f:
            return f.read()
    return ""

def main():
    raw_text = load_input("Day10_2026.txt")
    if not raw_text.strip():
        print("No se encontró entrada en stdin ni en input.txt")
        return

    regions = parse_regions(raw_text)

    p1_list = []
    p1_prod = 1
    p2_list = []
    p2_prod = 1

    for reg in regions:
        parsed = parse_region_data(reg)
        m1 = solve_part1_region(*parsed)
        m2 = solve_part2_region(*parsed)
        p1_list.append(m1)
        p1_prod *= m1
        p2_list.append(m2)
        p2_prod *= m2

    print("=== PARTE 1 (Individual) ===")
    print("Mínimos por región:", p1_list)
    print("Producto total:", p1_prod)
    print("\n=== PARTE 2 (Broadcast) ===")
    print("Mínimos por región:", p2_list)
    print("Producto total:", p2_prod)

if __name__ == "__main__":
    main()