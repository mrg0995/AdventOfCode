with open("Day03_2025.txt", "r", encoding="utf-8") as f:
    bancos = [line.strip() for line in f if line.strip()]

def max_subsecuencia(digitos: str, k: int) -> int:
    n = len(digitos)
    inicio = 0
    elegidos = []
    for restantes in range(k, 0, -1):
        fin_busqueda = n - restantes
        mejor_digito = "0"
        mejor_idx = inicio
        for idx in range(inicio, fin_busqueda + 1):
            if digitos[idx] > mejor_digito:
                mejor_digito = digitos[idx]
                mejor_idx = idx
                if mejor_digito == "9":
                    break
        elegidos.append(mejor_digito)
        inicio = mejor_idx + 1
    return int("".join(elegidos))

parte1 = sum(max_subsecuencia(b, 2) for b in bancos)
parte2 = sum(max_subsecuencia(b, 12) for b in bancos)

print("Parte 1:", parte1)
print("Parte 2:", parte2)