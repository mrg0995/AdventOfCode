from collections import deque
from pathlib import Path

U, D, L, R = 1, 2, 4, 8
ALL_DIRS = (U, D, L, R)
OPPOSITE = {U: D, D: U, L: R, R: L}
DELTA = {U: (-1, 0), D: (1, 0), L: (0, -1), R: (0, 1)}

TILES = ("|", "-", "F", "7", "L", "J")
TILE_TO_IDX = {ch: i for i, ch in enumerate(TILES)}
FULL_MASK = (1 << len(TILES)) - 1
OBSTRUCTION = -1

TILE_CONN = (
    U | D, 
    L | R,  
    D | R,  
    D | L, 
    U | R,  
    U | L,  
)

TILE_TIME = (
    2,   
    3,   
    5,   
    7,  
    11,  
    13,  
)

UNION_CONN = [0] * (FULL_MASK + 1)
INTER_CONN = [0] * (FULL_MASK + 1)

for mask in range(1, FULL_MASK + 1):
    u_mask = 0
    i_mask = U | D | L | R
    for idx in range(len(TILES)):
        if (mask >> idx) & 1:
            conn = TILE_CONN[idx]
            u_mask |= conn
            i_mask &= conn
    UNION_CONN[mask] = u_mask
    INTER_CONN[mask] = i_mask

def parse_grid(text: str) -> tuple[int, int, list[int]]:
    lines = [line.strip() for line in text.splitlines() if line.strip()]
    rows = len(lines)
    cols = len(lines[0])
    grid: list[int] = []

    for r, line in enumerate(lines):
        if len(line) != cols:
            raise ValueError(f"Fila {r} con longitud distinta.")
        for ch in line:
            if ch == "#":
                grid.append(OBSTRUCTION)
            elif ch == ".":
                grid.append(FULL_MASK)
            elif ch in TILE_TO_IDX:
                grid.append(1 << TILE_TO_IDX[ch])
            else:
                raise ValueError(f"Carácter inesperado '{ch}'")

    return rows, cols, grid

def propagate(rows: int, cols: int, state: list[int]) -> bool:
    queue = deque(idx for idx, val in enumerate(state) if val != OBSTRUCTION and val.bit_count() > 1)
    in_queue = [False] * (rows * cols)
    for idx in queue:
        in_queue[idx] = True

    while queue:
        idx = queue.popleft()
        in_queue[idx] = False

        mask = state[idx]
        if mask == OBSTRUCTION:
            continue
        if mask == 0:
            return False

        r, c = divmod(idx, cols)
        must_connect = 0
        cannot_connect = 0

        for d in ALL_DIRS:
            dr, dc = DELTA[d]
            nr, nc = r + dr, c + dc
            if not (0 <= nr < rows and 0 <= nc < cols):
                cannot_connect |= d
                continue

            n_idx = nr * cols + nc
            nb_mask = state[n_idx]
            if nb_mask == OBSTRUCTION:
                cannot_connect |= d
                continue
            if nb_mask == 0:
                return False

            opp = OPPOSITE[d]
            if (INTER_CONN[nb_mask] & opp) != 0:
                must_connect |= d
            elif (UNION_CONN[nb_mask] & opp) == 0:
                cannot_connect |= d

        if (must_connect & cannot_connect) != 0:
            return False

        new_mask = 0
        for t_idx in range(len(TILES)):
            bit = 1 << t_idx
            if (mask & bit) != 0:
                conn = TILE_CONN[t_idx]
                if (conn & must_connect) == must_connect and (conn & cannot_connect) == 0:
                    new_mask |= bit

        if new_mask == 0:
            return False

        if new_mask != mask:
            state[idx] = new_mask
            for d in ALL_DIRS:
                dr, dc = DELTA[d]
                nr, nc = r + dr, c + dc
                if 0 <= nr < rows and 0 <= nc < cols:
                    n_idx = nr * cols + nc
                    if state[n_idx] != OBSTRUCTION and not in_queue[n_idx]:
                        queue.append(n_idx)
                        in_queue[n_idx] = True

    return True

