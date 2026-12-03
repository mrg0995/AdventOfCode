INPUT_FILE = "Day07_2024.txt"

equations: list[tuple[int, list[int]]] = []
with open(INPUT_FILE, "r", encoding="utf-8") as f:
    for line in f:
        line = line.strip()
        if not line:
            continue
        target_str, rest = line.split(":")
        nums = list(map(int, rest.strip().split()))
        equations.append((int(target_str), nums))

def can_reach(target: int, nums: list[int], allow_concat: bool) -> bool:
    def dfs(idx: int, acc: int) -> bool:
        if acc > target:
            return False
        if idx == len(nums):
            return acc == target
        nxt = nums[idx]
        if dfs(idx + 1, acc + nxt):
            return True
        if dfs(idx + 1, acc * nxt):
            return True
        if allow_concat and dfs(idx + 1, int(f"{acc}{nxt}")):
            return True
        return False

    return dfs(1, nums[0])

part1 = sum(target for target, nums in equations if can_reach(target, nums, False))
part2 = sum(target for target, nums in equations if can_reach(target, nums, True))

print("Part 1:", part1)
print("Part 2:", part2)