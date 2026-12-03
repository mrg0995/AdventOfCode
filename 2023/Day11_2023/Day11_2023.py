from pathlib import Path

input_path = Path("Day11_2023.txt")
grid = [l for l in input_path.read_text(encoding="utf-8").splitlines() if l.strip()]

rows, cols = len(grid), len(grid[0])
empty_rows = [r for r in range(rows) if all(grid[r][c] == "." for c in range(cols))]
empty_cols = [c for c in range(cols) if all(grid[r][c] == "." for r in range(rows))]
galaxies = [(r, c) for r in range(rows) for c in range(cols) if grid[r][c] == "#"]

def total_distance(factor: int) -> int:
    expanded = []
    for gr, gc in galaxies:
        extra_r = sum(1 for er in empty_rows if er < gr) * (factor - 1)
        extra_c = sum(1 for ec in empty_cols if ec < gc) * (factor - 1)
        expanded.append((gr + extra_r, gc + extra_c))

    dist = 0
    m = len(expanded)
    for i in range(m):
        r1, c1 = expanded[i]
        for j in range(i + 1, m):
            r2, c2 = expanded[j]
            dist += abs(r1 - r2) + abs(c1 - c2)
    return dist

print("Part 1:", total_distance(2))
print("Part 2:", total_distance(1_000_000))