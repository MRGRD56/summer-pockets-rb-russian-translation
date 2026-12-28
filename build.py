"""Собрать русификатор для Windows. Файлы игры останутся без изменений."""

import argparse
import os
import shutil
import subprocess
import sys
import tempfile
from pathlib import Path
from time import perf_counter

from src import assets, config, database, fonts, scenes
from src.paths import ROOT, RU
from src.versions import inspect_file, original, resources, sha

CSC = Path(os.environ["WINDIR"]) / "Microsoft.NET/Framework64/v4.0.30319/csc.exe"
INSTALLER = ROOT / "src/installer"
FILENAME = "Summer-Pockets-RB-RU-Setup.exe"


def collect(source, target, repacked, adapt_text=False):
    """Only copy manifest entries. Never enumerate player profiles."""
    target.mkdir()
    cuts, images = {}, []
    for kind, rel, expected, frames, decoded in resources():
        path = original(source, rel)
        status, digest = inspect_file(path, expected, decoded, repacked, adapt_text)
        if status == "optional":
            continue
        if status == "repacked":
            print("Совпадает после распаковки —", rel)
        elif status == "alternate-text":
            print("Отличаются только заменяемые строки второго языка —", rel)
        elif status != "match":
            raise ValueError(f"Файл отсутствует или не подходит для сборки — {rel}")
        file = target / rel
        file.parent.mkdir(exist_ok=True)
        shutil.copyfile(path, file)
        if sha(file) != digest:
            raise ValueError(f"Во время копирования изменился файл {rel}")
        if kind in ("image", "sample"):
            cuts[file.stem] = list(map(int, frames.split(",")))
            if kind == "image":
                images.append(file.stem)
    return cuts, images


def compile_cs(output, sources, *flags, window=False):
    target = "/target:winexe" if window else "/target:exe"
    subprocess.run(
        [
            CSC,
            "/nologo",
            target,
            "/platform:x64",
            "/optimize+",
            "/codepage:65001",
            "/reference:System.Drawing.dll",
            "/out:" + str(output),
            *flags,
            *sources,
        ],
        check=True,
    )
    return output


def package(game, stage, work):
    icon = work / "island.ico"
    draw = compile_cs(work / "Icon.exe", [INSTALLER / "Icon.cs"])
    subprocess.run([draw, icon], check=True)
    make = compile_cs(work / "Make.exe", [INSTALLER / "Delta.cs", INSTALLER / "Make.cs"])
    payload = work / "patch.bin"
    reg = next(row[2] for row in resources() if row[1] == "reg.ini")
    subprocess.run([make, game, stage, payload, reg, work / "quotes.pck"], check=True)
    return compile_cs(
        work / FILENAME,
        [INSTALLER / f"{n}.cs" for n in ("Delta", "Package", "Setup")],
        "/reference:System.Windows.Forms.dll",
        "/reference:Microsoft.CSharp.dll",
        "/win32icon:" + str(icon),
        "/resource:" + str(payload) + ",patch",
        window=True,
    )


def run(setup, game, mode, success=True, *extra):
    proc = subprocess.run(
        [setup, "--" + mode, game, *extra], stdout=subprocess.PIPE, stderr=subprocess.PIPE
    )
    if proc.returncode != (0 if success else 1):
        raise RuntimeError(f"{mode} ({proc.returncode})\n" + proc.stderr.decode("utf8", "replace"))


def manifest(game):
    return {f.relative_to(game): sha(f) for f in game.rglob("*") if f.is_file()}


