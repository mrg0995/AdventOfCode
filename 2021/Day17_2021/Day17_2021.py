import re
from pathlib import Path

text = Path("Day17_2021.txt").read_text(encoding="utf-8").strip()
m = re.search(r"x=(-?\d+)\.\.(-?\d+),\s*y=(-?\d+)\.\.(-?\d+)", text)
assert m, f"Invalid target format: {text}"
x_min, x_max, y_min, y_max = map(int, m.groups())

def simulates_hit(vx: int, vy: int) -> tuple[bool, int]:
    x = y = 0
    peak_y = 0
    while x <= x_max and y >= y_min:
        x += vx
        y += vy
        if y > peak_y:
            peak_y = y
        if x_min <= x <= x_max and y_min <= y <= y_max:
            return True, peak_y
        if vx > 0:
            vx -= 1
        elif vx < 0:
            vx += 1
        vy -= 1
    return False, peak_y

best_y = 0
hits = 0

vx_lo = 0 if x_min <= 0 else 1
vx_hi = max(abs(x_min), abs(x_max))
vy_lo = y_min
vy_hi = max(abs(y_min), abs(y_max)) + 1

for vx in range(vx_lo, vx_hi + 1):
    for vy in range(vy_lo, vy_hi + 1):
        ok, peak = simulates_hit(vx, vy)
        if ok:
            hits += 1
            if peak > best_y:
                best_y = peak

print(f"Day 17 - Part 1: {best_y}")
print(f"Day 17 - Part 2: {hits}")