def calc_time(cols: int, board: list[int]) -> int:
    total = 0
    for idx, val in enumerate(board):
        if val >= 0:
            r, c = divmod(idx, cols)
            total += TILE_TIME[val] * (1 + r + 1000 * c)
    return total

def solve_part1(text: str) -> int:
    rows, cols, state = parse_grid(text)
    if not propagate(rows, cols, state):
        raise RuntimeError("Contradicción en Parte 1.")

    deduced = [-1] * len(state)
    for idx, val in enumerate(state):
        if val != OBSTRUCTION and val.bit_count() == 1:
            deduced[idx] = (val & -val).bit_length() - 1

    return calc_time(cols, deduced)

def is_single_loop(rows: int, cols: int, board: list[int]) -> bool:
    track_indices = [i for i, v in enumerate(board) if v >= 0]
    total_tracks = len(track_indices)
    if total_tracks == 0:
        return False

    start = track_indices[0]
    visited = {start}
    stack = [start]

    while stack:
        curr = stack.pop()
        r, c = divmod(curr, cols)
        conn = TILE_CONN[board[curr]]

        for d in ALL_DIRS:
            if (conn & d) == 0:
                continue
            dr, dc = DELTA[d]
            nr, nc = r + dr, c + dc
            if not (0 <= nr < rows and 0 <= nc < cols):
                return False
            nxt = nr * cols + nc
            nb_tile = board[nxt]
            if nb_tile < 0 or (TILE_CONN[nb_tile] & OPPOSITE[d]) == 0:
                return False
            if nxt not in visited:
                visited.add(nxt)
                stack.append(nxt)

    return len(visited) == total_tracks

def solve_part2(text: str) -> int:
    rows, cols, init_state = parse_grid(text)
    if not propagate(rows, cols, init_state):
        raise RuntimeError("Contradicción inicial en Parte 2.")

    total_tracks = sum(1 for v in init_state if v != OBSTRUCTION)
    n_cells = rows * cols

    def dfs(state: list[int]) -> list[int] | None:
        best_idx = -1
        best_bits = 7

        for idx, mask in enumerate(state):
            if mask != OBSTRUCTION:
                cnt = mask.bit_count()
                if 1 < cnt < best_bits:
                    best_bits = cnt
                    best_idx = idx
                    if cnt == 2:
                        break

        if best_idx == -1:
            board = [
                -1 if mask == OBSTRUCTION else (mask & -mask).bit_length() - 1
                for mask in state
            ]
            return board if is_single_loop(rows, cols, board) else None

        mask = state[best_idx]
        for t_idx in range(len(TILES)):
            bit = 1 << t_idx
            if (mask & bit) == 0:
                continue

            nxt_state = state.copy()
            nxt_state[best_idx] = bit
            if not propagate(rows, cols, nxt_state):
                continue

            parent = list(range(n_cells))

            def find(x: int) -> int:
                while parent[x] != x:
                    parent[x] = parent[parent[x]]
                    x = parent[x]
                return x

            fixed_count = 0
            early_cycle = False

            for idx, val in enumerate(nxt_state):
                if val != OBSTRUCTION and val.bit_count() == 1:
                    fixed_count += 1
                    t = (val & -val).bit_length() - 1
                    conn = TILE_CONN[t]
                    r, c = divmod(idx, cols)
                    for d in (U, L):
                        if (conn & d) != 0:
                            dr, dc = DELTA[d]
                            n_idx = (r + dr) * cols + (c + dc)
                            ru, rv = find(idx), find(n_idx)
                            if ru == rv:
                                if fixed_count < total_tracks:
                                    early_cycle = True
                                    break
                            else:
                                parent[ru] = rv
                    if early_cycle:
                        break

            if early_cycle:
                continue

            res = dfs(nxt_state)
            if res is not None:
                return res

        return None

    solved = dfs(init_state)
    if solved is None:
        raise RuntimeError("No se encontró ciclo único válido.")

    return calc_time(cols, solved)

if __name__ == "__main__":
    input_path = Path("Day09_2026.txt")
    content = input_path.read_text(encoding="utf-8")

    print("Parte 1 (microsegundos):", solve_part1(content))
    print("Parte 2 (microsegundos):", solve_part2(content))