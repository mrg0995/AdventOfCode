from pathlib import Path

input_path = Path("Day15_2023.txt")
steps = input_path.read_text(encoding="utf-8").strip().replace("\n", "").split(",")

def hash_alg(s: str) -> int:
    cur = 0
    for ch in s:
        cur = ((cur + ord(ch)) * 17) % 256
    return cur

part1 = sum(hash_alg(step) for step in steps)

boxes: list[list[tuple[str, int]]] = [[] for _ in range(256)]

for step in steps:
    if step.endswith("-"):
        label = step[:-1]
        box_idx = hash_alg(label)
        boxes[box_idx] = [(l, f) for l, f in boxes[box_idx] if l != label]
    else:
        label, focal_str = step.split("=")
        focal = int(focal_str)
        box_idx = hash_alg(label)
        box = boxes[box_idx]
        for idx, (l, _) in enumerate(box):
            if l == label:
                box[idx] = (label, focal)
                break
        else:
            box.append((label, focal))

part2 = 0
for b_idx, box in enumerate(boxes):
    for slot_idx, (_, focal) in enumerate(box):
        part2 += (b_idx + 1) * (slot_idx + 1) * focal

print("Part 1:", part1)
print("Part 2:", part2)