from math import prod
from pathlib import Path

hex_str = Path("Day16_2021.txt").read_text(encoding="utf-8").strip()
bits = "".join(f"{int(ch, 16):04b}" for ch in hex_str)

def parse_packet(pos: int) -> tuple[int, int, int]:
    version = int(bits[pos : pos + 3], 2)
    type_id = int(bits[pos + 3 : pos + 6], 2)
    pos += 6
    ver_sum = version

    if type_id == 4:
        chunks: list[str] = []
        while True:
            group = bits[pos : pos + 5]
            pos += 5
            chunks.append(group[1:])
            if group[0] == "0":
                break
        return int("".join(chunks), 2), ver_sum, pos

    length_type = bits[pos]
    pos += 1
    sub_values: list[int] = []

    if length_type == "0":
        sub_len = int(bits[pos : pos + 15], 2)
        pos += 15
        end_pos = pos + sub_len
        while pos < end_pos:
            val, s_ver, pos = parse_packet(pos)
            ver_sum += s_ver
            sub_values.append(val)
    else:
        num_subs = int(bits[pos : pos + 11], 2)
        pos += 11
        for _ in range(num_subs):
            val, s_ver, pos = parse_packet(pos)
            ver_sum += s_ver
            sub_values.append(val)

    if type_id == 0:
        value = sum(sub_values)
    elif type_id == 1:
        value = prod(sub_values)
    elif type_id == 2:
        value = min(sub_values)
    elif type_id == 3:
        value = max(sub_values)
    elif type_id == 5:
        value = 1 if sub_values[0] > sub_values[1] else 0
    elif type_id == 6:
        value = 1 if sub_values[0] < sub_values[1] else 0
    elif type_id == 7:
        value = 1 if sub_values[0] == sub_values[1] else 0
    else:
        raise ValueError(f"Unknown type_id: {type_id}")

    return value, ver_sum, pos

part2_val, part1_vers, _ = parse_packet(0)

print(f"Day 16 - Part 1: {part1_vers}")
print(f"Day 16 - Part 2: {part2_val}")