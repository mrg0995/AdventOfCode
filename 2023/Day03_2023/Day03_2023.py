from collections import defaultdict
from pathlib import Path

input_path = Path("Day03_2023.txt")
grid = [l for l in input_path.read_text(encoding="utf-8").splitlines() if l.strip()]

rows, cols = len(grid), len(grid[0])

def solve(data: list[str]):
    part1_sum = 0
    gear_parts = defaultdict(list)

    for r in range(rows):
        c = 0
        while c < cols:
            if data[r][c].isdigit():
                start = c
                while c < cols and data[r][c].isdigit():
                    c += 1
                num = int(data[r][start:c])

                adj_symbols = set()
                adj_stars = set()
                for rr in range(max(0, r - 1), min(rows, r + 2)):
                    for cc in range(max(0, start - 1), min(cols, c + 1)):
                        ch = data[rr][cc]
                        if not ch.isdigit() and ch != ".":
                            adj_symbols.add((rr, cc))
                            if ch == "*":
                                adj_stars.add((rr, cc))

                if adj_symbols:
                    part1_sum += num
                for star in adj_stars:
                    gear_parts[star].append(num)
            else:
                c += 1

    part2_sum = sum(nums[0] * nums[1] for nums in gear_parts.values() if len(nums) == 2)
    return part1_sum, part2_sum

p1, p2 = solve(grid)
print("Part 1:", p1)
print("Part 2:", p2)