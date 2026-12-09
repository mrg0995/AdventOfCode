import math
from pathlib import Path
import re

PART2_OFFSET = 100_000_000_000_000

def parse_input(text: str) -> tuple[str, int, int]:
    seed_m = re.search(r"Seed:\s*(\S+)", text)
    start_m = re.search(r"Password start:\s*(\d+)", text)
    len_m = re.search(r"Password length:\s*(\d+)", text)

    if not (seed_m and start_m and len_m):
        raise ValueError("Formato de entrada no reconocido.")

    return seed_m.group(1), int(start_m.group(1)), int(len_m.group(1))

def find_step_for_pos(l0: int, pos: int) -> int:
    needed = pos - l0
    s = math.isqrt(2 * needed)
    while s * (s + 1) < 2 * needed:
        s += 1
    while s > 1 and (s - 1) * s >= 2 * needed:
        s -= 1
    return s

def get_char_at(seed: str, target_pos_1based: int) -> str:
    l0 = len(seed)
    pos = target_pos_1based

    while pos > l0:
        step = find_step_for_pos(l0, pos)
        prev_len = l0 + (step - 1) * step // 2
        offset = pos - prev_len
        pos = 2 * step - offset

    return seed[pos - 1]

def solve(text: str, start_offset: int = 0) -> str:
    seed, start, length = parse_input(text)
    actual_start = start + start_offset
    return "".join(get_char_at(seed, actual_start + i) for i in range(length))

if __name__ == "__main__":
    input_path = Path("Day08_2026.txt")
    content = input_path.read_text(encoding="utf-8")

    print("Parte 1:", solve(content, start_offset=0))
    print("Parte 2:", solve(content, start_offset=PART2_OFFSET))