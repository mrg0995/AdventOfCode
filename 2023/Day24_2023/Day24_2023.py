from pathlib import Path

input_path = Path("Day24_2023.txt")
lines = [l for l in input_path.read_text(encoding="utf-8").splitlines() if l.strip()]

hail = []
for line in lines:
    p_str, v_str = line.split("@")
    px, py, pz = map(int, p_str.split(","))
    vx, vy, vz = map(int, v_str.split(","))
    hail.append((px, py, pz, vx, vy, vz))

LO, HI = 200_000_000_000_000, 400_000_000_000_000
part1 = 0
for i in range(len(hail)):
    x1, y1, _, vx1, vy1, _ = hail[i]
    for j in range(i + 1, len(hail)):
        x2, y2, _, vx2, vy2, _ = hail[j]
        det = vx1 * vy2 - vy1 * vx2
        if det == 0:
            continue
        dx, dy = x2 - x1, y2 - y1
        t1 = (dx * vy2 - dy * vx2) / det
        t2 = (dx * vy1 - dy * vx1) / det
        if t1 >= 0 and t2 >= 0:
            ix = x1 + t1 * vx1
            iy = y1 + t1 * vy1
            if LO <= ix <= HI and LO <= iy <= HI:
                part1 += 1

def solve_linear_system(matrix: list[list[float]]) -> list[float]:
    n = len(matrix)
    for col in range(n):
        pivot = max(range(col, n), key=lambda r: abs(matrix[r][col]))
        matrix[col], matrix[pivot] = matrix[pivot], matrix[col]
        div = matrix[col][col]
        for c in range(col, n + 1):
            matrix[col][c] /= div
        for r in range(n):
            if r != col:
                factor = matrix[r][col]
                for c in range(col, n + 1):
                    matrix[r][c] -= factor * matrix[col][c]
    return [matrix[i][n] for i in range(n)]

rows_eq = []
for i in range(1, 4):
    x0, y0, z0, vx0, vy0, vz0 = hail[0]
    xi, yi, zi, vxi, vyi, vzi = hail[i]

    rows_eq.append([
        float(vyi - vy0), float(vx0 - vxi), 0.0,
        float(y0 - yi), float(xi - x0), 0.0,
        float(xi * vyi - yi * vxi - x0 * vy0 + y0 * vx0)
    ])
    rows_eq.append([
        float(vzi - vz0), 0.0, float(vx0 - vxi),
        float(z0 - zi), 0.0, float(xi - x0),
        float(xi * vzi - zi * vxi - x0 * vz0 + z0 * vx0)
    ])

sol = solve_linear_system(rows_eq)
part2 = round(sol[0]) + round(sol[1]) + round(sol[2])

print("Part 1:", part1)
print("Part 2:", part2)