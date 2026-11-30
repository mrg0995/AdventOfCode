from itertools import product
from pathlib import Path

lines = [l for l in Path("Day17_2020.txt").read_text().splitlines() if l]
offsets3 = [d for d in product((-1, 0, 1), repeat=3) if any(d)]
offsets4 = [d for d in product((-1, 0, 1), repeat=4) if any(d)]

def step(active: set[tuple[int, ...]], offsets: list[tuple[int, ...]]) -> set[tuple[int, ...]]:
    counts: dict[tuple[int, ...], int] = {}
    for coord in active:
        for off in offsets:
            nb = tuple(c + o for c, o in zip(coord, off))
            counts[nb] = counts.get(nb, 0) + 1
    return {
        pos for pos, cnt in counts.items()
        if cnt == 3 or (cnt == 2 and pos in active)
    }

init3 = {(x, y, 0) for y, row in enumerate(lines) for x, ch in enumerate(row) if ch == "#"}
init4 = {(x, y, 0, 0) for y, row in enumerate(lines) for x, ch in enumerate(row) if ch == "#"}

for _ in range(6):
    init3 = step(init3, offsets3)
    init4 = step(init4, offsets4)

print("Parte 1:", len(init3))
print("Parte 2:", len(init4))