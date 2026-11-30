import re
from functools import cache
from pathlib import Path

raw_rules, raw_msgs = Path("Day19_2020.txt").read_text().replace("\r\n", "\n").strip().split("\n\n")
rules: dict[int, list[list[int | str]]] = {}

for line in raw_rules.splitlines():
    idx_s, body = line.split(": ")
    idx = int(idx_s)
    if body.startswith('"'):
        rules[idx] = [[body.strip('"')]]
    else:
        alts = []
        for branch in body.split(" | "):
            alts.append([int(x) for x in branch.split()])
        rules[idx] = alts

msgs = raw_msgs.splitlines()

def matches_exact(msg: str, rule_id: int) -> bool:
    @cache
    def dp(pos: int, seq_tuple: tuple[int | str, ...]) -> bool:
        if not seq_tuple:
            return pos == len(msg)
        if pos >= len(msg):
            return False
        head, *tail = seq_tuple
        tail_t = tuple(tail)
        if isinstance(head, str):
            return msg[pos] == head and dp(pos + 1, tail_t)
        return any(
            dp(pos, tuple(alt) + tail_t)
            for alt in rules[head]
        )
    return dp(0, (rule_id,))

p1 = sum(matches_exact(m, 0) for m in msgs)

def matches_part2(msg: str) -> bool:
    def expand(rid: int, depth: int = 0) -> str:
        if depth > 20:
            return r"(?!)"
        parts = []
        for alt in rules[rid]:
            parts.append("".join(item if isinstance(item, str) else expand(item, depth + 1) for item in alt))
        return "(?:" + "|".join(parts) + ")"

    r42 = expand(42)
    r31 = expand(31)
    for n in range(1, 10):
        for m in range(n + 1, 12):
            pat = f"^(?:{r42}){{{m}}}(?:{r31}){{{n}}}$"
            if re.match(pat, msg):
                return True
    return False

p2 = sum(matches_part2(m) for m in msgs)

print("Parte 1:", p1)
print("Parte 2:", p2)