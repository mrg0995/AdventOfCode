import math

with open("Day06_2025.txt", "r", encoding="utf-8") as f:
    lineas = [line.rstrip("\r\n") for line in f if line.strip("\r\n") != ""]

ancho = max(len(l) for l in lineas)
grid = [l.ljust(ancho) for l in lineas]
alto = len(grid)

filas_nums = [grid[r].split() for r in range(alto - 1)]
ops_p1 = grid[-1].split()

parte1 = 0
for col_idx, op in enumerate(ops_p1):
    nums = [int(filas_nums[r][col_idx]) for r in range(len(filas_nums))]
    parte1 += sum(nums) if op == "+" else math.prod(nums)

bloques = []
actual = []
for c in range(ancho):
    col_chars = [grid[r][c] for r in range(alto)]
    if all(ch == " " for ch in col_chars):
        if actual:
            bloques.append(actual)
            actual = []
    else:
        actual.append(col_chars)
if actual:
    bloques.append(actual)

parte2 = 0
for bloque in reversed(bloques):
    op = None
    for col_chars in bloque:
        if col_chars[-1] in ("+", "*"):
            op = col_chars[-1]
    nums_p2 = []
    for col_chars in reversed(bloque):
        digs = "".join(ch for ch in col_chars[:-1] if ch.isdigit())
        if digs:
            nums_p2.append(int(digs))
    if op == "+":
        parte2 += sum(nums_p2)
    elif op == "*":
        parte2 += math.prod(nums_p2)

print("Parte 1:", parte1)
print("Parte 2:", parte2)