INPUT_FILE = "Day15_2024.txt"

with open(INPUT_FILE, "r", encoding="utf-8") as f:
    raw = f.read().replace("\r\n", "\n").strip()

map_block, moves_block = raw.split("\n\n")
moves = "".join(moves_block.splitlines())
dirs = {"^": (-1, 0), "v": (1, 0), "<": (0, -1), ">": (0, 1)}

def solve_part1() -> int:
    grid = [list(row) for row in map_block.splitlines()]
    rows, cols = len(grid), len(grid[0])
    rr = rc = 0
    for r in range(rows):
        for c in range(cols):
            if grid[r][c] == "@":
                rr, rc = r, c
                grid[r][c] = "."

    for mv in moves:
        dr, dc = dirs[mv]
        nr, nc = rr + dr, rc + dc
        if grid[nr][nc] == "#":
            continue
        if grid[nr][nc] == ".":
            rr, rc = nr, nc
            continue

        br, bc = nr, nc
        while grid[br][bc] == "O":
            br += dr
            bc += dc
        if grid[br][bc] == ".":
            grid[br][bc] = "O"
            grid[nr][nc] = "."
            rr, rc = nr, nc

    return sum(
        100 * r + c
        for r in range(rows)
        for c in range(cols)
        if grid[r][c] == "O"
    )

def solve_part2() -> int:
    expanded_rows: list[list[str]] = []
    for line in map_block.splitlines():
        row: list[str] = []
        for ch in line:
            if ch == "#":
                row.extend(["#", "#"])
            elif ch == "O":
                row.extend(["[", "]"])
            elif ch == ".":
                row.extend([".", "."])
            elif ch == "@":
                row.extend(["@", "."])
        expanded_rows.append(row)

    rows, cols = len(expanded_rows), len(expanded_rows[0])
    rr = rc = 0
    for r in range(rows):
        for c in range(cols):
            if expanded_rows[r][c] == "@":
                rr, rc = r, c
                expanded_rows[r][c] = "."

    for mv in moves:
        dr, dc = dirs[mv]
        nr, nc = rr + dr, rc + dc
        if expanded_rows[nr][nc] == "#":
            continue
        if expanded_rows[nr][nc] == ".":
            rr, rc = nr, nc
            continue

        if dr == 0:
            c_scan = nc
            while expanded_rows[nr][c_scan] in ("[", "]"):
                c_scan += dc
            if expanded_rows[nr][c_scan] == ".":
                step = -dc
                cur_c = c_scan
                while cur_c != nc:
                    expanded_rows[nr][cur_c] = expanded_rows[nr][cur_c + step]
                    cur_c += step
                expanded_rows[nr][nc] = "."
                rr, rc = nr, nc
        else:
            to_move: set[tuple[int, int]] = set()
            frontier: list[tuple[int, int]] = []
            if expanded_rows[nr][nc] == "[":
                frontier.extend([(nr, nc), (nr, nc + 1)])
            elif expanded_rows[nr][nc] == "]":
                frontier.extend([(nr, nc - 1), (nr, nc)])

            blocked = False
            visited_boxes: set[tuple[int, int]] = set()
            q = list(frontier)
            while q:
                br, bc = q.pop(0)
                if (br, bc) in visited_boxes:
                    continue
                visited_boxes.add((br, bc))
                to_move.add((br, bc))

                tr = br + dr
                ch_target = expanded_rows[tr][bc]
                if ch_target == "#":
                    blocked = True
                    break
                if ch_target == "[":
                    q.append((tr, bc))
                    q.append((tr, bc + 1))
                elif ch_target == "]":
                    q.append((tr, bc - 1))
                    q.append((tr, bc))

            if not blocked:
                ordered = sorted(
                    to_move,
                    key=lambda pos: pos[0],
                    reverse=(dr > 0),
                )
                for br, bc in ordered:
                    expanded_rows[br + dr][bc] = expanded_rows[br][bc]
                    expanded_rows[br][bc] = "."
                rr, rc = nr, nc

    return sum(
        100 * r + c
        for r in range(rows)
        for c in range(cols)
        if expanded_rows[r][c] == "["
    )

print("Part 1:", solve_part1())
print("Part 2:", solve_part2())