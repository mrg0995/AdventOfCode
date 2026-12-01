import heapq
from pathlib import Path

raw_lines = [
    line.rstrip("\r\n")
    for line in Path("Day23_2021.txt").read_text(encoding="utf-8").splitlines()
    if line.strip()
]

top_room = [raw_lines[2][c] for c in (3, 5, 7, 9)]
bot_room = [raw_lines[3][c] for c in (3, 5, 7, 9)]

step_cost = {"A": 1, "B": 10, "C": 100, "D": 1000}
target_col = {"A": 0, "B": 1, "C": 2, "D": 3}
room_hall_pos = (2, 4, 6, 8)
hall_stops = (0, 1, 3, 5, 7, 9, 10)

def solve_burrow(initial_rooms: tuple[tuple[str, ...], ...]) -> int:
    depth = len(initial_rooms[0])
    goal = tuple(tuple("ABCD"[r] for _ in range(depth)) for r in range(4))
    start_hall = (".",) * 11
    start_state = (start_hall, initial_rooms)

    pq: list[tuple[int, tuple[tuple[str, ...], tuple[tuple[str, ...], ...]]]] = [(0, start_state)]
    best: dict[tuple[tuple[str, ...], tuple[tuple[str, ...], ...]], int] = {start_state: 0}

    while pq:
        cost, (hall, rooms) = heapq.heappop(pq)
        if rooms == goal:
            return cost
        if cost > best.get((hall, rooms), 10**18):
            continue

        for h_idx, pod in enumerate(hall):
            if pod == ".":
                continue
            r_idx = target_col[pod]
            rm = rooms[r_idx]
            if any(ch != "." and ch != pod for ch in rm):
                continue

            entry = room_hall_pos[r_idx]
            lo, hi = (h_idx + 1, entry) if h_idx < entry else (entry, h_idx - 1)
            if any(hall[k] != "." for k in range(lo, hi + 1)):
                continue

            deepest = -1
            for d in range(depth):
                if rm[d] == ".":
                    deepest = d
            if deepest == -1:
                continue

            dist = abs(h_idx - entry) + (deepest + 1)
            ncost = cost + dist * step_cost[pod]

            nhall = list(hall)
            nhall[h_idx] = "."
            nrm = list(rm)
            nrm[deepest] = pod
            nrooms = list(rooms)
            nrooms[r_idx] = tuple(nrm)
            nstate = (tuple(nhall), tuple(nrooms))

            if ncost < best.get(nstate, 10**18):
                best[nstate] = ncost
                heapq.heappush(pq, (ncost, nstate))

        for r_idx, rm in enumerate(rooms):
            if all(ch == "." or target_col[ch] == r_idx for ch in rm):
                continue

            top_d = next((d for d in range(depth) if rm[d] != "."), None)
            if top_d is None:
                continue

            pod = rm[top_d]
            entry = room_hall_pos[r_idx]

            for stop in hall_stops:
                lo, hi = (stop, entry) if stop < entry else (entry, stop)
                if any(hall[k] != "." for k in range(lo, hi + 1)):
                    continue

                dist = (top_d + 1) + abs(stop - entry)
                ncost = cost + dist * step_cost[pod]

                nhall = list(hall)
                nhall[stop] = pod
                nrm = list(rm)
                nrm[top_d] = "."
                nrooms = list(rooms)
                nrooms[r_idx] = tuple(nrm)
                nstate = (tuple(nhall), tuple(nrooms))

                if ncost < best.get(nstate, 10**18):
                    best[nstate] = ncost
                    heapq.heappush(pq, (ncost, nstate))

    return -1

rooms_p1 = tuple((top_room[i], bot_room[i]) for i in range(4))
extra_1 = ("D", "C", "B", "A")
extra_2 = ("D", "B", "A", "C")
rooms_p2 = tuple((top_room[i], extra_1[i], extra_2[i], bot_room[i]) for i in range(4))

print(f"Day 23 - Part 1: {solve_burrow(rooms_p1)}")
print(f"Day 23 - Part 2: {solve_burrow(rooms_p2)}")