from pathlib import Path

input_path = Path("Day18_2023.txt")
lines = [l for l in input_path.read_text(encoding="utf-8").splitlines() if l.strip()]

DIR_MAP = {"R": (0, 1), "D": (1, 0), "L": (0, -1), "U": (-1, 0)}
HEX_DIRS = ["R", "D", "L", "U"]

def lagoon_area(steps: list[tuple[str, int]]) -> int:
    r, c = 0, 0
    perimeter = 0
    area2 = 0

    for d, length in steps:
        dr, dc = DIR_MAP[d]
        nr, nc = r + dr * length, c + dc * length
        area2 += c * nr - nc * r
        perimeter += length
        r, c = nr, nc

    return abs(area2) // 2 + perimeter // 2 + 1

p1_steps = []
p2_steps = []
for line in lines:
    d, num_s, hex_code = line.split()
    p1_steps.append((d, int(num_s)))
    code = hex_code.strip("(#)")
    p2_steps.append((HEX_DIRS[int(code[5])], int(code[:5], 16)))

print("Part 1:", lagoon_area(p1_steps))
print("Part 2:", lagoon_area(p2_steps))