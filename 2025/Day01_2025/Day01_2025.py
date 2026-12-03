with open("Day01_2025.txt", "r", encoding="utf-8") as f:
    rotaciones = [line.strip() for line in f if line.strip()]

pos = 50
parte1 = 0
parte2 = 0

for rot in rotaciones:
    dir_ch = rot[0]
    pasos = int(rot[1:])
    paso_dir = -1 if dir_ch == "L" else 1

    for _ in range(pasos):
        pos = (pos + paso_dir) % 100
        if pos == 0:
            parte2 += 1

    if pos == 0:
        parte1 += 1

print("Parte 1:", parte1)
print("Parte 2:", parte2)