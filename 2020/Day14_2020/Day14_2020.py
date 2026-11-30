import re
from itertools import product
from pathlib import Path

lines = [l for l in Path("Day14_2020.txt").read_text().splitlines() if l]
mem1: dict[int, int] = {}
mem2: dict[int, int] = {}
mask = ""

for line in lines:
    if line.startswith("mask = "):
        mask = line.split(" = ", 1)[1]
    else:
        m = re.match(r"mem\[(\d+)\] = (\d+)", line)
        addr, val = int(m.group(1)), int(m.group(2))

        or_m = int(mask.replace("X", "0"), 2)
        and_m = int(mask.replace("X", "1"), 2)
        mem1[addr] = (val | or_m) & and_m

        base_addr = addr | int(mask.replace("X", "0"), 2)
        x_bits = [35 - i for i, ch in enumerate(mask) if ch == "X"]
        clear_x_mask = ~sum(1 << b for b in x_bits)
        fixed = base_addr & clear_x_mask
        for comb in product((0, 1), repeat=len(x_bits)):
            a = fixed
            for bit_pos, bit_val in zip(x_bits, comb):
                if bit_val:
                    a |= 1 << bit_pos
            mem2[a] = val

print("Parte 1:", sum(mem1.values()))
print("Parte 2:", sum(mem2.values()))
