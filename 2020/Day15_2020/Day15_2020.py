from pathlib import Path

seeds = [int(x) for x in Path("Day15_2020.txt").read_text().strip().split(",") if x]

def play(target_turn: int) -> int:
    last_turn = [-1] * target_turn
    for idx, val in enumerate(seeds[:-1], start=1):
        last_turn[val] = idx

    spoken = seeds[-1]
    for turn in range(len(seeds), target_turn):
        prev = last_turn[spoken]
        last_turn[spoken] = turn
        spoken = 0 if prev == -1 else turn - prev
    return spoken

print("Parte 1:", play(2020))
print("Parte 2:", play(30_000_000))