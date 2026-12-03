from pathlib import Path

input_path = Path("Day05_2023.txt")
blocks = input_path.read_text(encoding="utf-8").strip().split("\n\n")

seeds = [int(x) for x in blocks[0].split(":", 1)[1].split()]
maps = []
for block in blocks[1:]:
    ranges = []
    for line in block.splitlines()[1:]:
        dst, src, length = map(int, line.split())
        ranges.append((src, src + length, dst - src))
    maps.append(ranges)

def map_value(val: int, ranges) -> int:
    for start, end, delta in ranges:
        if start <= val < end:
            return val + delta
    return val

def part1() -> int:
    locs = []
    for s in seeds:
        cur = s
        for r in maps:
            cur = map_value(cur, r)
        locs.append(cur)
    return min(locs)

def map_intervals(intervals, ranges):
    result = []
    pending = list(intervals)
    for r_start, r_end, delta in ranges:
        next_pending = []
        for lo, hi in pending:
            if hi <= r_start or lo >= r_end:
                next_pending.append((lo, hi))
            else:
                if lo < r_start:
                    next_pending.append((lo, r_start))
                if hi > r_end:
                    next_pending.append((r_end, hi))
                ov_lo = max(lo, r_start)
                ov_hi = min(hi, r_end)
                result.append((ov_lo + delta, ov_hi + delta))
        pending = next_pending
    result.extend(pending)
    return result

def part2() -> int:
    intervals = [(seeds[i], seeds[i] + seeds[i + 1]) for i in range(0, len(seeds), 2)]
    for r in maps:
        intervals = map_intervals(intervals, r)
    return min(lo for lo, _ in intervals)

print("Part 1:", part1())
print("Part 2:", part2())