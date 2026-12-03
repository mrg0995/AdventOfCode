from collections import Counter

INPUT_FILE = "Day11_2024.txt"

with open(INPUT_FILE, "r", encoding="utf-8") as f:
    stones = Counter(map(int, f.read().strip().split()))

def blink(counts: Counter[int]) -> Counter[int]:
    nxt: Counter[int] = Counter()
    for val, cnt in counts.items():
        if val == 0:
            nxt[1] += cnt
        else:
            s = str(val)
            if len(s) % 2 == 0:
                mid = len(s) // 2
                nxt[int(s[:mid])] += cnt
                nxt[int(s[mid:])] += cnt
            else:
                nxt[val * 2024] += cnt
    return nxt

cur = stones
for _ in range(25):
    cur = blink(cur)
part1 = sum(cur.values())

for _ in range(50):
    cur = blink(cur)
part2 = sum(cur.values())

print("Part 1:", part1)
print("Part 2:", part2)