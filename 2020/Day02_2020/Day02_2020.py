import re
from pathlib import Path

pattern = re.compile(r"(\d+)-(\d+) ([a-z]): ([a-z]+)")
p1 = p2 = 0

for line in Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2020\Day02_2020\Day02_2020.txt").read_text().splitlines():
    if not line:
        continue
    lo, hi, ch, pw = pattern.match(line).groups()
    lo, hi = int(lo), int(hi)
    if lo <= pw.count(ch) <= hi:
        p1 += 1
    if (pw[lo - 1] == ch) ^ (pw[hi - 1] == ch):
        p2 += 1

print("Parte 1:", p1)
print("Parte 2:", p2)