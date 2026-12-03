INPUT_FILE = "Day09_2024.txt"

with open(INPUT_FILE, "r", encoding="utf-8") as f:
    disk_map = f.read().strip()

blocks: list[int] = []
file_id = 0
for idx, ch in enumerate(disk_map):
    length = int(ch)
    if idx % 2 == 0:
        blocks.extend([file_id] * length)
        file_id += 1
    else:
        blocks.extend([-1] * length)

left = 0
right = len(blocks) - 1
while left < right:
    while left < right and blocks[left] != -1:
        left += 1
    while left < right and blocks[right] == -1:
        right -= 1
    if left < right:
        blocks[left], blocks[right] = blocks[right], -1
        left += 1
        right -= 1

part1 = sum(pos * fid for pos, fid in enumerate(blocks) if fid != -1)

files: list[list[int]] = []
gaps: list[list[int]] = []
pos = 0
fid = 0
for idx, ch in enumerate(disk_map):
    length = int(ch)
    if idx % 2 == 0:
        files.append([pos, length, fid])
        fid += 1
    else:
        if length > 0:
            gaps.append([pos, length])
    pos += length

for f_item in reversed(files):
    f_pos, f_len, _ = f_item
    for gap in gaps:
        g_pos, g_len = gap
        if g_pos >= f_pos:
            break
        if g_len >= f_len:
            f_item[0] = g_pos
            gap[0] = g_pos + f_len
            gap[1] = g_len - f_len
            break

part2 = 0
for f_pos, f_len, f_id in files:
    for p in range(f_pos, f_pos + f_len):
        part2 += p * f_id

print("Part 1:", part1)
print("Part 2:", part2)