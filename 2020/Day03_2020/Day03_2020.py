from math import prod
from pathlib import Path

grid = [line for line in Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2020\Day03_2020\Day03_2020.txt").read_text().splitlines() if line]
w, h = len(grid[0]), len(grid)

def count_trees(dx: int, dy: int) -> int:
    return sum(grid[y][(x * dx) % w] == "#" for x, y in enumerate(range(0, h, dy)))

slopes = [(1, 1), (3, 1), (5, 1), (7, 1), (1, 2)]
print("Parte 1:", count_trees(3, 1))
print("Parte 2:", prod(count_trees(dx, dy) for dx, dy in slopes))