import re

INPUT_FILE = "Day13_2024.txt"

with open(INPUT_FILE, "r", encoding="utf-8") as f:
    text = f.read()

machines = re.findall(
    r"Button A: X\+(\d+), Y\+(\d+)\s+"
    r"Button B: X\+(\d+), Y\+(\d+)\s+"
    r"Prize: X=(\d+), Y=(\d+)",
    text,
)

def solve_machine(ax: int, ay: int, bx: int, by: int, px: int, py: int, max_presses: int | None) -> int:
    det = ax * by - ay * bx
    if det == 0:
        return 0

    num_a = px * by - py * bx
    num_b = ax * py - ay * px

    if num_a % det != 0 or num_b % det != 0:
        return 0

    a = num_a // det
    b = num_b // det

    if a < 0 or b < 0:
        return 0
    if max_presses is not None and (a > max_presses or b > max_presses):
        return 0

    return 3 * a + b

part1 = 0
part2 = 0
offset = 10_000_000_000_000

for m in machines:
    ax, ay, bx, by, px, py = map(int, m)
    part1 += solve_machine(ax, ay, bx, by, px, py, 100)
    part2 += solve_machine(ax, ay, bx, by, px + offset, py + offset, None)

print("Part 1:", part1)
print("Part 2:", part2)