from pathlib import Path

def solve(data: str) -> tuple[int, int]:
    grid = [[int(ch) for ch in line.strip()] for line in data.splitlines() if line.strip()]
    rows = len(grid)
    cols = len(grid[0])

    visible_count = 0
    best_scenic = 0

    for r in range(rows):
        for c in range(cols):
            h = grid[r][c]

            up = [grid[rr][c] for rr in range(r - 1, -1, -1)]
            down = [grid[rr][c] for rr in range(r + 1, rows)]
            left = [grid[r][cc] for cc in range(c - 1, -1, -1)]
            right = [grid[r][cc] for cc in range(c + 1, cols)]

            is_vis = (
                r == 0
                or c == 0
                or r == rows - 1
                or c == cols - 1
                or all(x < h for x in up)
                or all(x < h for x in down)
                or all(x < h for x in left)
                or all(x < h for x in right)
            )
            if is_vis:
                visible_count += 1

            score = 1
            for ray in (up, down, left, right):
                dist = 0
                for x in ray:
                    dist += 1
                    if x >= h:
                        break
                score *= dist

            if score > best_scenic:
                best_scenic = score

    return visible_count, best_scenic

if __name__ == "__main__":
    raw = Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2022\input2022\Day08_2022.txt").read_text(encoding="utf-8")
    p1, p2 = solve(raw)
    print(f"Part 1: {p1} | Part 2: {p2}")