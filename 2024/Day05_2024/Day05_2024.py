from functools import cmp_to_key

INPUT_FILE = "Day05_2024.txt"

with open(INPUT_FILE, "r", encoding="utf-8") as f:
    raw = f.read().strip()

rules_block, updates_block = raw.split("\n\n")
after_map: dict[int, set[int]] = {}
for line in rules_block.splitlines():
    a, b = map(int, line.split("|"))
    after_map.setdefault(a, set()).add(b)

def cmp(x: int, y: int) -> int:
    if y in after_map.get(x, set()):
        return -1
    if x in after_map.get(y, set()):
        return 1
    return 0

def is_ordered(update: list[int]) -> bool:
    for i in range(len(update)):
        for j in range(i + 1, len(update)):
            if update[i] in after_map.get(update[j], set()):
                return False
    return True

updates = [list(map(int, line.split(","))) for line in updates_block.splitlines()]

part1 = 0
part2 = 0
for u in updates:
    if is_ordered(u):
        part1 += u[len(u) // 2]
    else:
        fixed = sorted(u, key=cmp_to_key(cmp))
        part2 += fixed[len(fixed) // 2]

print("Part 1:", part1)
print("Part 2:", part2)