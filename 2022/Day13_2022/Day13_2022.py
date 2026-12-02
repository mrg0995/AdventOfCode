from functools import cmp_to_key
import json
from pathlib import Path

def compare(left: int | list, right: int | list) -> int:
    if isinstance(left, int) and isinstance(right, int):
        if left < right:
            return -1
        if left > right:
            return 1
        return 0

    if isinstance(left, int):
        left = [left]
    if isinstance(right, int):
        right = [right]

    for a, b in zip(left, right):
        res = compare(a, b)
        if res != 0:
            return res

    if len(left) < len(right):
        return -1
    if len(left) > len(right):
        return 1
    return 0

def solve(data: str) -> tuple[int, int]:
    blocks = [b.strip() for b in data.strip().split("\n\n") if b.strip()]
    part1 = 0
    packets: list = []

    for idx, block in enumerate(blocks, start=1):
        l_str, r_str = block.splitlines()
        left = json.loads(l_str)
        right = json.loads(r_str)
        packets.extend([left, right])
        if compare(left, right) == -1:
            part1 += idx

    div1 = [[2]]
    div2 = [[6]]
    packets.extend([div1, div2])
    packets.sort(key=cmp_to_key(compare))

    i1 = packets.index(div1) + 1
    i2 = packets.index(div2) + 1
    return part1, i1 * i2

if __name__ == "__main__":
    raw = Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2022\input2022\Day13_2022.txt").read_text(encoding="utf-8")
    p1, p2 = solve(raw)
    print(f"Part 1: {p1} | Part 2: {p2}")