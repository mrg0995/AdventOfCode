from pathlib import Path

nums = [
    line.strip()
    for line in Path("Day03_2021.txt").read_text(encoding="utf-8").splitlines()
    if line.strip()
]
width = len(nums[0])

gamma_bits = []
epsilon_bits = []
for col in range(width):
    ones = sum(1 for n in nums if n[col] == "1")
    zeros = len(nums) - ones
    if ones >= zeros:
        gamma_bits.append("1")
        epsilon_bits.append("0")
    else:
        gamma_bits.append("0")
        epsilon_bits.append("1")

gamma = int("".join(gamma_bits), 2)
epsilon = int("".join(epsilon_bits), 2)

def filter_rating(candidates: list[str], most_common: bool) -> int:
    pool = list(candidates)
    for col in range(width):
        if len(pool) == 1:
            break
        ones = sum(1 for n in pool if n[col] == "1")
        zeros = len(pool) - ones
        if most_common:
            keep = "1" if ones >= zeros else "0"
        else:
            keep = "0" if zeros <= ones else "1"
        pool = [n for n in pool if n[col] == keep]
    return int(pool[0], 2)

oxygen = filter_rating(nums, most_common=True)
co2 = filter_rating(nums, most_common=False)

print(f"Day 3 - Part 1: {gamma * epsilon}")
print(f"Day 3 - Part 2: {oxygen * co2}")