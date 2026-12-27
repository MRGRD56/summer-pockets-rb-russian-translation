"""Source files live in the checkout. All game data stays in a temporary directory."""

from pathlib import Path

from siglus_ssu import pck

ROOT = Path(__file__).resolve().parents[1]
RU = ROOT / "ru"


def read_scenes(path):
    return pck.iter_pck_scene_dat_items(path.read_bytes(), scene_exe_el=b"")
