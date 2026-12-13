import re
from typing import List, Optional, Tuple

Instruccion = Tuple[str, int, Optional[str], Optional[int]]

def cargar_instrucciones(ruta_archivo: str) -> List[Instruccion]:
    patron = re.compile(
        r"^acc = (acc \+ -?\d+|-?\d+ - acc)(?: if acc ([<>]) (-?\d+))?$"
    )
    instrucciones: List[Instruccion] = []

    with open(ruta_archivo, "r", encoding="utf-8") as archivo:
        for linea in archivo:
            linea = linea.strip()
            if not linea:
                continue

            m = patron.match(linea)
            if not m:
                raise ValueError(f"Instrucción no reconocida: {linea}")

            op, cond_op, cond_val = m.groups()
            y = int(cond_val) if cond_val is not None else None

            if op.startswith("acc + "):
                instrucciones.append(("ADD", int(op[6:]), cond_op, y))
            else:
                instrucciones.append(("SUB", int(op.split(" - ")[0]), cond_op, y))

    return instrucciones

def resolver_parte1(instrucciones: List[Instruccion], acc_inicial: int = 2026) -> int:
    acc = acc_inicial
    for tipo, x, cond_op, y in instrucciones:
        if cond_op == "<" and not (acc < y):
            continue
        if cond_op == ">" and not (acc > y):
            continue

        acc = (acc + x) if tipo == "ADD" else (x - acc)

    return acc

def resolver_parte2(instrucciones: List[Instruccion], acc_objetivo: int = 2026) -> int:
    intervalos = [(acc_objetivo, acc_objetivo)]
    INF = float("inf")

    for tipo, x, cond_op, y in reversed(instrucciones):
        siguientes = []
        for low, high in intervalos:
            prev_low, prev_high = (
                (low - x, high - x) if tipo == "ADD" else (x - high, x - low)
            )

            if cond_op is None:
                siguientes.append((prev_low, prev_high))
            elif cond_op == "<":
                lo, hi = max(prev_low, -INF), min(prev_high, y - 1)
                if lo <= hi:
                    siguientes.append((lo, hi))
            elif cond_op == ">":
                lo, hi = max(prev_low, y + 1), min(prev_high, INF)
                if lo <= hi:
                    siguientes.append((lo, hi))

            if cond_op == "<":
                lo, hi = max(low, y), min(high, INF)
                if lo <= hi:
                    siguientes.append((lo, hi))
            elif cond_op == ">":
                lo, hi = max(low, -INF), min(high, y)
                if lo <= hi:
                    siguientes.append((lo, hi))

        if not siguientes:
            return 0

        siguientes.sort()
        fusionados = [siguientes[0]]
        for cur_lo, cur_hi in siguientes[1:]:
            last_lo, last_hi = fusionados[-1]
            if cur_lo <= last_hi + 1:
                fusionados[-1] = (last_lo, max(last_hi, cur_hi))
            else:
                fusionados.append((cur_lo, cur_hi))

        intervalos = fusionados

    return sum(int(hi - lo + 1) for lo, hi in intervalos)

if __name__ == "__main__":
    RUTA_TXT = 'Day11_2026.txt'

    instrucciones = cargar_instrucciones(RUTA_TXT)
    print(f"Parte 1 - ID de ubicación: {resolver_parte1(instrucciones, 2026)}")
    print(f"Parte 2 - Total de IDs válidos: {resolver_parte2(instrucciones, 2026)}")