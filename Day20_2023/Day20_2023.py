import math
from collections import deque
from pathlib import Path

input_path = Path("Day20_2023.txt")
lines = [l for l in input_path.read_text(encoding="utf-8").splitlines() if l.strip()]

types = {}
outputs = {}
inputs = {}

for line in lines:
    lhs, rhs = line.split(" -> ")
    dests = [d.strip() for d in rhs.split(",")]
    if lhs == "broadcaster":
        name, mtype = "broadcaster", "B"
    else:
        mtype, name = lhs[0], lhs[1:]
    types[name] = mtype
    outputs[name] = dests
    for d in dests:
        inputs.setdefault(d, []).append(name)

def run_simulation():
    ff_state = {n: False for n, t in types.items() if t == "%"}
    conj_mem = {
        n: {src: False for src in inputs.get(n, [])}
        for n, t in types.items()
        if t == "&"
    }

    low_total = 0
    high_total = 0

    rx_feeders = inputs.get("rx", [])
    watch_sources = set(inputs.get(rx_feeders[0], [])) if rx_feeders else set()
    first_high = {}

    presses = 0
    while True:
        presses += 1
        q = deque([("button", "broadcaster", False)])

        while q:
            src, dst, high = q.popleft()
            if presses <= 1000:
                if high:
                    high_total += 1
                else:
                    low_total += 1

            if rx_feeders and dst == rx_feeders[0] and high and src in watch_sources:
                if src not in first_high:
                    first_high[src] = presses

            mtype = types.get(dst)
            if mtype is None:
                continue

            if mtype == "B":
                for nxt in outputs[dst]:
                    q.append((dst, nxt, high))
            elif mtype == "%":
                if not high:
                    ff_state[dst] = not ff_state[dst]
                    out_pulse = ff_state[dst]
                    for nxt in outputs[dst]:
                        q.append((dst, nxt, out_pulse))
            elif mtype == "&":
                conj_mem[dst][src] = high
                out_pulse = not all(conj_mem[dst].values())
                for nxt in outputs[dst]:
                    q.append((dst, nxt, out_pulse))

        if presses >= 1000 and (not watch_sources or len(first_high) == len(watch_sources)):
            break

    p1 = low_total * high_total
    p2 = math.lcm(*first_high.values()) if watch_sources else 0
    return p1, p2

part1, part2 = run_simulation()
print("Part 1:", part1)
print("Part 2:", part2)