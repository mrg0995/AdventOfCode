from pathlib import Path

groups = Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2020\Day06_2020\Day06_2020.txt").read_text().strip().split("\n\n")
p1 = p2 = 0

for g in groups:
    sets = [set(line) for line in g.splitlines()]
    p1 += len(set.union(*sets))
    p2 += len(set.intersection(*sets))

print("Parte 1:", p1)
print("Parte 2:", p2)