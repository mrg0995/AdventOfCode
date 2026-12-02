from pathlib import Path

MOVES = {"A": 0, "B": 1, "C": 2, "X": 0, "Y": 1, "Z": 2}

def solve_day2(lines: list[str]) -> tuple[int, int]:
    part1 = 0
    part2 = 0

    for line in lines:
        parts = line.strip().split()
        if len(parts) != 2:
            continue
        opp = MOVES[parts[0]]
        sec = MOVES[parts[1]]

        me1 = sec
        outcome1 = (me1 - opp + 1) % 3 * 3
        part1 += (me1 + 1) + outcome1

        me2 = (opp + sec - 1) % 3
        outcome2 = sec * 3
        part2 += (me2 + 1) + outcome2

    return part1, part2

if __name__ == "__main__":
    data = Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2022\input2022\Day02_2022.txt").read_text().splitlines()
    p1, p2 = solve_day2(data)
    print(f"Día 2 - Parte 1: {p1}, Parte 2: {p2}")