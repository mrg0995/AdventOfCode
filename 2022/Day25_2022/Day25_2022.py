from pathlib import Path

SNAFU_TO_DEC = {"2": 2, "1": 1, "0": 0, "-": -1, "=": -2}
DEC_TO_SNAFU = {0: "0", 1: "1", 2: "2", 3: "=", 4: "-"}

def snafu_to_int(s: str) -> int:
    total = 0
    for ch in s.strip():
        total = total * 5 + SNAFU_TO_DEC[ch]
    return total

def int_to_snafu(n: int) -> str:
    if n == 0:
        return "0"
    digits: list[str] = []
    while n > 0:
        rem = n % 5
        digits.append(DEC_TO_SNAFU[rem])
        n = (n + 2) // 5
    return "".join(reversed(digits))

def solve(data: str) -> str:
    total = sum(snafu_to_int(line) for line in data.splitlines() if line.strip())
    return int_to_snafu(total)

if __name__ == "__main__":
    raw = Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2022\input2022\Day25_2022.txt").read_text(encoding="utf-8")
    print(f"Part 1: {solve(raw)}")