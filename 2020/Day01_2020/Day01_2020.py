from pathlib import Path

nums = [int(x) for x in Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2020\Day01_2020\Day01_2020.txt").read_text().splitlines() if x]
seen = set()

for n in nums:
    if (2020 - n) in seen:
        print("Parte 1:", n * (2020 - n))
        break
    seen.add(n)

for i, a in enumerate(nums):
    target = 2020 - a
    s = set()
    for b in nums[i + 1 :]:
        if (target - b) in s:
            print("Parte 2:", a * b * (target - b))
            raise SystemExit
        s.add(b)