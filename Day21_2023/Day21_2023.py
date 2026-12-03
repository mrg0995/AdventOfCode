from collections import deque
from pathlib import Path

input_path = Path("Day21_2023.txt")
grid = [l for l in input_path.read_text(encoding="utf-8").splitlines() if l.strip()]

rows, cols = len(grid), len(grid[0])
start = next((r, c) for r in range(rows) for c in range(cols) if grid[r][c] == "S")

def reachable_in_steps(max_steps: int) -> int:
    visited = {(start[0], start[1]): 0}
    q = deque([(start[0], start[1], 0)])
    target_parity = max_steps % 2
    count = 0

    while q:
        r, c, dist = q.popleft()
        if dist % 2 == target_parity:
            count += 1
        if dist == max_steps:
            continue

        for dr, dc in [(-1, 0), (1, 0), (0, -1), (0, 1)]:
            nr, nc = r + dr, c + dc
            if grid[nr % rows][nc % cols] != "#" and (nr, nc) not in visited:
                visited[(nr, nc)] = dist + 1
                q.append((nr, nc, dist + 1))

    return count

part1 = reachable_in_steps(64)

n = rows
rem = 26501365 % n
y0 = reachable_in_steps(rem)
y1 = reachable_in_steps(rem + n)
y2 = reachable_in_steps(rem + 2 * n)

c = y0
a = (y2 - 2 * y1 + y0) // 2
b = y1 - y0 - a
k = 26501365 // n
part2 = a * k * k + b * k + c

print("Part 1:", part1)
print("Part 2:", part2)