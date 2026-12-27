import re
import subprocess
import sys

from .fonts import faces

texts = {
    "GAMENAME": "Summer Pockets REFLECTION BLUE · Русская версия",
    "TWITTER.INITIAL_TWEET_TEXT": "Summer Pockets REFLECTION BLUE  https://key.visualarts.gr.jp/ #SummerPockets",
    "DUMMY_CHECK_STR": r"Вставьте диск Summer Pockets REFLECTION BLUE.\\n\\nЭто штатная проверка диска.",
    "DUMMY_CHECK_OK_STR": "Спасибо за покупку Summer Pockets REFLECTION BLUE!",
    "CONFIG.FONT.NAME": list(faces.values())[0],
    "FONT_FILE.000.NAME": "ru-sans.ttf",
    "FONT_FILE.001.NAME": "ru-round.ttf",
    "DIALOG.MESSAGE_CHRCOLOR.STR": "Выделять реплики цветом",
    "DIALOG.OBJECT_DISP.000.STR": "Показывать дату",
    "DIALOG.SLEEP.STR": "Снизить нагрузку на процессор, чтобы ускорить другие программы",
    "DIALOG.NO_WIPE_ANIME.STR": "Отключить анимацию переходов",
    "DIALOG.SKIP_WIPE_ANIME.STR": "Пропускать переходы по щелчку мыши",
    "DIALOG.NO_MWND_ANIME.STR": "Отключить анимацию окна реплик",
    "DIALOG.WHEEL_NEXT_MESSAGE.STR": "Переходить к следующей реплике прокруткой вниз",
    "DIALOG.KOE_DONT_STOP.STR": "Дослушивать голос при переходе к следующей реплике",
    "DIALOG.SKIP_UNREAD_MESSAGE.STR": "Пропускать и непрочитанный текст",
    "WARNINGINFO.RESTART_WARNING_STR": "Начать игру заново?",
    "WARNINGINFO.RETURNMENU_WARNING_STR": "Вернуться в главное меню?",
    "WARNINGINFO.RETURNSEL_WARNING_STR": "Вернуться к предыдущему выбору?",
    "WARNINGINFO.GAMEEND_WARNING_STR": "Выйти из игры?",
    "SAVE.NO_DATA_STR": "Нет сохранения",
    "SAVEINFO.DLGWND_CAPTION_TITLE_STR": "Сохранение",
    "SAVEINFO.DLGWND_DESIDE_BUTTON_STR": "Сохранить",
    "SAVEINFO.DLGWND_DATALIST_NAMEHEADER_STR": "Сохранение",
    "SAVEINFO.DLGWND_WARNING_CHKBOX_STR": "Запрашивать подтверждение перед перезаписью",
    "SAVEINFO.DLGWND_DBLCLICK_CHKBOX_STR": "Сохранять по двойному щелчку",
    "SAVEINFO.WARNING_STR": "Сохранить игру в эту ячейку?",
    "SAVEINFO.QUICK_WARNING_STR": "Создать быстрое сохранение?",
    "LOADINFO.DLGWND_CAPTION_TITLE_STR": "Загрузка",
    "LOADINFO.DLGWND_DESIDE_BUTTON_STR": "Загрузить",
    "LOADINFO.DLGWND_DATALIST_NAMEHEADER_STR": "Сохранение",
    "LOADINFO.DLGWND_WARNING_CHKBOX_STR": "Запрашивать подтверждение перед загрузкой",
    "LOADINFO.DLGWND_DBLCLICK_CHKBOX_STR": "Загружать по двойному щелчку",
    "LOADINFO.WARNING_STR": "Загрузить это сохранение?",
    "LOADINFO.QUICK_WARNING_STR": "Загрузить быстрое сохранение?",
    "CHRKOE.NOT_LOOK_NAME_STR": "???",
}
for key, val in zip(
    "READ_SKIP UNREAD_SKIP AUTO_SKIP AUTO_MODE HIDE_MWND SAVE LOAD RETURN_SEL CONFIG MANUAL VERSION RETURN_MENU GAME_END CANCEL".split(),
    "Пропустить прочитанное|Пропустить текст|Автопропуск|Авточтение|Скрыть текст|Сохранить|Загрузить|К предыдущему выбору|Настройки|Руководство|Об игре|Главное меню|Выйти из игры|Отмена".split(
        "|"
    ),
):
    texts["SYSCOMMENU." + key] = val
