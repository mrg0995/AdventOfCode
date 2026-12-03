from collections import defaultdict

INPUT_FILE = "Day23_2024.txt"

adj: dict[str, set[str]] = defaultdict(set)
nodes: set[str] = set()

with open(INPUT_FILE, "r", encoding="utf-8") as f:
    for line in f:
        line = line.strip()
        if not line:
            continue
        u, v = line.split("-")
        adj[u].add(v)
        adj[v].add(u)
        nodes.add(u)
        nodes.add(v)

sorted_nodes = sorted(nodes)
n = len(sorted_nodes)
index_of = {name: i for i, name in enumerate(sorted_nodes)}

triangles_with_t = 0
for i in range(n):
    u = sorted_nodes[i]
    for j in range(i + 1, n):
        v = sorted_nodes[j]
        if v not in adj[u]:
            continue
        for k in range(j + 1, n):
            w = sorted_nodes[k]
            if w in adj[u] and w in adj[v]:
                if u.startswith("t") or v.startswith("t") or w.startswith("t"):
                    triangles_with_t += 1

part1 = triangles_with_t

best_clique: list[str] = []

def bron_kerbosch(r: set[str], p: set[str], x: set[str]) -> None:
    global best_clique
    if not p and not x:
        if len(r) > len(best_clique):
            best_clique = sorted(r)
        return

    union_px = p | x
    pivot = next(iter(union_px))
    candidates = p - adj[pivot]

    for v in list(candidates):
        bron_kerbosch(r | {v}, p & adj[v], x & adj[v])
        p.remove(v)
        x.add(v)

bron_kerbosch(set(), set(nodes), set())
part2 = ",".join(best_clique)

print("Part 1:", part1)
print("Part 2:", part2)