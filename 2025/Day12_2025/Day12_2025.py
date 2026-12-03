import re

with open("Day12_2025.txt", "r", encoding="utf-8") as f:
    contenido = f.read().strip()

bloques = contenido.split("\n\n")
formas_raw = bloques[:-1]
regiones_raw = bloques[-1].splitlines()

areas_forma = [bloque.count("#") for bloque in formas_raw]

regiones_validas = 0
for linea in regiones_raw:
    linea = linea.strip()
    if not linea:
        continue
    m = re.match(r"^(\d+)x(\d+):\s*(.+)$", linea)
    if not m:
        continue
    w = int(m.group(1))
    h = int(m.group(2))
    cantidades = [int(x) for x in m.group(3).split()]

    total_regalos = sum(cantidades)
    bloques_3x3_disponibles = (w // 3) * (h // 3)
    area_requerida = sum(c * areas_forma[i] for i, c in enumerate(cantidades) if i < len(areas_forma))

    if bloques_3x3_disponibles >= total_regalos or (w * h >= area_requerida and bloques_3x3_disponibles >= total_regalos):
        regiones_validas += 1

print("Resultado:", regiones_validas)