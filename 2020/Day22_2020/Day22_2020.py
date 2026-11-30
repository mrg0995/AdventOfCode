from collections import deque
from pathlib import Path

b1, b2 = Path("Day22_2020.txt").read_text().replace("\r\n", "\n").strip().split("\n\n")
p1_init = [int(x) for x in b1.splitlines()[1:]]
p2_init = [int(x) for x in b2.splitlines()[1:]]

def score(deck: list[int]) -> int:
    return sum(val * (len(deck) - idx) for idx, val in enumerate(deck))

def combat(d1: list[int], d2: list[int]) -> int:
    q1, q2 = deque(d1), deque(d2)
    while q1 and q2:
        c1, c2 = q1.popleft(), q2.popleft()
        if c1 > c2:
            q1.extend([c1, c2])
        else:
            q2.extend([c2, c1])
    return score(list(q1) or list(q2))

def recursive_combat(d1: list[int], d2: list[int]) -> tuple[int, list[int]]:
    q1, q2 = deque(d1), deque(d2)
    seen: set[tuple[tuple[int, ...], tuple[int, ...]]] = set()
    while q1 and q2:
        state = (tuple(q1), tuple(q2))
        if state in seen:
            return 1, list(q1)
        seen.add(state)
        c1, c2 = q1.popleft(), q2.popleft()
        if len(q1) >= c1 and len(q2) >= c2:
            winner, _ = recursive_combat(list(q1)[:c1], list(q2)[:c2])
        else:
            winner = 1 if c1 > c2 else 2
        if winner == 1:
            q1.extend([c1, c2])
        else:
            q2.extend([c2, c1])
    return (1, list(q1)) if q1 else (2, list(q2))

print("Parte 1:", combat(p1_init, p2_init))
_, win_deck = recursive_combat(p1_init, p2_init)
print("Parte 2:", score(win_deck))