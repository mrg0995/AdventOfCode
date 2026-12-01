from pathlib import Path

commands = [
    (parts[0], int(parts[1]))
    for line in Path("Day02_2021.txt").read_text(encoding="utf-8").splitlines()
    if line.strip()
    for parts in [line.split()]
]

pos1 = depth1 = 0
for cmd, val in commands:
    if cmd == "forward":
        pos1 += val
    elif cmd == "down":
        depth1 += val
    elif cmd == "up":
        depth1 -= val

pos2 = depth2 = aim = 0
for cmd, val in commands:
    if cmd == "down":
        aim += val
    elif cmd == "up":
        aim -= val
    elif cmd == "forward":
        pos2 += val
        depth2 += aim * val

print(f"Day 2 - Part 1: {pos1 * depth1}")
print(f"Day 2 - Part 2: {pos2 * depth2}")