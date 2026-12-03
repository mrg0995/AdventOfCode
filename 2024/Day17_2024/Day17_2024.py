import re

INPUT_FILE = "Day17_2024.txt"

with open(INPUT_FILE, "r", encoding="utf-8") as f:
    text = f.read()

nums = list(map(int, re.findall(r"\d+", text)))
init_a, init_b, init_c = nums[0], nums[1], nums[2]
program = nums[3:]

def run_program(reg_a: int, reg_b: int, reg_c: int, prog: list[int]) -> list[int]:
    a, b, c = reg_a, reg_b, reg_c
    ip = 0
    out: list[int] = []

    def combo(op: int) -> int:
        if op <= 3:
            return op
        if op == 4:
            return a
        if op == 5:
            return b
        if op == 6:
            return c
        raise ValueError(f"Invalid combo operand: {op}")

    while ip < len(prog) - 1:
        opcode = prog[ip]
        operand = prog[ip + 1]

        if opcode == 0:
            a //= 1 << combo(operand)
            ip += 2
        elif opcode == 1:
            b ^= operand
            ip += 2
        elif opcode == 2:
            b = combo(operand) % 8
            ip += 2
        elif opcode == 3:
            if a != 0:
                ip = operand
            else:
                ip += 2
        elif opcode == 4:
            b ^= c
            ip += 2
        elif opcode == 5:
            out.append(combo(operand) % 8)
            ip += 2
        elif opcode == 6:
            b = a // (1 << combo(operand))
            ip += 2
        elif opcode == 7:
            c = a // (1 << combo(operand))
            ip += 2

    return out

part1 = ",".join(map(str, run_program(init_a, init_b, init_c, program)))

def find_quine_a(prog: list[int]) -> int | None:
    def backtrack(idx: int, cur_a: int) -> int | None:
        if idx < 0:
            return cur_a
        target_suffix = prog[idx:]
        for low3 in range(8):
            cand_a = (cur_a << 3) | low3
            if run_program(cand_a, init_b, init_c, prog) == target_suffix:
                res = backtrack(idx - 1, cand_a)
                if res is not None:
                    return res
        return None

    return backtrack(len(prog) - 1, 0)

part2 = find_quine_a(program)

print("Part 1:", part1)
print("Part 2:", part2)