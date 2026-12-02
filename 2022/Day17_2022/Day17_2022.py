from pathlib import Path

SHAPES = [
    [(0, 0), (1, 0), (2, 0), (3, 0)],
    [(1, 0), (0, 1), (1, 1), (2, 1), (1, 2)],
    [(0, 0), (1, 0), (2, 0), (2, 1), (2, 2)],
    [(0, 0), (0, 1), (0, 2), (0, 3)],
    [(0, 0), (1, 0), (0, 1), (1, 1)],
]

def top_profile(chamber: set[tuple[int, int]], max_y: int, depth: int = 30) -> tuple[int, ...]:
    floor = max(0, max_y - depth)
    profile = []
    for y in range(max_y, floor - 1, -1):
        mask = 0
        for x in range(7):
            if (x, y) in chamber:
                mask |= 1 << x
        profile.append(mask)
    return tuple(profile)

def simulate_rocks(jets: str, total_rocks: int) -> int:
    chamber: set[tuple[int, int]] = {(x, 0) for x in range(7)}
    max_y = 0
    jet_idx = 0
    num_jets = len(jets)
    seen: dict[tuple[int, int, tuple[int, ...]], tuple[int, int]] = {}
    extra_height = 0
    rock_idx = 0

    while rock_idx < total_rocks:
        shape = SHAPES[rock_idx % len(SHAPES)]
        x0, y0 = 2, max_y + 4

        while True:
            jet = jets[jet_idx % num_jets]
            jet_idx += 1
            dx = 1 if jet == ">" else -1
            if all(0 <= x0 + dx + sx < 7 and (x0 + dx + sx, y0 + sy) not in chamber for sx, sy in shape):
                x0 += dx

            if all((x0 + sx, y0 - 1 + sy) not in chamber for sx, sy in shape):
                y0 -= 1
            else:
                for sx, sy in shape:
                    nx, ny = x0 + sx, y0 + sy
                    chamber.add((nx, ny))
                    if ny > max_y:
                        max_y = ny
                break

        rock_idx += 1

        if extra_height == 0 and max_y > 40:
            state = (rock_idx % len(SHAPES), jet_idx % num_jets, top_profile(chamber, max_y))
            if state in seen:
                prev_rocks, prev_y = seen[state]
                cycle_rocks = rock_idx - prev_rocks
                cycle_gain = max_y - prev_y
                remaining = total_rocks - rock_idx
                cycles = remaining // cycle_rocks
                if cycles > 0:
                    extra_height = cycles * cycle_gain
                    rock_idx += cycles * cycle_rocks
            else:
                seen[state] = (rock_idx, max_y)

    return max_y + extra_height

def solve(data: str) -> tuple[int, int]:
    jets = data.strip()
    return simulate_rocks(jets, 2022), simulate_rocks(jets, 1_000_000_000_000)

if __name__ == "__main__":
    raw = Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2022\input2022\Day17_2022.txt").read_text(encoding="utf-8")
    p1, p2 = solve(raw)
    print(f"Part 1: {p1} | Part 2: {p2}")