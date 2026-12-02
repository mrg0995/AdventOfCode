from pathlib import Path
import re

def parse_input(data: str) -> tuple[dict[int, list[str]], list[tuple[int, int, int]]]:
    stack_block, moves_block = data.split("\n\n", 1)
    rows = stack_block.splitlines()
    indices_line = rows[-1]
    stacks: dict[int, list[str]] = {}

    for col_idx, ch in enumerate(indices_line):
        if ch.isdigit():
            stack_num = int(ch)
            crates = []
            for r in reversed(rows[:-1]):
                if col_idx < len(r) and r[col_idx].isalpha():
                    crates.append(r[col_idx])
            stacks[stack_num] = crates

    moves = [
        tuple(map(int, m))
        for m in re.findall(r"move (\d+) from (\d+) to (\d+)", moves_block)
    ]
    return stacks, moves

def solve(data: str) -> tuple[str, str]:
    s1, moves = parse_input(data)
    for count, src, dst in moves:
        for _ in range(count):
            s1[dst].append(s1[src].pop())

    s2, _ = parse_input(data)
    for count, src, dst in moves:
        moved = s2[src][-count:]
        del s2[src][-count:]
        s2[dst].extend(moved)

    p1 = "".join(s1[k][-1] for k in sorted(s1) if s1[k])
    p2 = "".join(s2[k][-1] for k in sorted(s2) if s2[k])
    return p1, p2

if __name__ == "__main__":
    raw = Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2022\input2022\Day05_2022.txt").read_text(encoding="utf-8")
    p1, p2 = solve(raw)
    print(f"Part 1: {p1} | Part 2: {p2}")