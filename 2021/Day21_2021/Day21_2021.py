import re
from functools import lru_cache
from pathlib import Path

text = Path("Day21_2021.txt").read_text(encoding="utf-8")
nums = [int(x) for x in re.findall(r"starting position:\s*(\d+)", text)]
p1_start, p2_start = nums[0], nums[1]

pos1, pos2 = p1_start, p2_start
score1 = score2 = 0
die = 1
rolls = 0
turn = 0

while score1 < 1000 and score2 < 1000:
    move = 0
    for _ in range(3):
        move += die
        die = 1 if die == 100 else die + 1
        rolls += 1
    if turn % 2 == 0:
        pos1 = ((pos1 + move - 1) % 10) + 1
        score1 += pos1
    else:
        pos2 = ((pos2 + move - 1) % 10) + 1
        score2 += pos2
    turn += 1

loser_score = min(score1, score2)
part1 = loser_score * rolls

roll_counts = (
    (3, 1),
    (4, 3),
    (5, 6),
    (6, 7),
    (7, 6),
    (8, 3),
    (9, 1),
)

@lru_cache(maxsize=None)
def count_wins(p1: int, s1: int, p2: int, s2: int) -> tuple[int, int]:
    if s1 >= 21:
        return 1, 0
    if s2 >= 21:
        return 0, 1

    w1_total = 0
    w2_total = 0
    for mv, ways in roll_counts:
        np1 = ((p1 + mv - 1) % 10) + 1
        ns1 = s1 + np1
        sub_w2, sub_w1 = count_wins(p2, s2, np1, ns1)
        w1_total += ways * sub_w1
        w2_total += ways * sub_w2

    return w1_total, w2_total

win1, win2 = count_wins(p1_start, 0, p2_start, 0)
part2 = max(win1, win2)

print(f"Day 21 - Part 1: {part1}")
print(f"Day 21 - Part 2: {part2}")