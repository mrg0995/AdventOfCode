from pathlib import Path

entries = []
for line in Path("Day08_2021.txt").read_text(encoding="utf-8").splitlines():
    if not line.strip():
        continue
    left, right = line.split(" | ")
    patterns = [frozenset(p) for p in left.split()]
    outputs = [frozenset(o) for o in right.split()]
    entries.append((patterns, outputs))

unique_lengths = {2, 3, 4, 7}
part1 = sum(1 for _, out in entries for seg in out if len(seg) in unique_lengths)

def decode_entry(patterns: list[frozenset[str]], outputs: list[frozenset[str]]) -> int:
    d1 = next(p for p in patterns if len(p) == 2)
    d4 = next(p for p in patterns if len(p) == 4)
    d7 = next(p for p in patterns if len(p) == 3)
    d8 = next(p for p in patterns if len(p) == 7)

    len6 = [p for p in patterns if len(p) == 6]
    d6 = next(p for p in len6 if not d1.issubset(p))
    d9 = next(p for p in len6 if d4.issubset(p))
    d0 = next(p for p in len6 if p != d6 and p != d9)

    len5 = [p for p in patterns if len(p) == 5]
    d3 = next(p for p in len5 if d1.issubset(p))
    d5 = next(p for p in len5 if p.issubset(d6))
    d2 = next(p for p in len5 if p != d3 and p != d5)

    mapping = {
        d0: "0", d1: "1", d2: "2", d3: "3", d4: "4",
        d5: "5", d6: "6", d7: "7", d8: "8", d9: "9",
    }
    return int("".join(mapping[o] for o in outputs))

part2 = sum(decode_entry(p, o) for p, o in entries)

print(f"Day 8 - Part 1: {part1}")
print(f"Day 8 - Part 2: {part2}")