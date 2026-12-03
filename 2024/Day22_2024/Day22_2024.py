from collections import defaultdict

INPUT_FILE = "Day22_2024.txt"
MOD = 16_777_216

def next_secret(s: int) -> int:
    s = ((s * 64) ^ s) % MOD
    s = ((s // 32) ^ s) % MOD
    s = ((s * 2048) ^ s) % MOD
    return s

initial_secrets: list[int] = []
with open(INPUT_FILE, "r", encoding="utf-8") as f:
    for line in f:
        line = line.strip()
        if line:
            initial_secrets.append(int(line))

part1 = 0
seq_totals: dict[tuple[int, int, int, int], int] = defaultdict(int)

for secret in initial_secrets:
    s = secret
    prices = [s % 10]
    for _ in range(2000):
        s = next_secret(s)
        prices.append(s % 10)
    part1 += s

    seen_in_buyer: set[tuple[int, int, int, int]] = set()
    for i in range(1, len(prices) - 3):
        d1 = prices[i] - prices[i - 1]
        d2 = prices[i + 1] - prices[i]
        d3 = prices[i + 2] - prices[i + 1]
        d4 = prices[i + 3] - prices[i + 2]
        quad = (d1, d2, d3, d4)
        if quad not in seen_in_buyer:
            seen_in_buyer.add(quad)
            seq_totals[quad] += prices[i + 3]

part2 = max(seq_totals.values(), default=0)

print("Part 1:", part1)
print("Part 2:", part2)