from collections import defaultdict
from pathlib import Path

def get_dir_sizes(data: str) -> dict[str, int]:
    stack: list[str] = []
    direct_files: dict[str, int] = defaultdict(int)
    all_dirs: set[str] = {"/"}

    for line in data.splitlines():
        line = line.strip()
        if not line:
            continue
        if line == "$ cd /":
            stack = ["/"]
        elif line == "$ cd ..":
            if len(stack) > 1:
                stack.pop()
        elif line.startswith("$ cd "):
            name = line.split()[2]
            parent = stack[-1]
            full = f"{parent.rstrip('/')}/{name}" if parent != "/" else f"/{name}"
            stack.append(full)
            all_dirs.add(full)
        elif line.startswith("$ ls") or line.startswith("dir "):
            continue
        else:
            size_str, _ = line.split(maxsplit=1)
            size = int(size_str)
            for d in stack:
                direct_files[d] += size

    return {d: direct_files[d] for d in all_dirs}

def solve(data: str) -> tuple[int, int]:
    sizes = get_dir_sizes(data)
    part1 = sum(s for s in sizes.values() if s <= 100_000)

    total_disk = 70_000_000
    required_free = 30_000_000
    used = sizes.get("/", 0)
    need_to_free = required_free - (total_disk - used)
    part2 = min(s for s in sizes.values() if s >= need_to_free)

    return part1, part2

if __name__ == "__main__":
    raw = Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2022\input2022\Day07_2022.txt").read_text(encoding="utf-8")
    p1, p2 = solve(raw)
    print(f"Part 1: {p1} | Part 2: {p2}")