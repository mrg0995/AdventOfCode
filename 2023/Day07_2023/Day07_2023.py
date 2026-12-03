from collections import Counter
from pathlib import Path

input_path = Path("Day07_2023.txt")
lines = [l for l in input_path.read_text(encoding="utf-8").splitlines() if l.strip()]

RANK_P1 = {"2": 2, "3": 3, "4": 4, "5": 5, "6": 6, "7": 7, "8": 8, "9": 9, "T": 10, "J": 11, "Q": 12, "K": 13, "A": 14}
RANK_P2 = {"J": 1, "2": 2, "3": 3, "4": 4, "5": 5, "6": 6, "7": 7, "8": 8, "9": 9, "T": 10, "Q": 12, "K": 13, "A": 14}

def hand_strength_p1(hand: str):
    counts = sorted(Counter(hand).values(), reverse=True)
    return (counts, [RANK_P1[c] for c in hand])

def hand_strength_p2(hand: str):
    jokers = hand.count("J")
    non_j = [c for c in hand if c != "J"]
    counts = sorted(Counter(non_j).values(), reverse=True)
    if counts:
        counts[0] += jokers
    else:
        counts = [jokers]
    return (counts, [RANK_P2[c] for c in hand])

hands = [(l.split()[0], int(l.split()[1])) for l in lines]

sorted_p1 = sorted(hands, key=lambda hb: hand_strength_p1(hb[0]))
part1 = sum((idx + 1) * bid for idx, (_, bid) in enumerate(sorted_p1))

sorted_p2 = sorted(hands, key=lambda hb: hand_strength_p2(hb[0]))
part2 = sum((idx + 1) * bid for idx, (_, bid) in enumerate(sorted_p2))

print("Part 1:", part1)
print("Part 2:", part2)