INPUT_FILE = "Day25_2024.txt"

with open(INPUT_FILE, "r", encoding="utf-8") as f:
    raw = f.read().replace("\r\n", "\n").strip()

blocks = [b.splitlines() for b in raw.split("\n\n") if b.strip()]

locks: list[list[int]] = []
keys: list[list[int]] = []

for block in blocks:
    height = len(block)
    cols_count = len(block[0])
    is_lock = all(ch == "#" for ch in block[0])

    if is_lock:
        heights = []
        for c in range(cols_count):
            cnt = 0
            for r in range(1, height):
                if block[r][c] == "#":
                    cnt += 1
                else:
                    break
            heights.append(cnt)
        locks.append(heights)
    else:
        heights = []
        for c in range(cols_count):
            cnt = 0
            for r in range(height - 2, -1, -1):
                if block[r][c] == "#":
                    cnt += 1
                else:
                    break
            heights.append(cnt)
        keys.append(heights)

max_pin_sum = len(blocks[0]) - 2 if blocks else 5
part1 = sum(
    1
    for lock in locks
    for key in keys
    if all(lp + kp <= max_pin_sum for lp, kp in zip(lock, key))
)

print("Part 1:", part1)