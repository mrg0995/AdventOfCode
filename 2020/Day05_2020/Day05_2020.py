from pathlib import Path

table = str.maketrans("FBLR", "0101")
ids = {int(line.translate(table), 2) for line in Path("Day05_2020.txt").read_text().splitlines() if line}

lo, hi = min(ids), max(ids)
print("Parte 1:", hi)
print("Parte 2:", (set(range(lo, hi + 1)) - ids).pop())