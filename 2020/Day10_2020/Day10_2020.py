from pathlib import Path

adapters = sorted(int(x) for x in Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2020\Day10_2020\Day10_2020.txt").read_text().splitlines() if x)
chain = [0, *adapters, adapters[-1] + 3]

d1 = sum(chain[i] - chain[i - 1] == 1 for i in range(1, len(chain)))
d3 = sum(chain[i] - chain[i - 1] == 3 for i in range(1, len(chain)))

ways = {chain[0]: 1}
for j in chain[1:]:
    ways[j] = sum(ways.get(j - k, 0) for k in (1, 2, 3))

print("Parte 1:", d1 * d3)
print("Parte 2:", ways[chain[-1]])