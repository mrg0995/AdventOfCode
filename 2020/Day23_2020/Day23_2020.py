from pathlib import Path

seed = [int(ch) for ch in Path("Day23_2020.txt").read_text().strip()]

def run_cups(total_cups: int, moves: int) -> list[int]:
    nxt = [0] * (total_cups + 1)
    order = seed + list(range(len(seed) + 1, total_cups + 1))
    for a, b in zip(order, order[1:]):
        nxt[a] = b
    nxt[order[-1]] = order[0]

    cur = order[0]
    for _ in range(moves):
        p1 = nxt[cur]
        p2 = nxt[p1]
        p3 = nxt[p2]
        nxt[cur] = nxt[p3]

        picked = {p1, p2, p3}
        dest = cur - 1 if cur > 1 else total_cups
        while dest in picked:
            dest = dest - 1 if dest > 1 else total_cups

        nxt[p3] = nxt[dest]
        nxt[dest] = p1
        cur = nxt[cur]
    return nxt

nxt1 = run_cups(len(seed), 100)
out1 = []
x = nxt1[1]
while x != 1:
    out1.append(str(x))
    x = nxt1[x]

nxt2 = run_cups(1_000_000, 10_000_000)
a = nxt2[1]
b = nxt2[a]

print("Parte 1:", "".join(out1))
print("Parte 2:", a * b)