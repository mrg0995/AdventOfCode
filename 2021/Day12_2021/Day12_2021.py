from collections import defaultdict
from pathlib import Path

adj: dict[str, list[str]] = defaultdict(list)
for line in Path("Day12_2021.txt").read_text(encoding="utf-8").splitlines():
    if not line.strip():
        continue
    a, b = line.strip().split("-")
    adj[a].append(b)
    adj[b].append(a)

def count_paths(allow_one_twice: bool) -> int:
    def dfs(node: str, visited_small: set[str], used_twice: bool) -> int:
        if node == "end":
            return 1
        total = 0
        for nxt in adj[node]:
            if nxt == "start":
                continue
            is_small = nxt.islower()
            if not is_small:
                total += dfs(nxt, visited_small, used_twice)
            elif nxt not in visited_small:
                total += dfs(nxt, visited_small | {nxt}, used_twice)
            elif allow_one_twice and not used_twice:
                total += dfs(nxt, visited_small, True)
        return total

    return dfs("start", {"start"}, False)

print(f"Day 12 - Part 1: {count_paths(allow_one_twice=False)}")
print(f"Day 12 - Part 2: {count_paths(allow_one_twice=True)}")