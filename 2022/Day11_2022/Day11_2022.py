from collections import deque
from math import prod
from pathlib import Path
import re

class Monkey:
    def __init__(
        self,
        items: list[int],
        op_kind: str,
        op_val: int | None,
        div: int,
        true_target: int,
        false_target: int,
    ) -> None:
        self.items = deque(items)
        self.op_kind = op_kind
        self.op_val = op_val
        self.div = div
        self.true_target = true_target
        self.false_target = false_target
        self.inspections = 0

    def apply_op(self, old: int) -> int:
        if self.op_kind == "square":
            return old * old
        if self.op_kind == "add":
            return old + (self.op_val or 0)
        return old * (self.op_val or 1)

def parse_monkeys(data: str) -> list[Monkey]:
    monkeys: list[Monkey] = []
    for block in data.strip().split("\n\n"):
        lines = [ln.strip() for ln in block.splitlines() if ln.strip()]
        items = [int(x) for x in re.findall(r"\d+", lines[1])]

        op_part = lines[2].split("=", 1)[1].strip()
        if op_part == "old * old":
            op_kind, op_val = "square", None
        elif "+" in op_part:
            op_kind, op_val = "add", int(op_part.split("+")[1].strip())
        else:
            op_kind, op_val = "mul", int(op_part.split("*")[1].strip())

        div = int(re.search(r"\d+", lines[3]).group())
        t_tgt = int(re.search(r"\d+", lines[4]).group())
        f_tgt = int(re.search(r"\d+", lines[5]).group())
        monkeys.append(Monkey(items, op_kind, op_val, div, t_tgt, f_tgt))
    return monkeys

def run_rounds(data: str, rounds: int, relief_div3: bool) -> int:
    monkeys = parse_monkeys(data)
    mod = prod(m.div for m in monkeys)

    for _ in range(rounds):
        for m in monkeys:
            while m.items:
                m.inspections += 1
                worry = m.apply_op(m.items.popleft())
                if relief_div3:
                    worry //= 3
                else:
                    worry %= mod
                target = m.true_target if worry % m.div == 0 else m.false_target
                monkeys[target].items.append(worry)

    top2 = sorted((m.inspections for m in monkeys), reverse=True)[:2]
    return top2[0] * top2[1]

def solve(data: str) -> tuple[int, int]:
    return run_rounds(data, 20, True), run_rounds(data, 10_000, False)

if __name__ == "__main__":
    raw = Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2022\input2022\Day11_2022.txt").read_text(encoding="utf-8")
    p1, p2 = solve(raw)
    print(f"Part 1: {p1} | Part 2: {p2}")