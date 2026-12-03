with open("Day08_2025.txt", "r", encoding="utf-8") as f:
    puntos = []
    for line in f:
        line = line.strip()
        if line:
            x, y, z = map(int, line.split(","))
            puntos.append((x, y, z))

n = len(puntos)
aristas = []
for i in range(n):
    x1, y1, z1 = puntos[i]
    for j in range(i + 1, n):
        x2, y2, z2 = puntos[j]
        dist2 = (x1 - x2) ** 2 + (y1 - y2) ** 2 + (z1 - z2) ** 2
        aristas.append((dist2, i, j))

aristas.sort(key=lambda item: item[0])

padre = list(range(n))
tam = [1] * n
componentes = n

def find(x: int) -> int:
    while padre[x] != x:
        padre[x] = padre[padre[x]]
        x = padre[x]
    return x

def union(a: int, b: int) -> bool:
    global componentes
    ra, rb = find(a), find(b)
    if ra == rb:
        return False
    if tam[ra] < tam[rb]:
        ra, rb = rb, ra
    padre[rb] = ra
    tam[ra] += tam[rb]
    componentes -= 1
    return True

parte1 = 0
parte2 = 0

for idx, (_, i, j) in enumerate(aristas):
    union(i, j)
    if idx == 999:
        raices = set(find(k) for k in range(n))
        mayores = sorted((tam[r] for r in raices), reverse=True)
        parte1 = mayores[0] * mayores[1] * mayores[2]
    if componentes == 1:
        parte2 = puntos[i][0] * puntos[j][0]
        break

print("Parte 1:", parte1)
print("Parte 2:", parte2)