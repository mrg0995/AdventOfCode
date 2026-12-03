import re
from pathlib import Path
from scipy.optimize import LinearConstraint, milp

def parse_line(line: str):
    diagram = re.search(r"\[([.#]+)\]", line).group(1)
    target_mask = sum(1 << i for i, ch in enumerate(diagram) if ch == "#")

    buttons = [
        tuple(int(x) for x in grp.split(","))
        for grp in re.findall(r"\(([0-9,]+)\)", line)
    ]
    button_masks = [sum(1 << idx for idx in btn) for btn in buttons]

    joltage = [
        int(x) for x in re.search(r"\{([0-9,]+)\}", line).group(1).split(",")
    ]
    return len(diagram), target_mask, buttons, button_masks, joltage

def min_presses_part1(target_mask: int, button_masks: list[int]) -> int:
    n = len(button_masks)
    best = float("inf")
    for comb in range(1 << n):
        presses = comb.bit_count()
        if presses >= best:
            continue
        state = 0
        for i in range(n):
            if (comb >> i) & 1:
                state ^= button_masks[i]
        if state == target_mask:
            best = presses
    return int(best)

def min_presses_part2(num_lights: int, buttons: list[tuple[int, ...]], joltage: list[int]) -> int:
    num_buttons = len(buttons)
    A = [[0] * num_buttons for _ in range(num_lights)]
    for c, btn in enumerate(buttons):
        for r in btn:
            if r < num_lights:
                A[r][c] = 1

    c_obj = [1.0] * num_buttons
    integrality = [1] * num_buttons
    constraints = LinearConstraint(A, lb=joltage, ub=joltage)

    res = milp(c=c_obj, integrality=integrality, constraints=constraints)
    if not res.success:
        raise ValueError("No se encontró solución entera para la máquina")
    return round(sum(res.x))

def solve(text: str) -> tuple[int, int]:
    total_p1 = 0
    total_p2 = 0
    for line in text.strip().splitlines():
        if not line.strip():
            continue
        num_lights, target_mask, buttons, button_masks, joltage = parse_line(line)
        total_p1 += min_presses_part1(target_mask, button_masks)
        total_p2 += min_presses_part2(num_lights, buttons, joltage)
    return total_p1, total_p2

if __name__ == "__main__":
    input_path = Path(__file__).resolve().parent / "Day10_2025.txt"
    data = input_path.read_text(encoding="utf-8")
    p1, p2 = solve(data)
    print("Parte 1:", p1)
    print("Parte 2:", p2)