from pathlib import Path

lines = [l for l in Path("Day13_2020.txt").read_text().splitlines() if l]
t0 = int(lines[0])
raw = lines[1].split(",")

buses = [(idx, int(val)) for idx, val in enumerate(raw) if val != "x"]

best_id, wait = min(((bid, -t0 % bid) for _, bid in buses), key=lambda item: item[1])

t = 0
step = 1
for idx, bid in buses:
    while (t + idx) % bid != 0:
        t += step
    step *= bid

print("Parte 1:", best_id * wait)
print("Parte 2:", t)