from pathlib import Path

def min_instructions(barcode: str) -> int:
    n = len(barcode)
    for length in range(1, n + 1):
        valid = True
        for offset in range(length):
            expected = None
            for i in range(offset, n, length):
                ch = barcode[i]
                if ch != "?":
                    if expected is None:
                        expected = ch
                    elif ch != expected:
                        valid = False
                        break
            if not valid:
                break
        if valid:
            return length
    return n

def solve_part1(lines: list[str]) -> int:
    return sum(min_instructions(line) for line in lines)

def solve_part2(lines: list[str]) -> int:
    giant_barcode = "".join(lines)
    return min_instructions(giant_barcode)

def main() -> None:
    input_path = Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2026\Day04_2026\Day04_2026.txt")
    if input_path.exists():
        lines = [line.strip() for line in input_path.read_text(encoding="utf-8").splitlines() if line.strip()]
        print("Part 1:", solve_part1(lines))
        print("Part 2:", solve_part2(lines))

if __name__ == "__main__":
    main()