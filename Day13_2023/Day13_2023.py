from pathlib import Path

input_path = Path("Day13_2023.txt")
raw = input_path.read_text(encoding="utf-8").replace("\r\n", "\n").strip()
blocks = [b.splitlines() for b in raw.split("\n\n") if b.strip()]

def find_reflection_summary(grid: list[str], target_smudges: int) -> int:
    rows, cols = len(grid), len(grid[0])

    for r in range(1, rows):
        mismatches = 0
        top, bot = r - 1, r
        while top >= 0 and bot < rows:
            for c in range(cols):
                if grid[top][c] != grid[bot][c]:
                    mismatches += 1
            top -= 1
            bot += 1
        if mismatches == target_smudges:
            return 100 * r

    for c in range(1, cols):
        mismatches = 0
        left, right = c - 1, c
        while left >= 0 and right < cols:
            for r in range(rows):
                if grid[r][left] != grid[r][right]:
                    mismatches += 1
            left -= 1
            right += 1
        if mismatches == target_smudges:
            return c

    return 0

part1 = sum(find_reflection_summary(b, 0) for b in blocks)
part2 = sum(find_reflection_summary(b, 1) for b in blocks)

print("Part 1:", part1)
print("Part 2:", part2)