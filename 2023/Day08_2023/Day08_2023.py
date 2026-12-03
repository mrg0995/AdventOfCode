import math
from pathlib import Path

input_path = Path("Day08_2023.txt")
lines = [l.strip() for l in input_path.read_text(encoding="utf-8").splitlines() if l.strip()]

instructions = lines[0]
network = {}
for line in lines[1:]:
    node, rest = line.split("=")
    left, right = rest.strip().strip("()").split(",")
    network[node.strip()] = (left.strip(), right.strip())

def steps_until(start: str, is_goal) -> int:
    cur = start
    steps = 0
    n_inst = len(instructions)
    while not is_goal(cur):
        move = instructions[steps % n_inst]
        cur = network[cur][0 if move == "L" else 1]
        steps += 1
    return steps

def part1() -> int:
    return steps_until("AAA", lambda node: node == "ZZZ")

def part2() -> int:
    starts = [node for node in network if node.endswith("A")]
    cycles = [steps_until(s, lambda node: node.endswith("Z")) for s in starts]
    return math.lcm(*cycles)

print("Part 1:", part1())
print("Part 2:", part2())