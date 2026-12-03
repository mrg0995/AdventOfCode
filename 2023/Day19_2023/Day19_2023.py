from pathlib import Path

input_path = Path("Day19_2023.txt")
raw = input_path.read_text(encoding="utf-8").replace("\r\n", "\n").strip()
wf_block, parts_block = raw.split("\n\n")

workflows = {}
for line in wf_block.splitlines():
    name, rest = line[:-1].split("{")
    rules = []
    for item in rest.split(","):
        if ":" in item:
            cond, dest = item.split(":")
            var = cond[0]
            op = cond[1]
            val = int(cond[2:])
            rules.append((var, op, val, dest))
        else:
            rules.append((None, None, None, item))
    workflows[name] = rules

parts = []
for line in parts_block.splitlines():
    part = {}
    for kv in line[1:-1].split(","):
        k, v = kv.split("=")
        part[k] = int(v)
    parts.append(part)

def is_accepted(part: dict[str, int]) -> bool:
    cur = "in"
    while cur not in ("A", "R"):
        for var, op, val, dest in workflows[cur]:
            if var is None:
                cur = dest
                break
            if (op == "<" and part[var] < val) or (op == ">" and part[var] > val):
                cur = dest
                break
    return cur == "A"

part1 = sum(sum(p.values()) for p in parts if is_accepted(p))

def count_ranges(wf_name: str, ranges: dict[str, tuple[int, int]]) -> int:
    if wf_name == "R":
        return 0
    if wf_name == "A":
        prod = 1
        for lo, hi in ranges.values():
            if lo > hi:
                return 0
            prod *= hi - lo + 1
        return prod

    total = 0
    cur_ranges = dict(ranges)
    for var, op, val, dest in workflows[wf_name]:
        if var is None:
            total += count_ranges(dest, cur_ranges)
            break

        lo, hi = cur_ranges[var]
        if op == "<":
            pass_r = (lo, min(hi, val - 1))
            fail_r = (max(lo, val), hi)
        else:
            pass_r = (max(lo, val + 1), hi)
            fail_r = (lo, min(hi, val))

        if pass_r[0] <= pass_r[1]:
            nxt = dict(cur_ranges)
            nxt[var] = pass_r
            total += count_ranges(dest, nxt)

        if fail_r[0] <= fail_r[1]:
            cur_ranges[var] = fail_r
        else:
            break

    return total

init_ranges = {"x": (1, 4000), "m": (1, 4000), "a": (1, 4000), "s": (1, 4000)}
part2 = count_ranges("in", init_ranges)

print("Part 1:", part1)
print("Part 2:", part2)