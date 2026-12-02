from pathlib import Path

def parse_monkeys(data: str) -> dict[str, str]:
    monkeys: dict[str, str] = {}
    for line in data.splitlines():
        line = line.strip()
        if not line:
            continue
        name, expr = line.split(":", 1)
        monkeys[name.strip()] = expr.strip()
    return monkeys

def eval_monkey(monkeys: dict[str, str], name: str, humn_override: int | None = None) -> int:
    if name == "humn" and humn_override is not None:
        return humn_override
    expr = monkeys[name]
    parts = expr.split()
    if len(parts) == 1:
        return int(parts[0])
    a, op, b = parts
    va = eval_monkey(monkeys, a, humn_override)
    vb = eval_monkey(monkeys, b, humn_override)
    if op == "+":
        return va + vb
    if op == "-":
        return va - vb
    if op == "*":
        return va * vb
    return va // vb

def depends_on_humn(monkeys: dict[str, str], name: str) -> bool:
    if name == "humn":
        return True
    parts = monkeys[name].split()
    if len(parts) == 1:
        return False
    return depends_on_humn(monkeys, parts[0]) or depends_on_humn(monkeys, parts[2])

def solve_for_humn(monkeys: dict[str, str], name: str, target: int) -> int:
    if name == "humn":
        return target
    a, op, b = monkeys[name].split()
    if depends_on_humn(monkeys, a):
        rhs = eval_monkey(monkeys, b)
        if op == "+":
            return solve_for_humn(monkeys, a, target - rhs)
        if op == "-":
            return solve_for_humn(monkeys, a, target + rhs)
        if op == "*":
            return solve_for_humn(monkeys, a, target // rhs)
        return solve_for_humn(monkeys, a, target * rhs)
    else:
        lhs = eval_monkey(monkeys, a)
        if op == "+":
            return solve_for_humn(monkeys, b, target - lhs)
        if op == "-":
            return solve_for_humn(monkeys, b, lhs - target)
        if op == "*":
            return solve_for_humn(monkeys, b, target // lhs)
        return solve_for_humn(monkeys, b, lhs // target)

def solve(data: str) -> tuple[int, int]:
    monkeys = parse_monkeys(data)
    part1 = eval_monkey(monkeys, "root")

    root_a, _, root_b = monkeys["root"].split()
    if depends_on_humn(monkeys, root_a):
        target = eval_monkey(monkeys, root_b)
        part2 = solve_for_humn(monkeys, root_a, target)
    else:
        target = eval_monkey(monkeys, root_a)
        part2 = solve_for_humn(monkeys, root_b, target)

    return part1, part2

if __name__ == "__main__":
    raw = Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2022\input2022\Day21_2022.txt").read_text(encoding="utf-8")
    p1, p2 = solve(raw)
    print(f"Part 1: {p1} | Part 2: {p2}")