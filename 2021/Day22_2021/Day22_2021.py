import re
from pathlib import Path

pattern = re.compile(
    r"^(on|off)\s+x=(-?\d+)\.\.(-?\d+),y=(-?\d+)\.\.(-?\d+),z=(-?\d+)\.\.(-?\d+)$"
)

steps: list[tuple[bool, tuple[int, int, int, int, int, int]]] = []
for line in Path("Day22_2021.txt").read_text(encoding="utf-8").splitlines():
    if not line.strip():
        continue
    m = pattern.match(line.strip())
    assert m, f"Invalid line: {line}"
    is_on = m.group(1) == "on"
    x1, x2, y1, y2, z1, z2 = map(int, m.groups()[1:])
    steps.append((is_on, (x1, x2, y1, y2, z1, z2)))

def volume(box: tuple[int, int, int, int, int, int]) -> int:
    x1, x2, y1, y2, z1, z2 = box
    if x1 > x2 or y1 > y2 or z1 > z2:
        return 0
    return (x2 - x1 + 1) * (y2 - y1 + 1) * (z2 - z1 + 1)

def intersect(
    a: tuple[int, int, int, int, int, int],
    b: tuple[int, int, int, int, int, int],
):
    x1 = max(a[0], b[0])
    x2 = min(a[1], b[1])
    y1 = max(a[2], b[2])
    y2 = min(a[3], b[3])
    z1 = max(a[4], b[4])
    z2 = min(a[5], b[5])
    if x1 <= x2 and y1 <= y2 and z1 <= z2:
        return (x1, x2, y1, y2, z1, z2)
    return None

def subtract_box(
    base: tuple[int, int, int, int, int, int],
    cut: tuple[int, int, int, int, int, int],
) -> list[tuple[int, int, int, int, int, int]]:
    inter = intersect(base, cut)
    if inter is None:
        return [base]

    bx1, bx2, by1, by2, bz1, bz2 = base
    cx1, cx2, cy1, cy2, cz1, cz2 = inter
    pieces: list[tuple[int, int, int, int, int, int]] = []

    if bx1 <= cx1 - 1:
        pieces.append((bx1, cx1 - 1, by1, by2, bz1, bz2))
    if cx2 + 1 <= bx2:
        pieces.append((cx2 + 1, bx2, by1, by2, bz1, bz2))
    if by1 <= cy1 - 1:
        pieces.append((cx1, cx2, by1, cy1 - 1, bz1, bz2))
    if cy2 + 1 <= by2:
        pieces.append((cx1, cx2, cy2 + 1, by2, bz1, bz2))
    if bz1 <= cz1 - 1:
        pieces.append((cx1, cx2, cy1, cy2, bz1, cz1 - 1))
    if cz2 + 1 <= bz2:
        pieces.append((cx1, cx2, cy1, cy2, cz2 + 1, bz2))

    return pieces

def run_reboot(box_steps: list[tuple[bool, tuple[int, int, int, int, int, int]]]) -> int:
    active: list[tuple[int, int, int, int, int, int]] = []
    for is_on, box in box_steps:
        next_active: list[tuple[int, int, int, int, int, int]] = []
        for cur in active:
            next_active.extend(subtract_box(cur, box))
        if is_on:
            next_active.append(box)
        active = next_active
    return sum(volume(b) for b in active)

init_bounds = (-50, 50, -50, 50, -50, 50)
init_steps = []
for is_on, box in steps:
    clipped = intersect(box, init_bounds)
    if clipped is not None:
        init_steps.append((is_on, clipped))

part1 = run_reboot(init_steps)
part2 = run_reboot(steps)

print(f"Day 22 - Part 1: {part1}")
print(f"Day 22 - Part 2: {part2}")