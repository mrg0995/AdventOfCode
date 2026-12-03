import re

INPUT_FILE = "Day03_2024.txt"

with open(INPUT_FILE, "r", encoding="utf-8") as f:
    data = f.read()

part1 = sum(
    int(a) * int(b) for a, b in re.findall(r"mul\((\d{1,3}),(\d{1,3})\)", data)
)

enabled = True
part2 = 0
for match in re.finditer(r"mul\((\d{1,3}),(\d{1,3})\)|do\(\)|don't\(\)", data):
    tok = match.group(0)
    if tok == "do()":
        enabled = True
    elif tok == "don't()":
        enabled = False
    elif enabled:
        part2 += int(match.group(1)) * int(match.group(2))

print("Part 1:", part1)
print("Part 2:", part2)