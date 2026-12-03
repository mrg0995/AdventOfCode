from collections import defaultdict

with open("Day07_2025.txt", "r", encoding="utf-8") as f:
    filas = [line.rstrip("\r\n") for line in f if line.strip("\r\n") != ""]

start_col = filas[0].index("S")
conteos = defaultdict(int)
conteos[start_col] = 1
parte1 = 0

for fila in filas[1:]:
    siguiente = defaultdict(int)
    for col, cant in conteos.items():
        if cant == 0:
            continue
        if 0 <= col < len(fila) and fila[col] == "^":
            parte1 += 1
            siguiente[col - 1] += cant
            siguiente[col + 1] += cant
        else:
            siguiente[col] += cant
    conteos = siguiente

parte2 = sum(conteos.values())

print("Parte 1:", parte1)
print("Parte 2:", parte2)