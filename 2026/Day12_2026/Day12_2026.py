import heapq
from collections import deque
import re
from pathlib import Path

def parse_input(text):
    rooms = {}
    blocks = re.split(r'Room "([^"]+)":', text.strip())
    for i in range(1, len(blocks), 2):
        name = blocks[i].strip()
        parts = [p.strip().splitlines() for p in blocks[i+1].strip().split('\n\n') if p.strip()]
        rec_grid = [line.strip() for line in parts[0]]
        mun_grid = [line.strip() for line in parts[1]]
        rooms[name] = (rec_grid, mun_grid)
    return rooms

def compute_mundane_distances(grid):
    R, C = len(grid), len(grid[0])
    doors = {}
    for c in range(C):
        if grid[0][c] == '.': doors[0] = (0, c)
        if grid[R-1][c] == '.': doors[1] = (R-1, c)
    for r in range(R):
        if grid[r][0] == '.': doors[2] = (r, 0)
        if grid[r][C-1] == '.': doors[3] = (r, C-1)

    INF = float('inf')
    dist_matrix = [[INF]*4 for _ in range(4)]

    for start_dir, start_pos in doors.items():
        q = deque([(start_pos[0], start_pos[1], 0)])
        visited = {start_pos: 0}
        while q:
            r, c, d = q.popleft()
            for dr, dc in [(-1,0), (1,0), (0,-1), (0,1)]:
                nr, nc = r + dr, c + dc
                if 0 <= nr < R and 0 <= nc < C and grid[nr][nc] == '.':
                    if (nr, nc) not in visited:
                        visited[(nr, nc)] = d + 1
                        q.append((nr, nc, d + 1))
        for end_dir, end_pos in doors.items():
            if end_pos in visited:
                dist_matrix[start_dir][end_dir] = visited[end_pos]
    return dist_matrix

def expand_level(rooms, prev_dists):
    next_dists = {}
    DIRS = [(-1, 0, 1), (1, 0, 0), (0, -1, 3), (0, 1, 2)]

    for name, (rec_grid, _) in rooms.items():
        R, C = len(rec_grid), len(rec_grid[0])
        INF = float('inf')
        dist_matrix = [[INF]*4 for _ in range(4)]

        for start_dir in range(4):
            pq = []
            visited = {}
            
            if start_dir == 0:
                starts = [(0, c, 0) for c in range(C)]
            elif start_dir == 1:
                starts = [(R-1, c, 1) for c in range(C)]
            elif start_dir == 2:
                starts = [(r, 0, 2) for r in range(R)]
            else:
                starts = [(r, C-1, 3) for r in range(R)]

            for r, c, d_side in starts:
                state = (r, c, d_side)
                visited[state] = 0
                heapq.heappush(pq, (0, r, c, d_side))

            while pq:
                cost, r, c, side = heapq.heappop(pq)
                if cost > visited.get((r, c, side), INF):
                    continue

                room_type = rec_grid[r][c]
                internal_costs = prev_dists[room_type][side]

                for next_side in range(4):
                    if internal_costs[next_side] < INF:
                        new_cost = cost + internal_costs[next_side]
                        state = (r, c, next_side)
                        if new_cost < visited.get(state, INF):
                            visited[state] = new_cost
                            heapq.heappush(pq, (new_cost, r, c, next_side))

                dr, dc, opp_side = DIRS[side]
                nr, nc = r + dr, c + dc
                if 0 <= nr < R and 0 <= nc < C:
                    state = (nr, nc, opp_side)
                    if cost + 1 < visited.get(state, INF):
                        visited[state] = cost + 1
                        heapq.heappush(pq, (cost + 1, nr, nc, opp_side))

            for r, c, side in visited:
                if r == 0 and side == 0:
                    dist_matrix[start_dir][0] = min(dist_matrix[start_dir][0], visited[(r, c, side)])
                if r == R - 1 and side == 1:
                    dist_matrix[start_dir][1] = min(dist_matrix[start_dir][1], visited[(r, c, side)])
                if c == 0 and side == 2:
                    dist_matrix[start_dir][2] = min(dist_matrix[start_dir][2], visited[(r, c, side)])
                if c == C - 1 and side == 3:
                    dist_matrix[start_dir][3] = min(dist_matrix[start_dir][3], visited[(r, c, side)])

        next_dists[name] = dist_matrix
    return next_dists

def solve_from_file(file_path, expansions=8):
    path = Path(file_path)
    if not path.exists():
        raise FileNotFoundError(f"No se encontró el archivo en: {path.resolve()}")
        
    puzzle_input = path.read_text(encoding="utf-8")
    rooms = parse_input(puzzle_input)
    dists = {name: compute_mundane_distances(mun) for name, (_, mun) in rooms.items()}
    
    for _ in range(expansions + 1):
        dists = expand_level(rooms, dists)
        
    return dists['T'][2][3]

if __name__ == "__main__":
    ruta_archivo = "Day12_2026.txt"
    
    resultado = solve_from_file(ruta_archivo, expansions=8)
    print(f"Pasos mínimos (8 expansiones): {resultado}")