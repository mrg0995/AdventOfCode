from pathlib import Path

lines = [
    line.strip()
    for line in Path("Day24_2021.txt").read_text(encoding="utf-8").splitlines()
    if line.strip()
]

blocks: list[tuple[int, int, int]] = []
for i in range(0, len(lines), 18):
    chunk = lines[i : i + 18]
    div_z = int(chunk[4].split()[2])
    add_x = int(chunk[5].split()[2])
    add_y = int(chunk[15].split()[2])
    blocks.append((div_z, add_x, add_y))

constraints: list[tuple[int, int, int]] = []
stack: list[tuple[int, int]] = []

for idx, (div_z, add_x, add_y) in enumerate(blocks):
    if div_z == 1:
        stack.append((idx, add_y))
    elif div_z == 26:
        prev_idx, prev_add_y = stack.pop()
        offset = prev_add_y + add_x
        constraints.append((prev_idx, idx, offset))
    else:
        raise ValueError(f"Unexpected div_z: {div_z}")

digits_max = [0] * 14
digits_min = [0] * 14

for i, j, offset in constraints:
    best_pair_max = None
    for di in range(1, 10):
        dj = di + offset
        if 1 <= dj <= 9:
            cand = di * 10 + dj
            if best_pair_max is None or cand > best_pair_max[2]:
                best_pair_max = (di, dj, cand)
    assert best_pair_max is not None
    digits_max[i], digits_max[j], _ = best_pair_max

    best_pair_min = None
    for di in range(1, 10):
        dj = di + offset
        if 1 <= dj <= 9:
            cand = di * 10 + dj
            if best_pair_min is None or cand < best_pair_min[2]:
                best_pair_min = (di, dj, cand)
    assert best_pair_min is not None
    digits_min[i], digits_min[j], _ = best_pair_min

part1 = "".join(str(d) for d in digits_max)
part2 = "".join(str(d) for d in digits_min)

print(f"Day 24 - Part 1: {part1}")
print(f"Day 24 - Part 2: {part2}")