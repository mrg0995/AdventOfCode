from pathlib import Path

blocks = Path("Day04_2021.txt").read_text(encoding="utf-8").strip().split("\n\n")
draws = [int(x) for x in blocks[0].split(",")]

boards = [
    [
        [[int(n), False] for n in row.split()]
        for row in block.splitlines()
        if row.strip()
    ]
    for block in blocks[1:]
]

def is_winner(board: list[list[list]]) -> bool:
    for r in range(5):
        if all(board[r][c][1] for c in range(5)):
            return True
    for c in range(5):
        if all(board[r][c][1] for r in range(5)):
            return True
    return False

def score(board: list[list[list]], last_draw: int) -> int:
    unmarked = sum(cell[0] for row in board for cell in row if not cell[1])
    return unmarked * last_draw

won_indices: set[int] = set()
first_score: int | None = None
last_score: int | None = None

for draw in draws:
    for idx, board in enumerate(boards):
        if idx in won_indices:
            continue
        for row in board:
            for cell in row:
                if cell[0] == draw:
                    cell[1] = True
        if is_winner(board):
            s = score(board, draw)
            if first_score is None:
                first_score = s
            last_score = s
            won_indices.add(idx)

print(f"Day 4 - Part 1: {first_score}")
print(f"Day 4 - Part 2: {last_score}")