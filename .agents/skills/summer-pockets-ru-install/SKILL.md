---
name: summer-pockets-ru-install
description: Check, install, verify, adapt or remove the Russian Summer Pockets REFLECTION BLUE patch on a player's Windows PC. Use for unknown editions, existing mods, manual installation, a version mismatch or preservation of saves. For writing and editing the localization itself use summer-pockets-ru-dev.
---

# Install the Russian patch

Use the user's requested language for the report. Operate on the intended game directory only. A compatibility question authorizes inspection. Install, adapt or restore when the user asks for that action. Keep game data, paths and saves local.

## Identify the game and preserve progress

1. Resolve the user's game path. If omitted, check the working directory, relevant shortcuts or known game library entries. Resolve ambiguity between installations before writing. The target is REFLECTION BLUE. Verify `SiglusEngine.exe`, `Gameexe.dat`, `Scene.pck`, `dat` and `g00`. A title or engine version alone is insufficient. Check available space and write access. Prefer a normal writable directory without redirected resource folders.
2. Ask the player to close the game if it is running. Do not force-stop it. Before changes, preserve existing saves in an independent, dated location outside the game and checkout. Check local `savedata` and the Windows Documents known folder under `Key\Summer Pockets REFLECTION BLUE\savedata`, including redirected Documents. Verify the copies. Do not mix profiles, replace local saves or copy slots from basic Summer Pockets. Never publish a game or profile.
3. Find this repository by its `build.py`, `check_game.py` and `src/resources.tsv`. If necessary, obtain the user's intended release from [the project](https://github.com/MRGRD56/summer-pockets-rb-russian-translation/releases). Use `Summer-Pockets-RB-RU-Setup.exe` and `SHA256SUMS.txt` from the same release, or build from reviewed sources. Keep the matching installer for restoration. Avoid third-party mirrors and unrelated executables.

## Probe before writing

Use PowerShell. Set `$game` to the absolute game directory and `$setup` to the full path of the installer. For a downloaded or locally built pair, compare the digest before execution.

```powershell
$manifest = Join-Path (Split-Path -Parent $setup) 'SHA256SUMS.txt'
$expected = ((Get-Content -LiteralPath $manifest -First 1) -split '\s+')[0]
if ((Get-FileHash -LiteralPath $setup -Algorithm SHA256).Hash -ne $expected) {
    throw 'Installer checksum mismatch'
}
& $setup --check $game | Out-Host
$LASTEXITCODE
```

The pipe makes PowerShell wait for the GUI executable. Check the exit code after each invocation. `0` is success, `1` is a failed operation or mismatch, `2` is invalid usage. `--check` does not install anything.

- If `SummerRU\version.txt` exists, the translation already has an installer marker. `--check` with the matching installer verifies active files and originals. A successful check means that release is installed. For an update, restore with its own installer and check the new one before installing. A marker mismatch or damaged backup needs investigation.
- With source access, run `python check_game.py $game --json` at the checkout root for a standard-library report. In an installed folder it checks original inputs from the backup. Only the matching installer can verify active payload hashes. On an unmodified supported game, the ready-made installer can be used without Python.
- For failed checks, alternate translations, manual overlays, nonstandard installations, non-Windows targets or different engines, use [porting and recovery](references/porting.md). Do not keep retrying the same mismatch or replace the executable. A manual installation lacks an installer marker.

## Apply the requested mode

**Standard installation.** After a successful check of an unpatched target, run the following. Only append `--import` after `$game` on the install command when the user wants to copy compatible RB progress and no local `savedata` exists. That option copies available `global.sav` and `read.sav` from Documents. It does not migrate slots.

```powershell
& $setup --install $game | Out-Host
if ($LASTEXITCODE -ne 0) { throw 'Install failed' }
& $setup --check $game | Out-Host
if ($LASTEXITCODE -ne 0) { throw 'Verify the installed files and backup' }
```

**Dialogue style (1.1.0 and later).** The default on a fresh install is a dash with hanging indentation. For straight double quotes without indentation append `--quotes` to `--install $game`, `--prepare $game $files` or `build.py $game --manual`. To switch an existing managed installation, close the game, verify the same installer and run `--install $game --quotes` or `--install $game --dash`, then `--check $game`. Omitting a style preserves the existing selection. A loaded slot can still display cached text. Check the next line.

**Manual installation.** Use an independent full copy of the verified game. `& $setup --prepare $game $files | Out-Host` writes an overlay to a new directory outside the game, with an existing parent. Check the result before copying. For a source-only workflow use `build.py $game --manual` and `dist\overlay`. See [the manual procedure](../../../docs/installation.md#вручную). Move a matching `reg.ini` out of the copy, merge overlay contents into the copy and preserve unrelated files. Never replace the entire `dat` or `g00` directory. Verify the installer export with `--check-manual $copy`, or a source build with `check_game.py $copy --overlay $files`. Use only the matching verifier. The original game serves as rollback.

**Restore.** For a verified installed version, run `& $setup --restore $game | Out-Host` with that exact installer. Check the return code, restored files and saved progress. The installer retains local saves and changed shortcuts. For a manual copy return to the original installation and keep progress from the copy separately. Do not delete a user's modified files.

## Confirm launch and report

Start via `Summer Pockets RU.lnk` or the existing `SiglusEngine.exe` with the game directory as its working directory. Use normal Windows locale settings. Avoid registry edits, global font installation or locale changes. Where testing is authorized, verify Russian menus, the first dialogue, name spacing, backlog and save/load in a disposable slot. Use the bundled Nunito or Manrope. A clean test profile on a copy avoids overwriting the player's latest auto-save.

Report the identified variant, exact result, launch path, backup location, import decision, verification performed and how to restore. Distinguish file checks from a visual launch test. If blocked, report the failing resource and the safest remaining option.