for n, s in enumerate(
    "Сироха Ао Камомэ Цумуги Мики Сидзуку Уми Сики Рёити Тэндзэн Кёко Кобато Инари Аи Нанами Хайри".split()
    + ["Другие (жен.)", "Другие (муж.)"],
    1,
):
    texts[f"CHRKOE.{n:03}"] = s
for i in range(4):
    if i:
        texts[f"DIALOG.OBJECT_DISP.{i:03}.STR"] = f"Показывать объект {i}"
    for a, label in [("SYSCOMMENU.LOCAL", "Локальный"), ("DIALOG.GLOBAL", "Общий")]:
        for m, t in [("MODE", "режим"), ("SWITCH", "переключатель")]:
            key = f"{a}_EXTRA_{m}.{i:03}"
            texts[key + (".STR" if a.startswith("DIALOG") else "")] = f"{label} {t} {i + 1}"
            for z in range(3):
                texts[key + f".ITEM.{z:03}.STR"] = f"Режим {z + 1}"
sizes = {
    "MWND.000.NAME_MOJI_CNT": "24",
    "MWND.000.NAME_MOJI_SPACE": "-14, 10",
    "MWND.000.NAME_MOJI_SIZE": "34",
    "MWND.000.MOJI_CNT": "138, 4",
    "MWND.000.RUBY_SIZE": "17",
    "MWND.000.MESSAGE_POS": "280, 116",
    "MWND.000.MOJI_SIZE": "34",
    "MWND.000.MOJI_SPACE": "-14, 9",
    "MWND.004.MOJI_CNT": "175, 4",
    "MWND.004.MESSAGE_POS": "294, 524",
    "MWND.004.MOJI_SIZE": "34",
    "MWND.004.MOJI_SPACE": "-14, 9",
    "MWND.005.MOJI_CNT": "42, 4",
    "MWND.005.MOJI_SIZE": "32",
    "MWND.005.MOJI_SPACE": "0, 13",
    "MSGBK.MOJI_CNT": "132, 26",
    "MSGBK.MOJI_SIZE": "30",
    "MSGBK.MOJI_SPACE": "-12, 10",
}
# The simamon battle window uses pale paper instead of the dark dialogue box.
battle_palette = (
    "37, 32, 38",
    "161, 21, 33",
    "10, 98, 44",
    "22, 65, 151",
    "145, 68, 0",
    "132, 26, 126",
    "250, 248, 230",
)
for idx in (0, 1, 3, 4, 5, 8, 9):
    sizes[f"SELBTN.{idx:03}.MOJI_SIZE"] = ("30" if idx == 3 else "36") + ", 1, 0, 0"


def write_cfg(game, base, out):
    subprocess.run(
        [
            sys.executable,
            "-m",
            "siglus_ssu",
            "-x",
            "--gei",
            str(game / "Gameexe.dat"),
            str(base / "ini"),
        ],
        check=True,
    )
    ini = base / "localized"
    ini.mkdir(exist_ok=True)
    lines = []
    for line in (base / "ini" / "Gameexe.ini").read_text("utf8").splitlines():
        key = line.partition("=")[0].strip().lstrip("#")
        if key in texts:
            line = re.sub('"[^"]*"', lambda m: '"' + texts[key] + '"', line, count=1)
        elif key in sizes:
            line = f"#{key} = {sizes[key]}"
        lines.append(line)
        if key == "COLOR_TABLE.200":
            lines.extend(f"#COLOR_TABLE.{i} = {rgb}" for i, rgb in enumerate(battle_palette, 201))
        if key == "MWND.005.MOJI_SIZE":
            lines.extend(
                (
                    "#MWND.005.MOJI_COLOR = 201",
                    "#MWND.005.FUCHI_COLOR = 207",
                    "#MWND.005.SHADOW_COLOR = 207",
                )
            )
    (ini / "Gameexe.ini").write_bytes(("\r\n".join(lines) + "\r\n").encode("utf-8-sig"))
    subprocess.run(
        [
            sys.executable,
            "-m",
            "siglus_ssu",
            "-c",
            "--gei",
            "--charset",
            "utf-8-sig",
            str(ini / "Gameexe.ini"),
            str(out),
        ],
        check=True,
    )
