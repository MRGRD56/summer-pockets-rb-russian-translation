"""Сопоставить сценарии или показать фрагмент вместе с оригиналом из локальной игры."""

import argparse
import json
import sys
from collections import Counter
from pathlib import Path

from src.paths import read_scenes
from src.scene_ids import (
    BLOCK,
    blocks,
    digest,
    identities,
    japanese,
    pack_hash,
    protected_hash,
    translation,
)
from src.scenes import effects, strings
from src.versions import original


def match(item, known):
    scene = item["scene_no"]
    b = item["blob"]
    key = digest(item["scene_name"].encode())
    if key not in known:
        return {"scene": scene, "reference": None, "status": "new"}
    idx, _, raw, protected, n, *jp = known[key]
    ref = int(idx)
    result = {"scene": scene, "reference": ref}
    if digest(b) == raw:
        return {**result, "status": "exact" if scene == ref else "moved"}
    if scene == ref and protected_hash(ref, b) == protected:
        return {**result, "status": "alternate-text"}
    # A different edition may keep only its active Japanese table.
    # Matching blocks help the editor compare lines. They never authorize installation.
    source = japanese(b)
    if source is None:
        source = strings(b)
    targets = list(blocks(source))
    changed = [
        [i * BLOCK, min((i + 1) * BLOCK, max(int(n), len(source))) - 1]
        for i in range(max(len(targets), len(jp)))
        if targets[i : i + 1] != jp[i : i + 1]
    ]
    return {
        **result,
        "status": "review",
        "reference_rows": int(n),
        "rows": len(source),
        "unmatched_ranges": changed,
    }


def report(path):
    prefix, ids = identities()
    known = {row[1]: row for row in ids}
    entries = [match(item, known) for item in read_scenes(path)]
    found = {r["reference"] for r in entries}
    missing = [int(row[0]) for row in ids if int(row[0]) not in found]
    return {
        "same_pack_metadata": prefix == pack_hash(path),
        "counts": dict(Counter(r["status"] for r in entries)),
        "missing": missing,
        "differences": [r for r in entries if r["status"] != "exact"],
    }


def show(path, scene, start, end, active):
    item = next((i for i in read_scenes(path) if i["scene_no"] == scene), None)
    if not item:
        raise ValueError("Такого сценария нет в игре")
    info = match(item, {row[1]: row for row in identities()[1]})
    ref = info["reference"]
    lines = strings(item["blob"])
    if not 0 <= start <= end < len(lines):
        raise ValueError(f"Укажите диапазон от 0 до {len(lines) - 1}")
    jp = japanese(item["blob"])
    ru = translation(ref) if ref is not None else {}
    cards = effects()
    print(f"{scene}  {item['scene_name']}  ·  {info['status']}")
    if jp is None:
        print("Отдельная японская таблица не найдена. Показан активный текст игры.")
    if info["status"] == "review":
        print("Сцена отличается. Русские строки показаны только для совпавших блоков.")
    for i in range(start, end + 1):
        print(f"{scene}:{i}")
        if jp is not None:
            print("  JA", jp[i])
        if active or jp is None:
            print("  Игра", lines[i])
        if i in ru and not any(a <= i <= z for a, z in info.get("unmatched_ranges", [])):
            kind, text = ru[i]
            if text is None:
                text = cards.get((ref, i), "[служебная строка игры]")
            print(f"  RU [{kind}]", text)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("game", type=Path, help="Папка игры или её копии")
    mode = parser.add_mutually_exclusive_group()
    mode.add_argument(
        "--show",
        type=int,
        nargs=3,
        metavar=("СЦЕНА", "ОТ", "ДО"),
        help="Показать указанные строки включительно. Нумерация с нуля",
    )
    mode.add_argument("--json", action="store_true", help="Подробный отчёт без текста игры")
    parser.add_argument(
        "--active", action="store_true", help="При --show вывести и активную таблицу"
    )
    args = parser.parse_args()
    path = original(args.game, "Scene.pck")
    if not path.is_file():
        parser.error("Не найден Scene.pck.")
    if args.active and not args.show:
        parser.error("--active используется с --show.")
    if args.show:
        show(path, *args.show, args.active)
        return
    result = report(path)
    if args.json:
        print(json.dumps(result, indent=2))
        return
    print("Совпадает структура архива —", "да" if result["same_pack_metadata"] else "нет")
    for kind, label in [
        ("exact", "Полностью совпадают"),
        ("alternate-text", "Отличается только второй язык"),
        ("moved", "Изменился номер"),
        ("review", "Нужна сверка"),
        ("new", "Новые сцены"),
    ]:
        print(label, "—", result["counts"].get(kind, 0))
    print("Нет в этой версии —", len(result["missing"]))
    if result["differences"] or result["missing"]:
        print(
            "Номера и диапазоны строк доступны с --json. Совпадения текста недостаточно для установки."
        )


if __name__ == "__main__":
    sys.stdout.reconfigure(encoding="utf-8")
    main()
