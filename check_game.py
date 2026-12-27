"""Проверить игровые файлы без установки. Сохранения и настройки игрока не читаются."""

import argparse
import json
import sys
from collections import Counter
from pathlib import Path

from src.versions import inspect_file, original, resources, sha

EXTRA = {
    "dat/ru-round.ttf",
    "dat/ru-sans.ttf",
    "manual/index.html",
    "SummerRU/Nunito-OFL.txt",
    "SummerRU/Manrope-OFL.txt",
}
RESERVED = {"Summer Pockets RU.lnk", "SummerRU", *EXTRA}
MESSAGES = {
    "supported": "Файлы для готового установщика совпадают. Перед установкой выполните --check.",
    "installed": "Найден установленный перевод. Проверены исходники из резерва. Для проверки перевода запустите установщик того же выпуска с --check.",
    "repacked": "Содержимое совпадает после распаковки. Соберите местный установщик с --repacked.",
    "alternate-text": "Отличаются только заменяемые строки второго языка. Установщик для этой копии можно собрать с --adapt-text.",
    "conflict": "Обнаружены посторонние файлы или перенаправления. Сначала проверьте копию игры.",
    "different": "Сборка отличается. Готовый патч к ней применять нельзя.",
    "manual": "Все файлы ручной установки на месте и совпадают с подготовленными.",
    "incomplete": "Не все файлы ручной установки совпадают. Проверьте копию игры.",
}
LABELS = {
    "missing": "Нет файла",
    "invalid": "Ошибка чтения",
    "different": "Отличается",
    "repacked": "Переупакован",
    "alternate-text": "Другой перевод",
    "conflict": "Конфликт",
    "optional": "Необязательный файл отсутствует",
}


def inspect(game, repacked=False, overlay=None, adapt_text=False):
    installed = (game / "SummerRU/version.txt").is_file()
    details = []
    counts = Counter()

    def add(rel, status, digest=None, kind="file"):
        counts[status] += 1
        if status != "match":
            details.append(
                {"file": rel, "status": status, "sha256": digest, "build_only": kind == "sample"}
            )

    for name in (
        "dat",
        "g00",
        "manual",
        "SummerRU",
        "SummerRU/original",
        "SummerRU/original/dat",
        "SummerRU/original/g00",
    ):
        path = game / name
        if path.is_symlink() or path.is_junction():
            add(name, "conflict")
    if overlay is not None:
        files = EXTRA | {
            r
            for k, r, *_ in resources()
            if k != "sample" and r not in {"SiglusEngine.exe", "reg.ini"}
        }
        if (game / "reg.ini").exists() or installed:
            add("reg.ini" if (game / "reg.ini").exists() else "SummerRU/version.txt", "conflict")
        for rel in sorted(files):
            a, b = overlay / rel, game / rel
            if not a.is_file() or not b.is_file():
                add(rel, "missing")
            else:
                add(rel, "match" if sha(a) == sha(b) else "different")
        expected = next(row[2] for row in resources() if row[1] == "SiglusEngine.exe")
        add("SiglusEngine.exe", *inspect_file(game / "SiglusEngine.exe", expected, "-", False))
        status = "incomplete" if details else "manual"
    else:
        if not installed:
            for rel in sorted(RESERVED):
                if (game / rel).exists():
                    add(rel, "conflict")
        for kind, rel, expected, _, decoded in resources():
            path = original(game, rel)
            state, digest = inspect_file(path, expected, decoded, repacked, adapt_text)
            add(rel, state, digest, kind)
        states = {d["status"] for d in details if not d["build_only"]}
        if "conflict" in states:
            status = "conflict"
        elif states & {"different", "missing", "invalid"}:
            status = "different"
        elif installed:
            status = "installed"
        elif "alternate-text" in states:
            status = "alternate-text"
        elif "repacked" in states:
            status = "repacked"
        else:
            status = "supported"
    return {
        "status": status,
        "installer_marker": installed,
        "counts": dict(counts),
        "details": details,
    }


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("game", type=Path, help="Папка игры")
    parser.add_argument("--json", action="store_true", help="Отчёт для программ и ИИ-агентов")
    group = parser.add_mutually_exclusive_group()
    group.add_argument(
        "--repacked",
        action="store_true",
        help="Сравнить содержимое отличающихся ресурсов. Нужны зависимости сборки",
    )
    group.add_argument(
        "--overlay", type=Path, help="Сверить ручную установку с подготовленной папкой"
    )
    group.add_argument(
        "--adapt-text",
        action="store_true",
        help="Дополнительно проверить совпадение японского оригинала, кода и служебных строк",
    )
    args = parser.parse_args()
    if not args.game.is_dir() or (args.overlay and not args.overlay.is_dir()):
        parser.error("Папка не найдена.")
    if args.repacked or args.adapt_text:
        import importlib.util

        if not importlib.util.find_spec("siglus_ssu"):
            parser.error("Для углублённой проверки установите зависимости из requirements.txt.")
    report = inspect(args.game, args.repacked, args.overlay, args.adapt_text)
    if args.json:
        print(json.dumps(report, ensure_ascii=False, indent=2))
    else:
        print(MESSAGES[report["status"]])
        print("Совпало файлов —", report["counts"].get("match", 0))
        for item in report["details"][:25]:
            note = " (только для сборки)" if item["build_only"] else ""
            print(LABELS[item["status"]], "—", item["file"] + note)
        if len(report["details"]) > 25:
            print("Полный список доступен с --json.")
    return 0 if report["status"] in ("supported", "installed", "manual") else 1


if __name__ == "__main__":
    sys.stdout.reconfigure(encoding="utf-8")
    raise SystemExit(main())
