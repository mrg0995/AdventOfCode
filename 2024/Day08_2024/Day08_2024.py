from collections import defaultdict

INPUT_FILE = "Day08_2024.txt"

with open(INPUT_FILE, "r", encoding="utf-8") as f:
    grid = [line.strip() for line in f if line.strip()]

rows = len(grid)
cols = len(grid[0])

antennas: dict[str, list[tuple[int, int]]] = defaultdict(list)
for r in range(rows):
    for c in range(cols):
        ch = grid[r][c]
        if ch != ".":
            antennas[ch].append((r, c))

def in_bounds(r: int, c: int) -> bool:
    return 0 <= r < rows and 0 <= c < cols

antinodes_p1: set[tuple[int, int]] = set()
antinodes_p2: set[tuple[int, int]] = set()

for coords in antennas.values():
    n = len(coords)
    for i in range(n):
        for j in range(i + 1, n):
            r1, c1 = coords[i]
            r2, c2 = coords[j]
            dr = r2 - r1
            dc = c2 - c1

            a1 = (r1 - dr, c1 - dc)
            a2 = (r2 + dr, c2 + dc)
            if in_bounds(*a1):
                antinodes_p1.add(a1)
            if in_bounds(*a2):
                antinodes_p1.add(a2)

            k = 0
            while in_bounds(r1 - k * dr, c1 - k * dc):
                antinodes_p2.add((r1 - k * dr, c1 - k * dc))
                k += 1

            k = 0
            while in_bounds(r2 + k * dr, c2 + k * dc):
                antinodes_p2.add((r2 + k * dr, c2 + k * dc))
                k += 1

print("Part 1:", len(antinodes_p1))
print("Part 2:", len(antinodes_p2))