import json
from copy import deepcopy
from itertools import permutations
from pathlib import Path

lines = [
    line.strip()
    for line in Path("Day18_2021.txt").read_text(encoding="utf-8").splitlines()
    if line.strip()
]
numbers = [json.loads(line) for line in lines]

def add_val_right(node, val: int):
    if val is None:
        return node
    if isinstance(node, int):
        return node + val
    return [add_val_right(node[0], val), node[1]]

def add_val_left(node, val: int):
    if val is None:
        return node
    if isinstance(node, int):
        return node + val
    return [node[0], add_val_left(node[1], val)]

def explode(node, depth: int = 0):
    if isinstance(node, int):
        return False, None, node, None
    if depth >= 4 and isinstance(node[0], int) and isinstance(node[1], int):
        return True, node[0], 0, node[1]

    exploded, l_add, new_left, r_add = explode(node[0], depth + 1)
    if exploded:
        new_right = add_val_right(node[1], r_add)
        return True, l_add, [new_left, new_right], None

    exploded, l_add, new_right, r_add = explode(node[1], depth + 1)
    if exploded:
        new_left = add_val_left(node[0], l_add)
        return True, None, [new_left, new_right], r_add

    return False, None, node, None

def split_num(node):
    if isinstance(node, int):
        if node >= 10:
            half = node // 2
            return True, [half, node - half]
        return False, node
    did, new_left = split_num(node[0])
    if did:
        return True, [new_left, node[1]]
    did, new_right = split_num(node[1])
    if did:
        return True, [node[0], new_right]
    return False, node

def reduce_snailfish(node):
    curr = deepcopy(node)
    while True:
        did_explode, _, curr, _ = explode(curr, 0)
        if did_explode:
            continue
        did_split, curr = split_num(curr)
        if not did_split:
            return curr

def snail_add(a, b):
    return reduce_snailfish([deepcopy(a), deepcopy(b)])

def magnitude(node) -> int:
    if isinstance(node, int):
        return node
    return 3 * magnitude(node[0]) + 2 * magnitude(node[1])

total = numbers[0]
for nxt in numbers[1:]:
    total = snail_add(total, nxt)

part1 = magnitude(total)
part2 = max(magnitude(snail_add(a, b)) for a, b in permutations(numbers, 2))

print(f"Day 18 - Part 1: {part1}")
print(f"Day 18 - Part 2: {part2}")