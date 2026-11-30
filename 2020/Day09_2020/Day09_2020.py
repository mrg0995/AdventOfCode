from pathlib import Path

nums = [int(x) for x in Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2020\Day09_2020\Day09_2020.txt").read_text().splitlines() if x]
win = 25

def valid_sum(window: list[int], target: int) -> bool:
    seen = set()
    for x in window:
        if (target - x) in seen and (target - x) != x:
            return True
        seen.add(x)
    return False

p1 = next(nums[i] for i in range(win, len(nums)) if not valid_sum(nums[i - win : i], nums[i]))

p2 = 0
start = acc = 0
for end, val in enumerate(nums):
    acc += val
    while acc > p1 and start <= end:
        acc -= nums[start]
        start += 1
    if acc == p1 and end > start:
        r = nums[start : end + 1]
        p2 = min(r) + max(r)
        break

print("Parte 1:", p1)
print("Parte 2:", p2)