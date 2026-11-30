import re
from pathlib import Path

blocks = Path(r"C:\Users\ProtoMkUser\Desktop\Proyectos\AdventOfCode\2020\Day04_2020\Day04_2020.txt").read_text().strip().split("\n\n")
req = {"byr", "iyr", "eyr", "hgt", "hcl", "ecl", "pid"}

def is_valid_fields(d: dict[str, str]) -> bool:
    if not req.issubset(d.keys()):
        return False
    if not (1920 <= int(d["byr"]) <= 2002): return False
    if not (2010 <= int(d["iyr"]) <= 2020): return False
    if not (2020 <= int(d["eyr"]) <= 2030): return False
    hgt = d["hgt"]
    if hgt.endswith("cm") and not (150 <= int(hgt[:-2]) <= 193): return False
    elif hgt.endswith("in") and not (59 <= int(hgt[:-2]) <= 76): return False
    elif not (hgt.endswith("cm") or hgt.endswith("in")): return False
    if not re.fullmatch(r"#[0-9a-f]{6}", d["hcl"]): return False
    if d["ecl"] not in {"amb", "blu", "brn", "gry", "grn", "hzl", "oth"}: return False
    if not re.fullmatch(r"\d{9}", d["pid"]): return False
    return True

passports = [dict(item.split(":") for item in b.split()) for b in blocks]
print("Parte 1:", sum(req.issubset(p.keys()) for p in passports))
print("Parte 2:", sum(is_valid_fields(p) for p in passports))