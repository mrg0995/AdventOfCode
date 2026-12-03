with open("Day05_2025.txt", "r", encoding="utf-8") as f:
    contenido = f.read().strip()

secciones = contenido.split("\n\n")
rangos_raw = secciones[0].splitlines()
ids_raw = secciones[1].splitlines() if len(secciones) > 1 else []

rangos = []
for linea in rangos_raw:
    linea = linea.strip()
    if linea:
        a, b = map(int, linea.split("-"))
        rangos.append((a, b))

ids = [int(x.strip()) for x in ids_raw if x.strip()]

rangos.sort()
fusionados = []
for a, b in rangos:
    if not fusionados or a > fusionados[-1][1] + 1:
        fusionados.append([a, b])
    else:
        if b > fusionados[-1][1]:
            fusionados[-1][1] = b

def en_rangos(x: int) -> bool:
    for a, b in fusionados:
        if a <= x <= b:
            return True
        if a > x:
            break
    return False

parte1 = sum(1 for x in ids if en_rangos(x))
parte2 = sum(b - a + 1 for a, b in fusionados)

print("Parte 1:", parte1)
print("Parte 2:", parte2)