from collections import deque
from pathlib import Path

NEIGHBORS = [
    (1, 0, 0), (-1, 0, 0),
    (0, 1, 0), (0, -1, 0),
    (0, 0, 1), (0, 0, -1),
]

def solve(data: str) -> tuple[int, int]:
    cubes: set[tuple[int, int, int]] = set()
    for line in data.splitlines():
        if line.strip():
            x, y, z = map(int, line.split(","))
            cubes.add((x, y, z))

    part1 = 0
    for x, y, z in cubes:
        for dx, dy, dz in NEIGHBORS:
            if (x + dx, y + dy, z + dz) not in cubes:
                part1 += 1

    min_x = min(c[0] for c in cubes) - 1
    max_x = max(c[0] for c in cubes) + 1
    min_y = min(c[1] for c in cubes) - 1
    max_y = max(c[1] for c in cubes) + 1
    min_z = min(c[2] for c in cubes) - 1
    max_z = max(c[2] for c in cubes) + 1

    start = (min_x, min_y, min_z)
    exterior: set[tuple[int, int, int]] = {start}
    q = deque([start])

    while q:
        cx, cy, cz = q.popleft()
        for dx, dy, dz in NEIGHBORS:
            nx, ny, nz = cx + dx, cy + dy, cz + dz
            if (
                min_x <= nx <= max_x
                and min_y <= ny <= max_y
                and min_z <= nz <= max_z
                and (nx, ny, nz) not in cubes
                and (nx, ny, nz) not in exterior
            ):
                exterior.add((nx, ny, nz))
                q.append((nx, ny, nz))

    part2 = 0
    for x, y, z in cubes:
        for dx, dy, dz in NEIGHBORS:
            if (x + dx, y + dy, z + dz) in exterior:
                part2 += 1

    return part1, part2

if __name__ == "__main__":
    raw = Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2022\input2022\Day18_2022.txt").read_text(encoding="utf-8")
    p1, p2 = solve(raw)
    print(f"Part 1: {p1} | Part 2: {p2}")