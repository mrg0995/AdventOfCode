import math
from pathlib import Path

input_path = Path("Day06_2023.txt")
lines = [l for l in input_path.read_text(encoding="utf-8").splitlines() if l.strip()]

def ways_to_beat(t: int, d: int) -> int:
    disc = t * t - 4 * d
    if disc <= 0:
        return 0
    sqrt_d = math.sqrt(disc)
    lo = math.floor((t - sqrt_d) / 2.0) + 1
    hi = math.ceil((t + sqrt_d) / 2.0) - 1
    return max(0, hi - lo + 1)

def part1(data: list[str]) -> int:
    times = [int(x) for x in data[0].split(":", 1)[1].split()]
    dists = [int(x) for x in data[1].split(":", 1)[1].split()]
    ans = 1
    for t, d in zip(times, dists):
        ans *= ways_to_beat(t, d)
    return ans

def part2(data: list[str]) -> int:
    t = int("".join(data[0].split(":", 1)[1].split()))
    d = int("".join(data[1].split(":", 1)[1].split()))
    return ways_to_beat(t, d)

print("Part 1:", part1(lines))
print("Part 2:", part2(lines))