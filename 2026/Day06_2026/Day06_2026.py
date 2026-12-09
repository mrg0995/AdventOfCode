from collections import deque
from pathlib import Path

DIRS = [(1, 0), (-1, 0), (0, 1), (0, -1)]

def parse_graph(text: str) -> dict[int, set[int]]:
    adj: dict[int, set[int]] = {}

    def ensure_node(n: int) -> None:
        if n not in adj:
            adj[n] = set()

    for raw_line in text.splitlines():
        line = raw_line.strip()
        if not line or "-" not in line:
            continue
        left, right = line.split("-", 1)
        u = int(left.strip())
        ensure_node(u)
        for part in right.split(","):
            part = part.strip()
            if not part:
                continue
            v = int(part)
            ensure_node(v)
            adj[u].add(v)
            adj[v].add(u)

    return adj

def max_distance_from(start: int, adj: dict[int, set[int]]) -> int:
    dist = {start: 0}
    queue = deque([start])
    max_d = 0

    while queue:
        curr = queue.popleft()
        d = dist[curr]
        if d > max_d:
            max_d = d
        for nxt in adj[curr]:
            if nxt not in dist:
                dist[nxt] = d + 1
                queue.append(nxt)

    return max_d

def solve_part1(adj: dict[int, set[int]]) -> int:
    if not adj:
        raise ValueError("No se encontraron conexiones en el manual.")

    best_node = None
    best_eccentricity = float("inf")

    for node in adj:
        ecc = max_distance_from(node, adj)
        if ecc < best_eccentricity:
            best_eccentricity = ecc
            best_node = node

    assert best_node is not None
    return best_node

def is_valid_position(
    cand: tuple[int, int],
    node: int,
    adj: dict[int, set[int]],
    coords: dict[int, tuple[int, int]],
    occupied: dict[tuple[int, int], int],
) -> bool:
    if cand in occupied:
        return False

    cx, cy = cand

    for nb in adj[node]:
        if nb in coords:
            nbx, nby = coords[nb]
            if abs(cx - nbx) + abs(cy - nby) != 1:
                return False

    for dx, dy in DIRS:
        adj_pos = (cx + dx, cy + dy)
        if adj_pos in occupied:
            other = occupied[adj_pos]
            if other not in adj[node]:
                return False

    return True

def next_unplaced_node(
    adj: dict[int, set[int]], coords: dict[int, tuple[int, int]]
) -> int | None:
    best_node: int | None = None
    best_count = -1
    for node in adj:
        if node in coords:
            continue
        placed_count = sum(1 for nb in adj[node] if nb in coords)
        if placed_count > 0 and placed_count > best_count:
            best_count = placed_count
            best_node = node
    if best_node is not None:
        return best_node

    for node in adj:
        if node not in coords:
            return node
    return None

def get_candidate_positions(
    node: int,
    adj: dict[int, set[int]],
    coords: dict[int, tuple[int, int]],
    occupied: dict[tuple[int, int], int],
) -> list[tuple[int, int]]:
    placed_nbs = [nb for nb in adj[node] if nb in coords]
    if not placed_nbs:
        return []

    first_x, first_y = coords[placed_nbs[0]]
    candidates: list[tuple[int, int]] = []
    for dx, dy in DIRS:
        cand = (first_x + dx, first_y + dy)
        if is_valid_position(cand, node, adj, coords, occupied):
            candidates.append(cand)
    return candidates

def reconstruct_grid(adj: dict[int, set[int]]) -> dict[int, tuple[int, int]]:
    start = min(adj.keys(), key=lambda n: len(adj[n]))
    coords: dict[int, tuple[int, int]] = {start: (0, 0)}
    occupied: dict[tuple[int, int], int] = {(0, 0): start}

    first_node = next_unplaced_node(adj, coords)
    if first_node is None:
        return coords

    stack: list[tuple[int, list[tuple[int, int]], int]] = [
        (first_node, get_candidate_positions(first_node, adj, coords, occupied), 0)
    ]

    while stack:
        node, cands, idx = stack[-1]

        if node in coords:
            old_pos = coords.pop(node)
            del occupied[old_pos]

        placed = False
        while idx < len(cands):
            cand = cands[idx]
            idx += 1
            if is_valid_position(cand, node, adj, coords, occupied):
                coords[node] = cand
                occupied[cand] = node
                stack[-1] = (node, cands, idx)
                placed = True
                break

        if not placed:
            stack.pop()
            continue

        nxt_node = next_unplaced_node(adj, coords)
        if nxt_node is None:
            return coords

        nxt_cands = get_candidate_positions(nxt_node, adj, coords, occupied)
        stack.append((nxt_node, nxt_cands, 0))

    raise RuntimeError("No se pudo reconstruir una cuadrícula válida para el grafo.")

def apply_symmetry(pt: tuple[int, int], sym_id: int) -> tuple[int, int]:
    x, y = pt
    transforms = [
        (x, y),
        (y, -x),
        (-x, -y),
        (-y, x),
        (-x, y),
        (x, -y),
        (y, x),
        (-y, -x),
    ]
    return transforms[sym_id]

def solve_part2(
    adj: dict[int, set[int]],
    targets: dict[int, tuple[int, int]],
    query_id: int,
) -> tuple[int, int]:
    grid = reconstruct_grid(adj)
    if query_id not in grid:
        raise KeyError(f"El ID de luz {query_id} no existe en la cuadrícula.")

    anchor_id = next(iter(targets))

    for sym_id in range(8):
        tx0, ty0 = targets[anchor_id]
        sx0, sy0 = apply_symmetry(grid[anchor_id], sym_id)
        dx, dy = tx0 - sx0, ty0 - sy0

        valid = True
        for nid, (tx, ty) in targets.items():
            if nid not in grid:
                valid = False
                break
            sx, sy = apply_symmetry(grid[nid], sym_id)
            if (sx + dx, sy + dy) != (tx, ty):
                valid = False
                break

        if valid:
            qx, qy = apply_symmetry(grid[query_id], sym_id)
            return (qx + dx, qy + dy)

    raise RuntimeError("Ninguna simetría coincide con las coordenadas de referencia.")

if __name__ == "__main__":
    input_path = Path("Day06_2026.txt")
    content = input_path.read_text(encoding="utf-8")
    real_adj = parse_graph(content)

    center_id = solve_part1(real_adj)
    pos_2026 = solve_part2(
        real_adj,
        targets={1: (47, 30), 2: (29, 59), 3: (56, 35)},
        query_id=2026,
    )

    print(f"Parte 1 (luz central): {center_id}")
    print(f"Parte 2 (luz 2026): {pos_2026[0]},{pos_2026[1]}")