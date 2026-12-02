from collections import deque
from functools import lru_cache
from pathlib import Path
import re

def parse_valves(data: str) -> tuple[dict[str, int], dict[str, list[str]]]:
    rates: dict[str, int] = {}
    graph: dict[str, list[str]] = {}
    for line in data.splitlines():
        line = line.strip()
        if not line:
            continue
        m = re.match(
            r"Valve ([A-Z]{2}) has flow rate=(\d+); tunnels? leads? to valves? (.+)",
            line,
        )
        if not m:
            continue
        v, rate_s, targets_s = m.groups()
        rates[v] = int(rate_s)
        graph[v] = [t.strip() for t in targets_s.split(",")]
    return rates, graph

def shortest_paths(graph: dict[str, list[str]], start: str) -> dict[str, int]:
    dist = {start: 0}
    q = deque([start])
    while q:
        cur = q.popleft()
        for nxt in graph[cur]:
            if nxt not in dist:
                dist[nxt] = dist[cur] + 1
                q.append(nxt)
    return dist

def solve(data: str) -> tuple[int, int]:
    rates, graph = parse_valves(data)
    useful = sorted([v for v, r in rates.items() if r > 0])
    idx_map = {v: i for i, v in enumerate(useful)}
    n = len(useful)

    all_nodes = ["AA"] + useful
    sp: dict[str, dict[str, int]] = {u: shortest_paths(graph, u) for u in all_nodes}

    @lru_cache(maxsize=None)
    def dfs_solo(cur: str, time_left: int, mask: int) -> int:
        best = 0
        for i, nxt in enumerate(useful):
            bit = 1 << i
            if mask & bit:
                continue
            cost = sp[cur][nxt] + 1
            if time_left > cost:
                rem = time_left - cost
                gain = rates[nxt] * rem + dfs_solo(nxt, rem, mask | bit)
                if gain > best:
                    best = gain
        return best

    part1 = dfs_solo("AA", 30, 0)

    best_by_mask: dict[int, int] = {}

    def dfs_collect(cur: str, time_left: int, mask: int, acc: int) -> None:
        if acc > best_by_mask.get(mask, 0):
            best_by_mask[mask] = acc
        for i, nxt in enumerate(useful):
            bit = 1 << i
            if mask & bit:
                continue
            cost = sp[cur][nxt] + 1
            if time_left > cost:
                rem = time_left - cost
                dfs_collect(nxt, rem, mask | bit, acc + rates[nxt] * rem)

    dfs_collect("AA", 26, 0, 0)

    full_mask = (1 << n) - 1
    items = list(best_by_mask.items())
    part2 = 0
    for m1, f1 in items:
        for m2, f2 in items:
            if (m1 & m2) == 0 and f1 + f2 > part2:
                part2 = f1 + f2

    if full_mask in best_by_mask and best_by_mask[full_mask] > part2:
        part2 = best_by_mask[full_mask]

    return part1, part2

if __name__ == "__main__":
    raw = Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2022\input2022\Day16_2022.txt").read_text(encoding="utf-8")
    p1, p2 = solve(raw)
    print(f"Part 1: {p1} | Part 2: {p2}")