def test(setup, game, stage):
    """Exercise the actual installer only inside the disposable partial copy."""
    from struct import unpack_from

    from siglus_ssu import native_ops

    def pixels(data):
        if data[0] == 0:
            return data[:5] + native_ops.lzss32_unpack(data[5:])
        assert data[0] == 2
        n = 9 + 24 * unpack_from("<I", data, 5)[0]
        return data[:n] + native_ops.lzss_unpack(data[n:])

    assert game.parent == setup.parent and game.name == "original"
    save = game / "savedata"
    save.mkdir()
    (save / "placeholder").write_bytes(b"untouched")
    before = manifest(game)
    run(setup, game, "check")
    damaged = game / "Gameexe.dat"
    content = damaged.read_bytes()
    damaged.write_bytes(b"incompatible")
    run(setup, game, "install", False)
    damaged.write_bytes(content)
    assert manifest(game) == before
    manual = game.parent / "Ручная установка"
    run(setup, game, "prepare", False, game / "export")
    run(setup, game, "prepare", True, manual)
    run(setup, game, "prepare", False, manual)
    assert manifest(game) == before
    files = manifest(manual)
    assert files.keys() == manifest(stage).keys()
    shutil.copyfile(game / "SiglusEngine.exe", manual / "SiglusEngine.exe")
    run(setup, manual, "check-manual")
    with (game / "g00/sfight_help03.g00").open("rb"):
        run(setup, game, "install", False)
    assert manifest(game) == before and not list(game.glob(".SummerRU-*"))
    run(setup, game, "install")
    run(setup, game, "check")
    run(setup, game, "install")
    assert (game / "Summer Pockets RU.lnk").is_file() and not (game / "reg.ini").exists()
    for path in stage.rglob("*"):
        if not path.is_file():
            continue
        rel = path.relative_to(stage)
        assert sha(game / rel) == files[rel], rel
        a, b = path.read_bytes(), (game / rel).read_bytes()
        if path.suffix == ".g00":
            a, b = pixels(a), pixels(b)
        assert a == b, rel
    installed = manifest(game)
    scene = Path("Scene.pck")
    quoted = sha(game.parent / "quotes.pck")
    assert installed[scene] != quoted
    run(setup, game, "install", True, "--quotes")
    run(setup, game, "check")
    run(setup, game, "install")
    switched = manifest(game)
    assert switched[scene] == quoted
    assert {p for p in installed if installed[p] != switched[p]} == {
        scene, Path("SummerRU/version.txt")
    }
    run(setup, game, "install", True, "--dash")
    assert manifest(game) == installed
    font = game / "dat/ru-round.ttf"
    original = font.read_bytes()
    font.write_bytes(original[:64])
    run(setup, game, "restore", False)
    font.write_bytes(original)
    assert manifest(game) == installed
    run(setup, game, "restore")
    assert manifest(game) == before
    manual_quotes = game.parent / "Кавычки"
    run(setup, game, "prepare", True, manual_quotes, "--quotes")
    assert sha(manual_quotes / scene) == quoted
    shutil.copyfile(game / "SiglusEngine.exe", manual_quotes / "SiglusEngine.exe")
    run(setup, manual_quotes, "check-manual")
    run(setup, game, "install", True, "--quotes")
    assert sha(game / scene) == quoted
    run(setup, game, "restore")
    assert manifest(game) == before
    print("Оба оформления, переключение, ручная установка и откат прошли проверку.")


def build(source, work, check, manual, repacked, adapt_text, quotes):
    game = work / "original"
    stage = work / "stage"
    dist = ROOT / "dist"
    if manual and (dist / "overlay").exists():
        sys.exit("Папка dist/overlay уже существует. Перенесите её в другое место.")
    cuts, images = collect(source, game, repacked, adapt_text)
    fonts.write_fonts(stage)
    config.write_cfg(game, work, stage)
    database.build_all(game, work, stage)
    scenes.build(game, stage, quotes=quotes)
    if not manual:
        scenes.build(game, stage, quotes=True, target=work / "quotes.pck")
    if check:
        print("Совместимость, сценарий, шрифты и таблицы проверены.")
        return
    renderer = compile_cs(work / "Type.exe", sorted((ROOT / "src/graphics").glob("Type*.cs")))
    assets.build(game, work, stage, cuts, images, renderer, RU)
    (stage / "manual").mkdir()
    guide = (RU / "manual/index.html").read_text("utf8").replace("../fonts/", "../SummerRU/")
    (stage / "manual/index.html").write_text(guide, encoding="utf8", newline="\n")
    dist.mkdir(exist_ok=True)
    if manual:
        stage.rename(dist / "overlay")
        print("Файлы для ручной установки готовы. Игра не изменена.")
        print(dist / "overlay")
        return
    setup = package(game, stage, work)
    test(setup, game, stage)
    shutil.copyfile(setup, dist / FILENAME)
    (dist / "SHA256SUMS.txt").write_bytes(f"{sha(setup)}  {FILENAME}\n".encode())
    print(dist / FILENAME)


if __name__ == "__main__":
    sys.stdout.reconfigure(encoding="utf-8")
    os.environ["PYTHONUTF8"] = "1"
    os.environ["PYTHONIOENCODING"] = "utf-8"
    if not __debug__:
        sys.exit("Запустите Python без флага -O. Он выключает проверки сборки.")
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("game", type=Path, help="Папка английской сборки Alka")
    modes = parser.add_mutually_exclusive_group()
    modes.add_argument(
        "--check", action="store_true", help="Проверить текст без сборки графики и установщика"
    )
    modes.add_argument(
        "--manual",
        action="store_true",
        help="Подготовить файлы для ручной установки в dist/overlay",
    )
    parser.add_argument(
        "--repacked",
        action="store_true",
        help="Разрешить иной способ упаковки при полном совпадении содержимого",
    )
    parser.add_argument(
        "--adapt-text",
        action="store_true",
        help="Как --repacked, но допустить отличия в заменяемых строках второго языка при том же японском оригинале и коде сцен",
    )
    parser.add_argument("--quotes", action="store_true", help="Обычные кавычки для --manual")
    args = parser.parse_args()
    if args.quotes and not args.manual:
        parser.error("--quotes применяется с --manual. Установщик включает оба оформления.")
    start = perf_counter()
    temp = ROOT / ".build"
    temp.mkdir(exist_ok=True)
    with tempfile.TemporaryDirectory(dir=temp) as td:
        build(
            args.game.resolve(), Path(td), args.check, args.manual, args.repacked, args.adapt_text,
            args.quotes,
        )
    print(f"Готово за {perf_counter() - start:.1f} с.")
