from pathlib import Path

cmds = [(line[0], int(line[1:])) for line in Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2020\Day12_2020\Day12_2020.txt").read_text().splitlines() if line]
# Direcciones en sentido horario: 0=E, 1=S, 2=W, 3=N
step_dir = [(1, 0), (0, -1), (-1, 0), (0, 1)]

x = y = 0
facing = 0  # Este
for act, val in cmds:
    if act == "N": y += val
    elif act == "S": y -= val
    elif act == "E": x += val
    elif act == "W": x -= val
    elif act == "L": facing = (facing - val // 90) % 4
    elif act == "R": facing = (facing + val // 90) % 4
    elif act == "F":
        dx, dy = step_dir[facing]
        x += dx * val
        y += dy * val

sx = sy = 0
wx, wy = 10, 1
for act, val in cmds:
    if act == "N": wy += val
    elif act == "S": wy -= val
    elif act == "E": wx += val
    elif act == "W": wx -= val
    elif act == "R":
        for _ in range((val // 90) % 4):
            wx, wy = wy, -wx
    elif act == "L":
        for _ in range((val // 90) % 4):
            wx, wy = -wy, wx
    elif act == "F":
        sx += wx * val
        sy += wy * val

print("Parte 1:", abs(x) + abs(y))
print("Parte 2:", abs(sx) + abs(sy))