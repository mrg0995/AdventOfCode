from pathlib import Path

input_path = Path("Day02_2023.txt")
lines = [l for l in input_path.read_text(encoding="utf-8").splitlines() if l.strip()]

def parse_games(data: list[str]):
    games = []
    for line in data:
        game_part, draws_part = line.split(":", 1)
        game_id = int(game_part.split()[1])
        max_rgb = {"red": 0, "green": 0, "blue": 0}
        for draw in draws_part.split(";"):
            for item in draw.split(","):
                parts = item.strip().split()
                count = int(parts[0])
                color = parts[1]
                if count > max_rgb[color]:
                    max_rgb[color] = count
        games.append((game_id, max_rgb))
    return games

def part1(games) -> int:
    return sum(
        gid for gid, m in games
        if m["red"] <= 12 and m["green"] <= 13 and m["blue"] <= 14
    )

def part2(games) -> int:
    return sum(m["red"] * m["green"] * m["blue"] for _, m in games)

games = parse_games(lines)
print("Part 1:", part1(games))
print("Part 2:", part2(games))