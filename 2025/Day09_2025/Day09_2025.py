with open("Day09_2025.txt", "r", encoding="utf-8") as f:
    pts = []
    for line in f:
        line = line.strip()
        if line:
            x, y = map(int, line.split(","))
            pts.append((x, y))

n = len(pts)
edges = [(pts[i], pts[(i + 1) % n]) for i in range(n)]

def punto_en_o_en_borde(px: float, py: float) -> bool:
    for (x1, y1), (x2, y2) in edges:
        if x1 == x2 == px and min(y1, y2) <= py <= max(y1, y2):
            return True
        if y1 == y2 == py and min(x1, x2) <= px <= max(x1, x2):
            return True

    cruces = 0
    for (x1, y1), (x2, y2) in edges:
        if x1 == x2:
            ymin, ymax = min(y1, y2), max(y1, y2)
            if ymin <= py < ymax and x1 > px:
                cruces += 1
    return cruces % 2 == 1

def rectangulo_valido(x_min: int, x_max: int, y_min: int, y_max: int) -> bool:
    corners = [(x_min, y_min), (x_min, y_max), (x_max, y_min), (x_max, y_max)]
    for cx, cy in corners:
        if not punto_en_o_en_borde(cx, cy):
            return False

    for (x1, y1), (x2, y2) in edges:
        if x1 == x2:
            if x_min < x1 < x_max:
                ymin, ymax = min(y1, y2), max(y1, y2)
                if max(ymin, y_min) < min(ymax, y_max):
                    return False
        elif y1 == y2:
            if y_min < y1 < y_max:
                xmin, xmax = min(x1, x2), max(x1, x2)
                if max(xmin, x_min) < min(xmax, x_max):
                    return False

    if not punto_en_o_en_borde((x_min + x_max) / 2.0, (y_min + y_max) / 2.0):
        return False

    return True

parte1 = 0
parte2 = 0

for i in range(n):
    x1, y1 = pts[i]
    for j in range(i + 1, n):
        x2, y2 = pts[j]
        area = (abs(x1 - x2) + 1) * (abs(y1 - y2) + 1)
        if area > parte1:
            parte1 = area

        xmin, xmax = min(x1, x2), max(x1, x2)
        ymin, ymax = min(y1, y2), max(y1, y2)
        if area > parte2 and rectangulo_valido(xmin, xmax, ymin, ymax):
            parte2 = area

print("Parte 1:", parte1)
print("Parte 2:", parte2)