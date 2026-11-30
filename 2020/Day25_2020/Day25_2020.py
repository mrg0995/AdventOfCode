from pathlib import Path

card_pub, door_pub = [int(x) for x in Path("Day25_2020.txt").read_text().splitlines() if x]
MOD = 20201227

def find_loop_size(target: int, subject: int = 7) -> int:
    val = 1
    loops = 0
    while val != target:
        val = (val * subject) % MOD
        loops += 1
    return loops

def transform(subject: int, loops: int) -> int:
    return pow(subject, loops, MOD)

card_loops = find_loop_size(card_pub)
print("Clave de cifrado:", transform(door_pub, card_loops))