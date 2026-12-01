from pathlib import Path

lines = [
    line.strip()
    for line in Path("Day10_2021.txt").read_text(encoding="utf-8").splitlines()
    if line.strip()
]

pairs = {"(": ")", "[": "]", "{": "}", "<": ">"}
syntax_points = {")": 3, "]": 57, "}": 1197, ">": 25137}
auto_points = {")": 1, "]": 2, "}": 3, ">": 4}

corrupted_score = 0
completion_scores: list[int] = []

for line in lines:
    stack: list[str] = []
    corrupted = False
    for ch in line:
        if ch in pairs:
            stack.append(pairs[ch])
        else:
            if not stack or stack[-1] != ch:
                corrupted_score += syntax_points[ch]
                corrupted = True
                break
            stack.pop()
    if not corrupted and stack:
        score = 0
        for expected in reversed(stack):
            score = score * 5 + auto_points[expected]
        completion_scores.append(score)

completion_scores.sort()
middle_score = completion_scores[len(completion_scores) // 2]

print(f"Day 10 - Part 1: {corrupted_score}")
print(f"Day 10 - Part 2: {middle_score}")