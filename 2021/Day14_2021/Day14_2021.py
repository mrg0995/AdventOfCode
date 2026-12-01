from collections import Counter
from pathlib import Path

raw = Path("Day14_2021.txt").read_text(encoding="utf-8").replace("\r\n", "\n").strip()
template_block, rules_block = raw.split("\n\n")
template = template_block.strip()

rules: dict[str, str] = {}
for line in rules_block.splitlines():
    if line.strip():
        pair, ins = line.strip().split(" -> ")
        rules[pair] = ins

def polymer_diff(steps: int) -> int:
    pair_counts: Counter[str] = Counter()
    for i in range(len(template) - 1):
        pair_counts[template[i : i + 2]] += 1

    char_counts: Counter[str] = Counter(template)

    for _ in range(steps):
        next_pairs: Counter[str] = Counter()
        for pair, cnt in pair_counts.items():
            if pair in rules:
                ins = rules[pair]
                next_pairs[pair[0] + ins] += cnt
                next_pairs[ins + pair[1]] += cnt
                char_counts[ins] += cnt
            else:
                next_pairs[pair] += cnt
        pair_counts = next_pairs

    most = max(char_counts.values())
    least = min(char_counts.values())
    return most - least

print(f"Day 14 - Part 1: {polymer_diff(10)}")
print(f"Day 14 - Part 2: {polymer_diff(40)}")