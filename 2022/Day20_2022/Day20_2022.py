from pathlib import Path

def mix(values: list[int], rounds: int) -> int:
    n = len(values)
    indexed = list(enumerate(values))

    for _ in range(rounds):
        for orig_idx, val in enumerate(values):
            if val == 0:
                continue
            cur_pos = next(i for i, item in enumerate(indexed) if item[0] == orig_idx)
            item = indexed.pop(cur_pos)
            new_pos = (cur_pos + val) % (n - 1)
            indexed.insert(new_pos, item)

    zero_pos = next(i for i, (_, v) in enumerate(indexed) if v == 0)
    return (
        indexed[(zero_pos + 1000) % n][1]
        + indexed[(zero_pos + 2000) % n][1]
        + indexed[(zero_pos + 3000) % n][1]
    )

def solve(data: str) -> tuple[int, int]:
    nums = [int(line.strip()) for line in data.splitlines() if line.strip()]
    part1 = mix(nums, 1)
    key = 811589153
    part2 = mix([x * key for x in nums], 10)
    return part1, part2

if __name__ == "__main__":
    raw = Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2022\input2022\Day20_2022.txt").read_text(encoding="utf-8")
    p1, p2 = solve(raw)
    print(f"Part 1: {p1} | Part 2: {p2}")