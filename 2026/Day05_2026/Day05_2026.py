from pathlib import Path
import re

MAX_VALUE = 9999

def apply_button(val: int, btn: str, max_val: int | None = None) -> int:
    inner = btn[1:-1]

    if inner == "oct":
        nxt = int(oct(val)[2:])
    elif inner == "bksp":
        s = str(val)
        nxt = 0 if len(s) <= 1 else int(s[:-1])
    elif "->" in inner:
        a, b = inner.split("->", 1)
        nxt = int(str(val).replace(a, b))
    elif inner.startswith("*"):
        nxt = val * int(inner[1:])
    elif inner.startswith("/"):
        nxt = val // int(inner[1:])
    else:
        nxt = int(inner) if val == 0 else int(str(val) + inner)

    if max_val is not None and nxt > max_val:
        return val
    return nxt

def solve(
    text: str, max_presses: int | None = None, max_val: int | None = None
) -> int:
    buttons = re.findall(r"\[[^\]]+\]", text)
    if not buttons:
        raise ValueError("No se encontraron botones con formato [A] en el input.")

    reachable = {0}
    frontier = {0}
    steps = 0

    while frontier and (max_presses is None or steps < max_presses):
        next_frontier = set()
        for val in frontier:
            for btn in buttons:
                nxt = apply_button(val, btn, max_val=max_val)
                if nxt not in reachable:
                    reachable.add(nxt)
                    next_frontier.add(nxt)
        frontier = next_frontier
        steps += 1

    return sum(reachable)

def solve_part1(text: str) -> int:
    return solve(text, max_presses=3, max_val=None)

def solve_part2(text: str) -> int:
    return solve(text, max_presses=None, max_val=MAX_VALUE)

if __name__ == "__main__":
    input_path = Path("Day05_2026.txt")
    content = input_path.read_text(encoding="utf-8")

    print("Parte 1:", solve_part1(content))
    print("Parte 2:", solve_part2(content))