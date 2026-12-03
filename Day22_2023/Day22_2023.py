from collections import deque
from pathlib import Path

input_path = Path("Day22_2023.txt")
lines = [l for l in input_path.read_text(encoding="utf-8").splitlines() if l.strip()]

bricks = []
for line in lines:
    a, b = line.split("~")
    x1, y1, z1 = map(int, a.split(","))
    x2, y2, z2 = map(int, b.split(","))
    bricks.append([min(x1, x2), min(y1, y2), min(z1, z2), max(x1, x2), max(y1, y2), max(z1, z2)])

bricks.sort(key=lambda br: br[2])

def overlaps_xy(a, b) -> bool:
    return max(a[0], b[0]) <= min(a[3], b[3]) and max(a[1], b[1]) <= min(a[4], b[4])

for i, br in enumerate(bricks):
    max_z = 1
    for j in range(i):
        if overlaps_xy(br, bricks[j]):
            max_z = max(max_z, bricks[j][5] + 1)
    dz = br[2] - max_z
    br[2] -= dz
    br[5] -= dz

bricks.sort(key=lambda br: br[2])
n = len(bricks)
supports = [set() for _ in range(n)]
supported_by = [set() for _ in range(n)]

for j in range(n):
    for i in range(j):
        if overlaps_xy(bricks[i], bricks[j]) and bricks[j][2] == bricks[i][5] + 1:
            supports[i].add(j)
            supported_by[j].add(i)

part1 = sum(
    1 for i in range(n)
    if all(len(supported_by[j]) >= 2 for j in supports[i])
)

part2 = 0
for i in range(n):
    q = deque(j for j in supports[i] if len(supported_by[j]) == 1)
    fallen = set(q)
    fallen.add(i)
    while q:
        cur = q.popleft()
        for nxt in supports[cur]:
            if nxt not in fallen and supported_by[nxt].issubset(fallen):
                fallen.add(nxt)
                q.append(nxt)
    part2 += len(fallen) - 1

print("Part 1:", part1)
print("Part 2:", part2)