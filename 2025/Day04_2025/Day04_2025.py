with open("Day04_2025.txt", "r", encoding="utf-8") as f:
    grid = [list(line.strip()) for line in f if line.strip()]

filas = len(grid)
cols = len(grid[0]) if filas > 0 else 0
dirs = [(-1, -1), (-1, 0), (-1, 1), (0, -1), (0, 1), (1, -1), (1, 0), (1, 1)]

def accesibles(g):
    res = []
    for r in range(filas):
        for c in range(cols):
            if g[r][c] == "@":
                vecinos = 0
                for dr, dc in dirs:
                    nr, nc = r + dr, c + dc
                    if 0 <= nr < filas and 0 <= nc < cols and g[nr][nc] == "@":
                        vecinos += 1
                if vecinos < 4:
                    res.append((r, c))
    return res

parte1 = len(accesibles(grid))

trabajo = [fila[:] for fila in grid]
parte2 = 0
while True:
    quitar = accesibles(trabajo)
    if not quitar:
        break
    parte2 += len(quitar)
    for r, c in quitar:
        trabajo[r][c] = "."

print("Parte 1:", parte1)
print("Parte 2:", parte2)