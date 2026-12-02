from pathlib import Path
import re

def parse_sensors(data: str) -> list[tuple[int, int, int, int, int]]:
    sensors = []
    for line in data.splitlines():
        if not line.strip():
            continue
        sx, sy, bx, by = map(int, re.findall(r"-?\d+", line))
        dist = abs(sx - bx) + abs(sy - by)
        sensors.append((sx, sy, bx, by, dist))
    return sensors

def merged_intervals_at_row(sensors: list[tuple[int, int, int, int, int]], y: int) -> list[tuple[int, int]]:
    intervals = []
    for sx, sy, _, _, dist in sensors:
        rem = dist - abs(sy - y)
        if rem >= 0:
            intervals.append((sx - rem, sx + rem))
    intervals.sort()
    merged: list[tuple[int, int]] = []
    for lo, hi in intervals:
        if not merged or lo > merged[-1][1] + 1:
            merged.append((lo, hi))
        else:
            merged[-1] = (merged[-1][0], max(merged[-1][1], hi))
    return merged

def part1_count(sensors: list[tuple[int, int, int, int, int]], y: int = 2_000_000) -> int:
    merged = merged_intervals_at_row(sensors, y)
    covered = sum(hi - lo + 1 for lo, hi in merged)
    beacons_on_y = {bx for _, _, bx, by, _ in sensors if by == y and any(lo <= bx <= hi for lo, hi in merged)}
    return covered - len(beacons_on_y)

def part2_tuning_freq(sensors: list[tuple[int, int, int, int, int]], bound: int = 4_000_000) -> int:
    pos_lines: set[int] = set()
    neg_lines: set[int] = set()
    for sx, sy, _, _, dist in sensors:
        d = dist + 1
        pos_lines.add(sy - sx + d)
        pos_lines.add(sy - sx - d)
        neg_lines.add(sx + sy + d)
        neg_lines.add(sx + sy - d)

    for p in pos_lines:
        for n in neg_lines:
            if (n - p) % 2 != 0:
                continue
            x = (n - p) // 2
            y = (n + p) // 2
            if 0 <= x <= bound and 0 <= y <= bound:
                if all(abs(x - sx) + abs(y - sy) > dist for sx, sy, _, _, dist in sensors):
                    return x * 4_000_000 + y
    return -1

def solve(data: str) -> tuple[int, int]:
    sensors = parse_sensors(data)
    return part1_count(sensors, 2_000_000), part2_tuning_freq(sensors, 4_000_000)

if __name__ == "__main__":
    raw = Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2022\input2022\Day15_2022.txt").read_text(encoding="utf-8")
    p1, p2 = solve(raw)
    print(f"Part 1: {p1} | Part 2: {p2}")