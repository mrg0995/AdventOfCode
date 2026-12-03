from collections import Counter

INPUT_FILE = r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2024\input2024\Day01_2024.txt"

with open(INPUT_FILE, "r", encoding="utf-8") as f:
    lines = [line.strip() for line in f if line.strip()]

left = []
right = []
for line in lines:
    a, b = map(int, line.split())
    left.append(a)
    right.append(b)

part1 = sum(abs(a - b) for a, b in zip(sorted(left), sorted(right)))

counts = Counter(right)
part2 = sum(x * counts[x] for x in left)

print("Part 1:", part1)
print("Part 2:", part2)