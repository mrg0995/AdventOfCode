from pathlib import Path

exprs = [l for l in Path("Day18_2020.txt").read_text().splitlines() if l]

def eval_flat(tokens: list[str], plus_first: bool) -> int:
    if plus_first:
        while "+" in tokens:
            idx = tokens.index("+")
            s = int(tokens[idx - 1]) + int(tokens[idx + 1])
            tokens[idx - 1 : idx + 2] = [str(s)]
    acc = int(tokens[0])
    i = 1
    while i < len(tokens):
        op, val = tokens[i], int(tokens[i + 1])
        acc = acc + val if op == "+" else acc * val
        i += 2
    return acc

def eval_expr(expr: str, plus_first: bool) -> int:
    s = expr.replace("(", " ( ").replace(")", " ) ")
    stack: list[list[str]] = [[]]
    for tok in s.split():
        if tok == "(":
            stack.append([])
        elif tok == ")":
            val = eval_flat(stack.pop(), plus_first)
            stack[-1].append(str(val))
        else:
            stack[-1].append(tok)
    return eval_flat(stack[0], plus_first)

print("Parte 1:", sum(eval_expr(e, False) for e in exprs))
print("Parte 2:", sum(eval_expr(e, True) for e in exprs))