with open("Day02_2025.txt", "r", encoding="utf-8") as f:
    raw = f.read().strip()

rangos = []
for token in raw.split(","):
    token = token.strip()
    if token:
        a, b = map(int, token.split("-"))
        rangos.append((a, b))

def es_invalido_p1(n: int) -> bool:
    s = str(n)
    if len(s) % 2 != 0:
        return False
    mitad = len(s) // 2
    return s[:mitad] == s[mitad:]

def es_invalido_p2(n: int) -> bool:
    s = str(n)
    L = len(s)
    for k in range(1, L // 2 + 1):
        if L % k == 0:
            sub = s[:k]
            if sub * (L // k) == s:
                return True
    return False

parte1 = 0
parte2 = 0

for inicio, fin in rangos:
    for val in range(inicio, fin + 1):
        if es_invalido_p1(val):
            parte1 += val
        if es_invalido_p2(val):
            parte2 += val

print("Parte 1:", parte1)
print("Parte 2:", parte2)