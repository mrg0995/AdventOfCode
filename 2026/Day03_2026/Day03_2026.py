from pathlib import Path

def parse_trees(text: str) -> set[tuple[int, int]]:
    trees: set[tuple[int, int]] = set()
    for r, line in enumerate(text.splitlines()):
        for c, ch in enumerate(line.strip()):
            if ch == "#":
                trees.add((r, c))
    return trees

def part1(trees: set[tuple[int, int]]) -> int:
    count = 0
    by_row: dict[int, list[int]] = {}
    for r, c in trees:
        by_row.setdefault(r, []).append(c)

    for r, cols in by_row.items():
        cols.sort()
        for i in range(len(cols)):
            for j in range(i + 1, len(cols)):
                c1, c2 = cols[i], cols[j]
                d = c2 - c1
                if (r + d, c1) in trees and (r + d, c2) in trees:
                    count += 1
    return count

def part2(trees: set[tuple[int, int]]) -> int:
    tree_list = list(trees)
    directed_matches = 0

    for r1, c1 in tree_list:
        for r2, c2 in tree_list:
            if (r1, c1) == (r2, c2):
                continue
            dr = r2 - r1
            dc = c2 - c1
            p3 = (r1 - dc, c1 + dr)
            p4 = (r2 - dc, c2 + dr)
            if p3 in trees and p4 in trees:
                directed_matches += 1

    return directed_matches // 4

def main() -> None:
    puzzle_input = Path("Day03_2026").read_text(encoding="utf-8")
    trees = parse_trees(puzzle_input)
    print("Parte 1:", part1(trees))
    print("Parte 2:", part2(trees))

if __name__ == "__main__":
    main()