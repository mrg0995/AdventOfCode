from functools import lru_cache
from pathlib import Path

input_path = Path("Day12_2023.txt")
lines = [l for l in input_path.read_text(encoding="utf-8").splitlines() if l.strip()]

records = []
for line in lines:
    pat, grp_str = line.split()
    groups = tuple(int(x) for x in grp_str.split(","))
    records.append((pat, groups))

def count_arrangements(pattern: str, groups: tuple[int, ...]) -> int:
    @lru_cache(None)
    def dp(i: int, g_idx: int, cur_len: int) -> int:
        if i == len(pattern):
            if g_idx == len(groups) and cur_len == 0:
                return 1
            if g_idx == len(groups) - 1 and cur_len == groups[g_idx]:
                return 1
            return 0

        ans = 0
        ch = pattern[i]

        if ch in (".", "?"):
            if cur_len == 0:
                ans += dp(i + 1, g_idx, 0)
            elif g_idx < len(groups) and cur_len == groups[g_idx]:
                ans += dp(i + 1, g_idx + 1, 0)

        if ch in ("#", "?"):
            if g_idx < len(groups) and cur_len < groups[g_idx]:
                ans += dp(i + 1, g_idx, cur_len + 1)

        return ans

    return dp(0, 0, 0)

part1 = sum(count_arrangements(p, g) for p, g in records)
part2 = sum(
    count_arrangements("?".join([p] * 5), g * 5)
    for p, g in records
)

print("Part 1:", part1)
print("Part 2:", part2)