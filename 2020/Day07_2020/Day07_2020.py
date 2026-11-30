import re
from collections import defaultdict, deque
from functools import cache
from pathlib import Path

contains: dict[str, list[tuple[int, str]]] = defaultdict(list)
contained_by: dict[str, list[str]] = defaultdict(list)

for line in Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2020\Day07_2020\Day07_2020.txt").read_text().splitlines():
    if not line:
        continue
    outer, rest = line.split(" bags contain ")
    for count, inner in re.findall(r"(\d+) ([a-z]+ [a-z]+) bag", rest):
        contains[outer].append((int(count), inner))
        contained_by[inner].append(outer)

seen = set()
q = deque(["shiny gold"])
while q:
    curr = q.popleft()
    for parent in contained_by[curr]:
        if parent not in seen:
            seen.add(parent)
            q.append(parent)

@cache
def count_inside(bag: str) -> int:
    return sum(n * (1 + count_inside(inner)) for n, inner in contains[bag])

print("Parte 1:", len(seen))
print("Parte 2:", count_inside("shiny gold"))