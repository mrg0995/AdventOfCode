from collections import deque
from pathlib import Path

input_path = Path("Day16_2023.txt")
grid = [l for l in input_path.read_text(encoding="utf-8").splitlines() if l.strip()]

rows, cols = len(grid), len(grid[0])

def energized_count(start_r: int, start_c: int, dr: int, dc: int) -> int:
    seen = set()
    q = deque([(start_r, start_c, dr, dc)])

    while q:
        r, c, d_r, d_c = q.popleft()
        nr, nc = r + d_r, c + d_c
        if not (0 <= nr < rows and 0 <= nc < cols):
            continue

        ch = grid[nr][nc]
        next_dirs = []
        if ch == "." or (ch == "-" and d_r == 0) or (ch == "|" and d_c == 0):
            next_dirs.append((d_r, d_c))
        elif ch == "/":
            next_dirs.append((-d_c, -d_r))
        elif ch == "\\":
            next_dirs.append((d_c, d_r))
        elif ch == "|":
            next_dirs.extend([(-1, 0), (1, 0)])
        elif ch == "-":
            next_dirs.extend([(0, -1), (0, 1)])

        for ndr, ndc in next_dirs:
            state = (nr, nc, ndr, ndc)
            if state not in seen:
                seen.add(state)
                q.append(state)

    return len({(r, c) for r, c, _, _ in seen})

part1 = energized_count(0, -1, 0, 1)

starts = (
    [(r, -1, 0, 1) for r in range(rows)]
    + [(r, cols, 0, -1) for r in range(rows)]
    + [(-1, c, 1, 0) for c in range(cols)]
    + [(rows, c, -1, 0) for c in range(cols)]
)
part2 = max(energized_count(*s) for s in starts)

print("Part 1:", part1)
print("Part 2:", part2)