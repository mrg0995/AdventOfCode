from pathlib import Path

input_path = Path("Day01_2023.txt")
lines = input_path.read_text(encoding="utf-8").splitlines()

WORDS = {
    "one": "1", "two": "2", "three": "3",
    "four": "4", "five": "5", "six": "6",
    "seven": "7", "eight": "8", "nine": "9",
}

def part1(data: list[str]) -> int:
    total = 0
    for line in data:
        digits = [c for c in line if c.isdigit()]
        if digits:
            total += int(digits[0] + digits[-1])
    return total

def part2(data: list[str]) -> int:
    total = 0
    for line in data:
        found = []
        for i, ch in enumerate(line):
            if ch.isdigit():
                found.append(ch)
            else:
                for word, val in WORDS.items():
                    if line.startswith(word, i):
                        found.append(val)
                        break
        if found:
            total += int(found[0] + found[-1])
    return total

print("Part 1:", part1(lines))
print("Part 2:", part2(lines))