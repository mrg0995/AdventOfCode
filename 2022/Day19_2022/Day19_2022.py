import math
import re
from pathlib import Path

def parse_blueprints(lines: list[str]) -> list[tuple[int, tuple[tuple[int, ...], ...]]]:
    blueprints = []
    pattern = re.compile(
        r"Blueprint (\d+): "
        r"Each ore robot costs (\d+) ore\. "
        r"Each clay robot costs (\d+) ore\. "
        r"Each obsidian robot costs (\d+) ore and (\d+) clay\. "
        r"Each geode robot costs (\d+) ore and (\d+) obsidian\."
    )
    for line in lines:
        m = pattern.search(line.strip())
        if not m:
            continue
        nums = list(map(int, m.groups()))
        bp_id = nums[0]
        costs = (
            (nums[1], 0, 0, 0),
            (nums[2], 0, 0, 0),
            (nums[3], nums[4], 0, 0),
            (nums[5], 0, nums[6], 0),
        )
        blueprints.append((bp_id, costs))
    return blueprints

def max_geodes_for_blueprint(costs: tuple[tuple[int, ...], ...], minutes: int) -> int:
    max_ore_cost = max(c[0] for c in costs)
    max_clay_cost = costs[2][1]
    max_obs_cost = costs[3][2]

    best = 0
    seen: set[tuple] = set()

    def dfs(
        t: int,
        r0: int,
        r1: int,
        r2: int,
        r3: int,
        m0: int,
        m1: int,
        m2: int,
        m3: int,
    ) -> None:
        nonlocal best
        rem = minutes - t
        if rem <= 0:
            if m3 > best:
                best = m3
            return

        optimistic = m3 + r3 * rem + rem * (rem - 1) // 2
        if optimistic <= best:
            return

        capped_m0 = min(m0, rem * max_ore_cost - r0 * (rem - 1))
        capped_m1 = min(m1, rem * max_clay_cost - r1 * (rem - 1))
        capped_m2 = min(m2, rem * max_obs_cost - r2 * (rem - 1))

        state = (t, r0, r1, r2, r3, max(0, capped_m0), max(0, capped_m1), max(0, capped_m2), m3)
        if state in seen:
            return
        seen.add(state)

        c3 = costs[3]
        if r2 > 0:
            wait = max(0, math.ceil((c3[0] - m0) / r0), math.ceil((c3[2] - m2) / r2))
            if t + wait + 1 <= minutes:
                dfs(
                    t + wait + 1,
                    r0,
                    r1,
                    r2,
                    r3 + 1,
                    m0 + r0 * (wait + 1) - c3[0],
                    m1 + r1 * (wait + 1),
                    m2 + r2 * (wait + 1) - c3[2],
                    m3 + r3 * (wait + 1),
                )

        c2 = costs[2]
        if r1 > 0 and r2 < max_obs_cost:
            wait = max(0, math.ceil((c2[0] - m0) / r0), math.ceil((c2[1] - m1) / r1))
            if t + wait + 1 <= minutes:
                dfs(
                    t + wait + 1,
                    r0,
                    r1,
                    r2 + 1,
                    r3,
                    m0 + r0 * (wait + 1) - c2[0],
                    m1 + r1 * (wait + 1) - c2[1],
                    m2 + r2 * (wait + 1),
                    m3 + r3 * (wait + 1),
                )

        c1 = costs[1]
        if r1 < max_clay_cost:
            wait = max(0, math.ceil((c1[0] - m0) / r0))
            if t + wait + 1 <= minutes:
                dfs(
                    t + wait + 1,
                    r0,
                    r1 + 1,
                    r2,
                    r3,
                    m0 + r0 * (wait + 1) - c1[0],
                    m1 + r1 * (wait + 1),
                    m2 + r2 * (wait + 1),
                    m3 + r3 * (wait + 1),
                )

        c0 = costs[0]
        if r0 < max_ore_cost:
            wait = max(0, math.ceil((c0[0] - m0) / r0))
            if t + wait + 1 <= minutes:
                dfs(
                    t + wait + 1,
                    r0 + 1,
                    r1,
                    r2,
                    r3,
                    m0 + r0 * (wait + 1) - c0[0],
                    m1 + r1 * (wait + 1),
                    m2 + r2 * (wait + 1),
                    m3 + r3 * (wait + 1),
                )

        final_geodes = m3 + r3 * rem
        if final_geodes > best:
            best = final_geodes

    dfs(0, 1, 0, 0, 0, 0, 0, 0, 0)
    return best

def solve_day19(lines: list[str]) -> tuple[int, int]:
    blueprints = parse_blueprints(lines)
    part1 = sum(bp_id * max_geodes_for_blueprint(costs, 24) for bp_id, costs in blueprints)

    part2 = 1
    for _, costs in blueprints[:3]:
        part2 *= max_geodes_for_blueprint(costs, 32)

    return part1, part2

if __name__ == "__main__":
    data = Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2022\input2022\Day19_2022.txt").read_text().splitlines()
    p1, p2 = solve_day19(data)
    print(f"Día 19 - Parte 1: {p1}, Parte 2: {p2}")