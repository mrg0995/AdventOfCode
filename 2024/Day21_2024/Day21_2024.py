from functools import lru_cache

INPUT_FILE = "Day21_2024.txt"

with open(INPUT_FILE, "r", encoding="utf-8") as f:
    codes = [line.strip() for line in f if line.strip()]

NUM_PAD = {
    "7": (0, 0), "8": (0, 1), "9": (0, 2),
    "4": (1, 0), "5": (1, 1), "6": (1, 2),
    "1": (2, 0), "2": (2, 1), "3": (2, 2),
                 "0": (3, 1), "A": (3, 2),
}
NUM_GAP = (3, 0)

DIR_PAD = {
                 "^": (0, 1), "A": (0, 2),
    "<": (1, 0), "v": (1, 1), ">": (1, 2),
}
DIR_GAP = (0, 0)

def pad_sequences(start_pos: tuple[int, int], target_pos: tuple[int, int], gap: tuple[int, int]) -> list[str]:
    r1, c1 = start_pos
    r2, c2 = target_pos
    dr = r2 - r1
    dc = c2 - c1

    vert = ("v" if dr > 0 else "^") * abs(dr)
    horiz = (">" if dc > 0 else "<") * abs(dc)

    if dr == 0 and dc == 0:
        return ["A"]

    candidates: set[str] = set()

    valid_vh = True
    cur_r, cur_c = r1, c1
    for _ in range(abs(dr)):
        cur_r += 1 if dr > 0 else -1
        if (cur_r, cur_c) == gap:
            valid_vh = False
    for _ in range(abs(dc)):
        cur_c += 1 if dc > 0 else -1
        if (cur_r, cur_c) == gap:
            valid_vh = False
    if valid_vh:
        candidates.add(vert + horiz + "A")

    valid_hv = True
    cur_r, cur_c = r1, c1
    for _ in range(abs(dc)):
        cur_c += 1 if dc > 0 else -1
        if (cur_r, cur_c) == gap:
            valid_hv = False
    for _ in range(abs(dr)):
        cur_r += 1 if dr > 0 else -1
        if (cur_r, cur_c) == gap:
            valid_hv = False
    if valid_hv:
        candidates.add(horiz + vert + "A")

    return list(candidates)

@lru_cache(maxsize=None)
def dir_cost(seq: str, depth: int) -> int:
    if depth == 0:
        return len(seq)
    total = 0
    cur = DIR_PAD["A"]
    for ch in seq:
        nxt = DIR_PAD[ch]
        total += min(dir_cost(sub, depth - 1) for sub in pad_sequences(cur, nxt, DIR_GAP))
        cur = nxt
    return total

def code_complexity(code: str, num_dir_robots: int) -> int:
    total = 0
    cur = NUM_PAD["A"]
    for ch in code:
        nxt = NUM_PAD[ch]
        total += min(dir_cost(sub, num_dir_robots) for sub in pad_sequences(cur, nxt, NUM_GAP))
        cur = nxt
    numeric_val = int("".join(ch for ch in code if ch.isdigit()))
    return total * numeric_val

part1 = sum(code_complexity(code, 2) for code in codes)
part2 = sum(code_complexity(code, 25) for code in codes)

print("Part 1:", part1)
print("Part 2:", part2)