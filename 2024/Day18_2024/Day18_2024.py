from collections import deque

INPUT_FILE = "Day18_2024.txt"
SIZE = 71 
FIRST_BYTES = 1024

falling: list[tuple[int, int]] = []
with open(INPUT_FILE, "r", encoding="utf-8") as f:
    for line in f:
        line = line.strip()
        if not line:
            continue
        x, y = map(int, line.split(","))
        falling.append((x, y))

def shortest_path(blocked_count: int) -> int | None:
    corrupted = set(falling[:blocked_count])
    start = (0, 0)
    goal = (SIZE - 1, SIZE - 1)
    if start in corrupted or goal in corrupted:
        return None

    q = deque([(0, 0, 0)])
    seen = {start}
    dirs = [(1, 0), (-1, 0), (0, 1), (0, -1)]

    while q:
        x, y, dist = q.popleft()
        if (x, y) == goal:
            return dist
        for dx, dy in dirs:
            nx, ny = x + dx, y + dy
            if 0 <= nx < SIZE and 0 <= ny < SIZE and (nx, ny) not in corrupted and (nx, ny) not in seen:
                seen.add((nx, ny))
                q.append((nx, ny, dist + 1))
    return None

part1 = shortest_path(min(FIRST_BYTES, len(falling)))

lo = min(FIRST_BYTES, len(falling))
hi = len(falling)
while lo < hi:
    mid = (lo + hi) // 2
    if shortest_path(mid) is not None:
        lo = mid + 1
    else:
        hi = mid

bx, by = falling[lo - 1]
part2 = f"{bx},{by}"

print("Part 1:", part1)
print("Part 2:", part2)