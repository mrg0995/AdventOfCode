from pathlib import Path

raw = Path("Day13_2021.txt").read_text(encoding="utf-8").replace("\r\n", "\n").strip()
pts_block, folds_block = raw.split("\n\n")

dots: set[tuple[int, int]] = set()
for line in pts_block.splitlines():
    if line.strip():
        x, y = map(int, line.strip().split(","))
        dots.add((x, y))

folds: list[tuple[str, int]] = []
for line in folds_block.splitlines():
    if line.strip():
        axis, val = line.strip().removeprefix("fold along ").split("=")
        folds.append((axis, int(val)))

def fold_dots(current: set[tuple[int, int]], axis: str, line_val: int) -> set[tuple[int, int]]:
    next_dots: set[tuple[int, int]] = set()
    for x, y in current:
        if axis == "x" and x > line_val:
            x = 2 * line_val - x
        elif axis == "y" and y > line_val:
            y = 2 * line_val - y
        next_dots.add((x, y))
    return next_dots

after_first = fold_dots(dots, folds[0][0], folds[0][1])
part1 = len(after_first)

current = set(dots)
for axis, val in folds:
    current = fold_dots(current, axis, val)

max_x = max(x for x, _ in current)
max_y = max(y for _, y in current)
code_lines = []
for y in range(max_y + 1):
    row = "".join("#" if (x, y) in current else "." for x in range(max_x + 1))
    code_lines.append(row)

print(f"Day 13 - Part 1: {part1}")
print("Day 13 - Part 2:")
print("\n".join(code_lines))