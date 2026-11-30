from pathlib import Path

prog = [(line[:3], int(line[4:])) for line in Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2020\Day08_2020\Day08_2020.txt").read_text().splitlines() if line]

def run(code: list[tuple[str, int]]) -> tuple[bool, int]:
    ip = acc = 0
    visited = set()
    while 0 <= ip < len(code):
        if ip in visited:
            return False, acc
        visited.add(ip)
        op, arg = code[ip]
        if op == "acc":
            acc += arg
            ip += 1
        elif op == "jmp":
            ip += arg
        else:
            ip += 1
    return ip == len(code), acc

print("Parte 1:", run(prog)[1])

for i, (op, arg) in enumerate(prog):
    if op in ("jmp", "nop"):
        patched = prog.copy()
        patched[i] = ("nop" if op == "jmp" else "jmp", arg)
        terminated, acc = run(patched)
        if terminated:
            print("Parte 2:", acc)
            break