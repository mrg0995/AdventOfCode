INPUT_FILE = "Day24_2024.txt"

with open(INPUT_FILE, "r", encoding="utf-8") as f:
    raw = f.read().replace("\r\n", "\n").strip()

wires_block, gates_block = raw.split("\n\n")

initial_values: dict[str, int] = {}
for line in wires_block.splitlines():
    name, val = line.split(":")
    initial_values[name.strip()] = int(val.strip())

gates: list[tuple[str, str, str, str]] = []
for line in gates_block.splitlines():
    parts = line.strip().split()
    if len(parts) == 5:
        in1, op, in2, _, out = parts
        gates.append((in1, op, in2, out))

def eval_circuit(vals: dict[str, int], gate_list: list[tuple[str, str, str, str]]) -> dict[str, int]:
    env = dict(vals)
    pending = list(gate_list)
    while pending:
        next_pending = []
        progressed = False
        for in1, op, in2, out in pending:
            if in1 in env and in2 in env:
                a, b = env[in1], env[in2]
                if op == "AND":
                    env[out] = a & b
                elif op == "OR":
                    env[out] = a | b
                elif op == "XOR":
                    env[out] = a ^ b
                progressed = True
            else:
                next_pending.append((in1, op, in2, out))
        if not progressed:
            break
        pending = next_pending
    return env

evaluated = eval_circuit(initial_values, gates)
z_wires = sorted((k for k in evaluated if k.startswith("z")), reverse=True)
part1 = int("".join(str(evaluated[w]) for w in z_wires), 2)

max_z_num = max(int(w[1:]) for w in z_wires)
last_z = f"z{max_z_num:02d}"

swapped: set[str] = set()
for in1, op, in2, out in gates:
    if out.startswith("z") and out != last_z and op != "XOR":
        swapped.add(out)
    if op == "XOR" and not out.startswith("z"):
        has_xy = (in1[0] in ("x", "y") and in2[0] in ("x", "y"))
        if not has_xy:
            swapped.add(out)
    if op == "AND" and not ({in1, in2} == {"x00", "y00"}):
        feeds_or = any(out in (g_in1, g_in2) and g_op == "OR" for g_in1, g_op, g_in2, _ in gates)
        if not feeds_or:
            swapped.add(out)
    if op == "XOR" and {in1[0], in2[0]} == {"x", "y"} and not ({in1, in2} == {"x00", "y00"}):
        feeds_xor = any(out in (g_in1, g_in2) and g_op == "XOR" for g_in1, g_op, g_in2, _ in gates)
        if not feeds_xor:
            swapped.add(out)

part2 = ",".join(sorted(swapped))

print("Part 1:", part1)
print("Part 2:", part2)