import re

INPUT_FILE = "Day14_2024.txt"
WIDTH = 101
HEIGHT = 103

robots: list[tuple[int, int, int, int]] = []
with open(INPUT_FILE, "r", encoding="utf-8") as f:
    for line in f:
        m = re.findall(r"-?\d+", line)
        if len(m) == 4:
            px, py, vx, vy = map(int, m)
            robots.append((px, py, vx, vy))

def positions_at(sec: int) -> list[tuple[int, int]]:
    return [
        ((px + vx * sec) % WIDTH, (py + vy * sec) % HEIGHT)
        for px, py, vx, vy in robots
    ]

def safety_factor(pts: list[tuple[int, int]]) -> int:
    mid_x = WIDTH // 2
    mid_y = HEIGHT // 2
    q1 = q2 = q3 = q4 = 0
    for x, y in pts:
        if x == mid_x or y == mid_y:
            continue
        if x < mid_x and y < mid_y:
            q1 += 1
        elif x > mid_x and y < mid_y:
            q2 += 1
        elif x < mid_x and y > mid_y:
            q3 += 1
        else:
            q4 += 1
    return q1 * q2 * q3 * q4

part1 = safety_factor(positions_at(100))

best_sec = 0
best_sf = float("inf")
for sec in range(WIDTH * HEIGHT):
    pts = positions_at(sec)
    sf = safety_factor(pts)
    if sf < best_sf:
        best_sf = sf
        best_sec = sec

part2 = best_sec

print("Part 1:", part1)
print("Part 2:", part2)