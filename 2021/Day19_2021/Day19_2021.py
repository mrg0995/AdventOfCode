from collections import Counter
from pathlib import Path

raw = Path("Day19_2021.txt").read_text(encoding="utf-8").replace("\r\n", "\n").strip()
blocks = raw.split("\n\n")

scanners: list[list[tuple[int, int, int]]] = []
for block in blocks:
    pts = []
    for line in block.splitlines()[1:]:
        if line.strip():
            x, y, z = map(int, line.strip().split(","))
            pts.append((x, y, z))
    scanners.append(pts)

def orientations(pt: tuple[int, int, int]):
    x, y, z = pt
    yield (x, y, z)
    yield (x, -z, y)
    yield (x, -y, -z)
    yield (x, z, -y)

    yield (-x, -y, z)
    yield (-x, -z, -y)
    yield (-x, y, -z)
    yield (-x, z, y)

    yield (y, z, x)
    yield (y, -x, z)
    yield (y, -z, -x)
    yield (y, x, -z)

    yield (-y, -z, x)
    yield (-y, x, z)
    yield (-y, z, -x)
    yield (-y, -x, -z)

    yield (z, x, y)
    yield (z, -y, x)
    yield (z, -x, -y)
    yield (z, y, -x)

    yield (-z, -x, y)
    yield (-z, y, x)
    yield (-z, x, -y)
    yield (-z, -y, -x)

def all_rotations(pts: list[tuple[int, int, int]]) -> list[list[tuple[int, int, int]]]:
    rotated = [[] for _ in range(24)]
    for p in pts:
        for idx, rp in enumerate(orientations(p)):
            rotated[idx].append(rp)
    return rotated

aligned_beacons: set[tuple[int, int, int]] = set(scanners[0])
scanner_positions: list[tuple[int, int, int]] = [(0, 0, 0)]
remaining = [all_rotations(s) for s in scanners[1:]]

while remaining:
    matched_idx = None
    for idx, rot_sets in enumerate(remaining):
        found = False
        for rot_pts in rot_sets:
            shift_counts: Counter[tuple[int, int, int]] = Counter()
            for ax, ay, az in aligned_beacons:
                for bx, by, bz in rot_pts:
                    shift_counts[(ax - bx, ay - by, az - bz)] += 1
            for (dx, dy, dz), cnt in shift_counts.items():
                if cnt >= 12:
                    scanner_positions.append((dx, dy, dz))
                    for bx, by, bz in rot_pts:
                        aligned_beacons.add((bx + dx, by + dy, bz + dz))
                    found = True
                    break
            if found:
                break
        if found:
            matched_idx = idx
            break
    assert matched_idx is not None, "Could not align remaining scanners"
    remaining.pop(matched_idx)

max_manhattan = 0
for i in range(len(scanner_positions)):
    x1, y1, z1 = scanner_positions[i]
    for j in range(i + 1, len(scanner_positions)):
        x2, y2, z2 = scanner_positions[j]
        dist = abs(x1 - x2) + abs(y1 - y2) + abs(z1 - z2)
        if dist > max_manhattan:
            max_manhattan = dist

print(f"Day 19 - Part 1: {len(aligned_beacons)}")
print(f"Day 19 - Part 2: {max_manhattan}")