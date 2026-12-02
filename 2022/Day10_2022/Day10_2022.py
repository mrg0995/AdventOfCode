from pathlib import Path

def simulate_crt(lines: list[str]) -> tuple[int, str]:
    x = 1
    cycle = 0
    signal_sum = 0
    target_cycles = {20, 60, 100, 140, 180, 220}
    screen: list[str] = []

    def tick() -> None:
        nonlocal cycle, signal_sum
        cycle += 1
        if cycle in target_cycles:
            signal_sum += cycle * x

        col = (cycle - 1) % 40
        screen.append("#" if abs(col - x) <= 1 else ".")

    for raw in lines:
        cmd = raw.strip()
        if not cmd:
            continue
        if cmd == "noop":
            tick()
        elif cmd.startswith("addx "):
            val = int(cmd.split()[1])
            tick()
            tick()
            x += val

    crt_image = "\n".join("".join(screen[i : i + 40]) for i in range(0, len(screen), 40))
    return signal_sum, crt_image

if __name__ == "__main__":
    data = Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2022\input2022\Day10_2022.txt").read_text().splitlines()
    p1, p2_img = simulate_crt(data)
    print(f"Día 10 - Parte 1: {p1}\n")
    print("Día 10 - Parte 2 (CRT):")
    print(p2_img)