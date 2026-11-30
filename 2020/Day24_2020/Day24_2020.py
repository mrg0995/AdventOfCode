from pathlib import Path

lines = [l for l in Path("Day24_2020.txt").read_text().splitlines() if l]
dirs = {
    "e": (1, 0),
    "se": (0, 1),
    "sw": (-1, 1),
    "w": (-1, 0),
    "nw": (0, -1),
    "ne": (1, -1),
}

def parse_path(line: str) -> list[tuple[int, int]]:
    res = []
    i = 0
    while i < len(line):
        if line[i] in ("n", "s"):
            res.append(dirs[line[i : i + 2]])
            i += 2
        else:
            res.append(dirs[line[i : i + 1]])
            i += 1
    return res

black: set[tuple[int, int]] = set()
for line in lines:
    q = r = 0
    for dq, dr in parse_path(line):
        q += dq
        r += dr
    pos = (q, r)
    if pos in black:
        black.remove(pos)
    else:
        black.add(pos)

p1 = len(black)

for _ in range(100):
    counts: dict[tuple[int, int], int] = {}
    for q, r in black:
        for dq, dr in dirs.values():
            nb = (q + dq, r + dr)
            counts[nb] = counts.get(nb, 0) + 1
    black = {
        pos for pos, cnt in counts.items()
        if cnt == 2 or (cnt == 1 and pos in black)
    }

print("Parte 1:", p1)
print("Parte 2:", len(black))