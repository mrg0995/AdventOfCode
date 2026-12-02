from pathlib import Path

def parse_rocks(data: str) -> tuple[set[tuple[int, int]], int]:
    rocks: set[tuple[int, int]] = set()
    max_y = 0

    for line in data.splitlines():
        line = line.strip()
        if not line:
            continue
        pts = []
        for token in line.split(" -> "):
            x_s, y_s = token.split(",")
            pts.append((int(x_s), int(y_s)))

        for (x1, y1), (x2, y2) in zip(pts, pts[1:]):
            max_y = max(max_y, y1, y2)
            if x1 == x2:
                step = 1 if y2 >= y1 else -1
                for y in range(y1, y2 + step, step):
                    rocks.add((x1, y))
            elif y1 == y2:
                step = 1 if x2 >= x1 else -1
                for x in range(x1, x2 + step, step):
                    rocks.add((x, y1))

    return rocks, max_y

def solve(data: str) -> tuple[int, int]:
    rocks, max_y = parse_rocks(data)

    occ1 = set(rocks)
    settled1 = 0
    abyss = False
    while not abyss:
        x, y = 500, 0
        while True:
            if y > max_y:
                abyss = True
                break
            if (x, y + 1) not in occ1:
                y += 1
            elif (x - 1, y + 1) not in occ1:
                x -= 1
                y += 1
            elif (x + 1, y + 1) not in occ1:
                x += 1
                y += 1
            else:
                occ1.add((x, y))
                settled1 += 1
                break

    occ2 = set(rocks)
    floor_y = max_y + 2
    settled2 = 0
    while (500, 0) not in occ2:
        x, y = 500, 0
        while True:
            if y + 1 == floor_y:
                occ2.add((x, y))
                settled2 += 1
                break
            if (x, y + 1) not in occ2:
                y += 1
            elif (x - 1, y + 1) not in occ2:
                x -= 1
                y += 1
            elif (x + 1, y + 1) not in occ2:
                x += 1
                y += 1
            else:
                occ2.add((x, y))
                settled2 += 1
                break

    return settled1, settled2

if __name__ == "__main__":
    raw = Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2022\input2022\Day14_2022.txt").read_text(encoding="utf-8")
    p1, p2 = solve(raw)
    print(f"Part 1: {p1} | Part 2: {p2}")