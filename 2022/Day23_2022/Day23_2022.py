from collections import Counter, defaultdict
from pathlib import Path

ALL_ADJ = [
    (-1, -1), (-1, 0), (-1, 1),
    (0, -1),           (0, 1),
    (1, -1),  (1, 0),  (1, 1),
]

RULES = [
    [(-1, -1), (-1, 0), (-1, 1)], 
    [(1, -1), (1, 0), (1, 1)],    
    [(-1, -1), (0, -1), (1, -1)],
    [(-1, 1), (0, 1), (1, 1)],
]
DELTAS = [(-1, 0), (1, 0), (0, -1), (0, 1)]

def parse_elves(data: str) -> set[tuple[int, int]]:
    elves: set[tuple[int, int]] = set()
    for r, line in enumerate(data.splitlines()):
        for c, ch in enumerate(line.strip()):
            if ch == "#":
                elves.add((r, c))
    return elves

def simulate_round(elves: set[tuple[int, int]], rule_offset: int) -> tuple[set[tuple[int, int]], bool]:
    proposals: dict[tuple[int, int], tuple[int, int]] = {}
    dest_counts: Counter[tuple[int, int]] = Counter()

    for r, c in elves:
        if all((r + dr, c + dc) not in elves for dr, dc in ALL_ADJ):
            continue
        for k in range(4):
            idx = (rule_offset + k) % 4
            if all((r + dr, c + dc) not in elves for dr, dc in RULES[idx]):
                ndr, ndc = DELTAS[idx]
                dest = (r + ndr, c + ndc)
                proposals[(r, c)] = dest
                dest_counts[dest] += 1
                break

    next_elves: set[tuple[int, int]] = set()
    moved = False
    for r, c in elves:
        dest = proposals.get((r, c))
        if dest is not None and dest_counts[dest] == 1:
            next_elves.add(dest)
            moved = True
        else:
            next_elves.add((r, c))

    return next_elves, moved

def empty_tiles(elves: set[tuple[int, int]]) -> int:
    min_r = min(r for r, _ in elves)
    max_r = max(r for r, _ in elves)
    min_c = min(c for _, c in elves)
    max_c = max(c for _, c in elves)
    return (max_r - min_r + 1) * (max_c - min_c + 1) - len(elves)

def solve(data: str) -> tuple[int, int]:
    elves = parse_elves(data)
    part1 = 0
    rnd = 0
    while True:
        elves, moved = simulate_round(elves, rnd)
        rnd += 1
        if rnd == 10:
            part1 = empty_tiles(elves)
        if not moved:
            return part1, rnd

if __name__ == "__main__":
    raw = Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2022\input2022\Day23_2022.txt").read_text(encoding="utf-8")
    p1, p2 = solve(raw)
    print(f"Part 1: {p1} | Part 2: {p2}")