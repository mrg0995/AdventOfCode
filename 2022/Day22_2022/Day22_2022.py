from pathlib import Path
import re

DELTAS = [(0, 1), (1, 0), (0, -1), (-1, 0)]

def parse_map(data: str) -> tuple[dict[tuple[int, int], str], list[str | int]]:
    board_raw, path_raw = data.split("\n\n", 1)
    lines = board_raw.splitlines()
    grid: dict[tuple[int, int], str] = {}
    for r, line in enumerate(lines):
        for c, ch in enumerate(line):
            if ch in (".", "#"):
                grid[(r, c)] = ch

    tokens: list[str | int] = []
    for tok in re.findall(r"\d+|[LR]", path_raw.strip()):
        tokens.append(int(tok) if tok.isdigit() else tok)
    return grid, tokens

def step_flat(grid: dict[tuple[int, int], str], r: int, c: int, f: int) -> tuple[int, int, int]:
    dr, dc = DELTAS[f]
    nr, nc = r + dr, c + dc
    if (nr, nc) not in grid:
        if f == 0:
            nc = min(cc for rr, cc in grid if rr == r)
        elif f == 2:
            nc = max(cc for rr, cc in grid if rr == r)
        elif f == 1:
            nr = min(rr for rr, cc in grid if cc == c)
        elif f == 3:
            nr = max(rr for rr, cc in grid if cc == c)
    if grid[(nr, nc)] == "#":
        return r, c, f
    return nr, nc, f

def step_cube(grid: dict[tuple[int, int], str], r: int, c: int, f: int) -> tuple[int, int, int]:
    dr, dc = DELTAS[f]
    nr, nc, nf = r + dr, c + dc, f
    if (nr, nc) not in grid:
        br, bc = r // 50, c // 50
        pr, pc = r % 50, c % 50
        if (br, bc, f) == (0, 1, 2):
            nr, nc, nf = 149 - pr, 0, 0
        elif (br, bc, f) == (0, 1, 3): 
            nr, nc, nf = 150 + pc, 0, 0
        elif (br, bc, f) == (0, 2, 3):  
            nr, nc, nf = 199, pc, 3
        elif (br, bc, f) == (0, 2, 0):
            nr, nc, nf = 149 - pr, 99, 2
        elif (br, bc, f) == (0, 2, 1):   
            nr, nc, nf = 50 + pc, 99, 2
        elif (br, bc, f) == (1, 1, 2):   
            nr, nc, nf = 100, pr, 1
        elif (br, bc, f) == (1, 1, 0):  
            nr, nc, nf = 49, 100 + pr, 3
        elif (br, bc, f) == (2, 0, 3):   
            nr, nc, nf = 50 + pc, 50, 0
        elif (br, bc, f) == (2, 0, 2):   
            nr, nc, nf = 49 - pr, 50, 0
        elif (br, bc, f) == (2, 1, 0):  
            nr, nc, nf = 49 - pr, 149, 2
        elif (br, bc, f) == (2, 1, 1):   
            nr, nc, nf = 150 + pc, 49, 2
        elif (br, bc, f) == (3, 0, 0):
            nr, nc, nf = 149, 50 + pr, 3
        elif (br, bc, f) == (3, 0, 1):
            nr, nc, nf = 0, 100 + pc, 1
        elif (br, bc, f) == (3, 0, 2):
            nr, nc, nf = 0, 50 + pr, 1

    if grid[(nr, nc)] == "#":
        return r, c, f
    return nr, nc, nf

def run_walk(grid: dict[tuple[int, int], str], tokens: list[str | int], use_cube: bool) -> int:
    start_c = min(c for r, c in grid if r == 0 and grid[(r, c)] == ".")
    r, c, f = 0, start_c, 0
    step_fn = step_cube if use_cube else step_flat

    for tok in tokens:
        if tok == "L":
            f = (f - 1) % 4
        elif tok == "R":
            f = (f + 1) % 4
        else:
            for _ in range(tok):
                r, c, f = step_fn(grid, r, c, f)

    return 1000 * (r + 1) + 4 * (c + 1) + f

def solve(data: str) -> tuple[int, int]:
    grid, tokens = parse_map(data)
    return run_walk(grid, tokens, False), run_walk(grid, tokens, True)

if __name__ == "__main__":
    raw = Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2022\input2022\Day22_2022.txt").read_text(encoding="utf-8")
    p1, p2 = solve(raw)
    print(f"Part 1: {p1} | Part 2: {p2}")