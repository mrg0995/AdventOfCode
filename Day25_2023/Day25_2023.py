from collections import deque
from pathlib import Path

input_path = Path("Day25_2023.txt")
lines = [l for l in input_path.read_text(encoding="utf-8").splitlines() if l.strip()]

adj = {}
for line in lines:
    u, vs = line.split(":")
    u = u.strip()
    for v in vs.split():
        adj.setdefault(u, set()).add(v)
        adj.setdefault(v, set()).add(u)

nodes = list(adj.keys())

def max_flow_and_reachable(source: str, sink: str) -> tuple[int, int]:
    flow = {}
    total_flow = 0

    while True:
        parent = {source: None}
        q = deque([source])
        while q and sink not in parent:
            u = q.popleft()
            for v in adj[u]:
                if v not in parent and 1 - flow.get((u, v), 0) > 0:
                    parent[v] = u
                    q.append(v)

        if sink not in parent:
            return total_flow, len(parent)

        total_flow += 1
        cur = sink
        while cur != source:
            prev = parent[cur]
            flow[(prev, cur)] = flow.get((prev, cur), 0) + 1
            flow[(cur, prev)] = flow.get((cur, prev), 0) - 1
            cur = prev

src = nodes[0]
part1 = 0
for target in nodes[1:]:
    cut_size, group_a = max_flow_and_reachable(src, target)
    if cut_size == 3:
        part1 = group_a * (len(nodes) - group_a)
        break

print("Part 1:", part1)