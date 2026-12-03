from collections import defaultdict
from functools import lru_cache

with open("Day11_2025.txt", "r", encoding="utf-8") as f:
    lineas = [line.strip() for line in f if line.strip()]

grafo = defaultdict(list)
for linea in lineas:
    origen, destino_str = linea.split(":", 1)
    origen = origen.strip()
    destinos = [d.strip() for d in destino_str.strip().split() if d.strip()]
    grafo[origen].extend(destinos)

@lru_cache(maxsize=None)
def contar_caminos(actual: str, meta: str) -> int:
    if actual == meta:
        return 1
    return sum(contar_caminos(nxt, meta) for nxt in grafo.get(actual, []))

parte1 = contar_caminos("you", "out")

via_dac_luego_fft = (
    contar_caminos("svr", "dac")
    * contar_caminos("dac", "fft")
    * contar_caminos("fft", "out")
)
via_fft_luego_dac = (
    contar_caminos("svr", "fft")
    * contar_caminos("fft", "dac")
    * contar_caminos("dac", "out")
)

parte2 = via_dac_luego_fft + via_fft_luego_dac

print("Parte 1:", parte1)
print("Parte 2:", parte2)