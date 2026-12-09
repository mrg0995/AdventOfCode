from fractions import Fraction
from pathlib import Path
import re

def parse_equations(text: str) -> list[tuple[dict[str, Fraction], Fraction, Fraction]]:
    pat_at = re.compile(r"^([A-Z]+) is at (-?\d+),(-?\d+)$")
    pat_from = re.compile(r"^([A-Z]+) is ([+-]?\d+),([+-]?\d+) from ([A-Z]+)$")
    pat_between = re.compile(r"^([A-Z]+) is between ([A-Z]+) and ([A-Z]+)$")

    equations: list[tuple[dict[str, Fraction], Fraction, Fraction]] = []

    for raw_line in text.splitlines():
        line = raw_line.strip()
        if not line:
            continue

        if m := pat_at.match(line):
            name, x, y = m.groups()
            equations.append(({name: Fraction(1)}, Fraction(int(x)), Fraction(int(y))))
        elif m := pat_from.match(line):
            name, dx, dy, base = m.groups()
            coeffs: dict[str, Fraction] = {}
            coeffs[name] = coeffs.get(name, Fraction(0)) + Fraction(1)
            coeffs[base] = coeffs.get(base, Fraction(0)) - Fraction(1)
            equations.append((coeffs, Fraction(int(dx)), Fraction(int(dy))))
        elif m := pat_between.match(line):
            name, a, b = m.groups()
            coeffs = {}
            coeffs[name] = coeffs.get(name, Fraction(0)) + Fraction(2)
            coeffs[a] = coeffs.get(a, Fraction(0)) - Fraction(1)
            coeffs[b] = coeffs.get(b, Fraction(0)) - Fraction(1)
            equations.append((coeffs, Fraction(0), Fraction(0)))
        else:
            raise ValueError(f"Instrucción no reconocida: {line}")

    return equations

def solve_linear_system(
    equations: list[tuple[dict[str, Fraction], Fraction, Fraction]],
) -> dict[str, tuple[int, int]]:
    variables: list[str] = []
    var_index: dict[str, int] = {}

    for coeffs, _, _ in equations:
        for var in coeffs:
            if var not in var_index:
                var_index[var] = len(variables)
                variables.append(var)

    n_vars = len(variables)
    rows: list[list[Fraction]] = []
    for coeffs, rx, ry in equations:
        row = [Fraction(0)] * (n_vars + 2)
        for var, c in coeffs.items():
            row[var_index[var]] += c
        row[n_vars] = rx
        row[n_vars + 1] = ry
        if any(val != 0 for val in row):
            rows.append(row)

    pivot_row = 0
    pivot_cols: list[tuple[int, int]] = []

    for col in range(n_vars):
        if pivot_row >= len(rows):
            break

        sel = None
        for r in range(pivot_row, len(rows)):
            if rows[r][col] != 0:
                sel = r
                break

        if sel is None:
            continue

        rows[pivot_row], rows[sel] = rows[sel], rows[pivot_row]
        pivot_val = rows[pivot_row][col]
        rows[pivot_row] = [v / pivot_val for v in rows[pivot_row]]

        for r in range(len(rows)):
            if r != pivot_row and rows[r][col] != 0:
                factor = rows[r][col]
                rows[r] = [rows[r][c] - factor * rows[pivot_row][c] for c in range(n_vars + 2)]

        pivot_cols.append((pivot_row, col))
        pivot_row += 1

    solved: dict[str, tuple[int, int]] = {}
    for r, col in pivot_cols:
        has_other_nonzero = any(
            c != col and rows[r][c] != 0 for c in range(n_vars)
        )
        if not has_other_nonzero:
            vx, vy = rows[r][n_vars], rows[r][n_vars + 1]
            if vx.denominator == 1 and vy.denominator == 1:
                solved[variables[col]] = (int(vx.numerator), int(vy.numerator))

    return solved

if __name__ == "__main__":
    input_path = Path("Day07_2026.txt")
    content = input_path.read_text(encoding="utf-8")
    solved = solve_linear_system(parse_equations(content))

    print("Parte 1 (SHOVEL):", solved.get("SHOVEL"))
    print("Parte 2 (X):", solved.get("X"))