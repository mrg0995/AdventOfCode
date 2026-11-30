from math import prod
from pathlib import Path

raw_tiles = Path("Day20_2020.txt").read_text().replace("\r\n", "\n").strip().split("\n\n")

def rotate_cw(g: list[str]) -> list[str]:
    return ["".join(g[len(g) - 1 - r][c] for r in range(len(g))) for c in range(len(g[0]))]

def flip_h(g: list[str]) -> list[str]:
    return [row[::-1] for row in g]

def orientations(g: list[str]) -> list[list[str]]:
    res = []
    cur = g
    for _ in range(4):
        res.append(cur)
        res.append(flip_h(cur))
        cur = rotate_cw(cur)
    return res

tiles: dict[int, list[str]] = {}
for block in raw_tiles:
    lines = block.splitlines()
    tid = int(lines[0].split()[1].rstrip(":"))
    tiles[tid] = lines[1:]

all_oris = {tid: orientations(grid) for tid, grid in tiles.items()}
n = int(round(len(tiles) ** 0.5))

def top_edge(g: list[str]) -> str: return g[0]
def bot_edge(g: list[str]) -> str: return g[-1]
def left_edge(g: list[str]) -> str: return "".join(r[0] for r in g)
def right_edge(g: list[str]) -> str: return "".join(r[-1] for r in g)

placed_ids = [[0] * n for _ in range(n)]
placed_grids: list[list[list[str]]] = [[[] for _ in range(n)] for _ in range(n)]
used: set[int] = set()

def backtrack(idx: int) -> bool:
    if idx == n * n:
        return True
    r, c = divmod(idx, n)
    for tid, oris in all_oris.items():
        if tid in used:
            continue
        for g in oris:
            if r > 0 and top_edge(g) != bot_edge(placed_grids[r - 1][c]):
                continue
            if c > 0 and left_edge(g) != right_edge(placed_grids[r][c - 1]):
                continue
            used.add(tid)
            placed_ids[r][c] = tid
            placed_grids[r][c] = g
            if backtrack(idx + 1):
                return True
            used.remove(tid)
    return False

backtrack(0)
p1 = prod([placed_ids[0][0], placed_ids[0][-1], placed_ids[-1][0], placed_ids[-1][-1]])

full_img: list[str] = []
tile_inner_h = len(placed_grids[0][0]) - 2
for r in range(n):
    for inner_r in range(1, tile_inner_h + 1):
        full_img.append("".join(placed_grids[r][c][inner_r][1:-1] for c in range(n)))

monster = [
    "                  # ",
    "#    ##    ##    ###",
    " #  #  #  #  #  #   ",
]
m_coords = [(dr, dc) for dr, row in enumerate(monster) for dc, ch in enumerate(row) if ch == "#"]
mh, mw = len(monster), len(monster[0])

p2 = 0
for img in orientations(full_img):
    h, w = len(img), len(img[0])
    found = set()
    for r in range(h - mh + 1):
        for c in range(w - mw + 1):
            if all(img[r + dr][c + dc] == "#" for dr, dc in m_coords):
                for dr, dc in m_coords:
                    found.add((r + dr, c + dc))
    if found:
        total_hash = sum(row.count("#") for row in img)
        p2 = total_hash - len(found)
        break

print("Parte 1:", p1)
print("Parte 2:", p2)