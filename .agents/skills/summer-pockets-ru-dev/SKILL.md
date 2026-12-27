---
name: summer-pockets-ru-dev
description: Develop or revise the Russian localization of Summer Pockets REFLECTION BLUE in this repository. Use for source alignment, Japanese-to-Russian editing, typography, G00 lettering, minigames, patch engineering, build verification and release preparation. For an end user's installation or version port, use summer-pockets-ru-install.
---

# Develop the Russian localization

Work from the checkout containing `build.py`, `ru` and `src`. Keep player-facing material in Russian. Treat the game as read-only input. Put extracted material in the ignored `.build` tree. Test in an independent game copy with its own saves. Keep the player's live profile out of test fixtures.

## Establish the input

Use the user's own Windows edition of REFLECTION BLUE. Look for `SiglusEngine.exe`, `Scene.pck`, `Gameexe.dat`, `dat` and `g00`. Basic Summer Pockets has different scripts and saves. A file version alone does not identify the edition.

Run PowerShell from the repository root. Set `$game` to the actual directory. Use an existing matching environment or create the project venv once. The tested build uses Python 3.12 x64, the .NET Framework 4.8 C# compiler and Windows GDI+. See [build instructions](../../../docs/build.md).

```powershell
python check_game.py $game --json
python -m venv .venv
$py = '.\.venv\Scripts\python.exe'
& $py -m pip install -r requirements.txt
& $py scenario.py $game --json
```

`check_game.py` uses only the standard library in its default mode. If the edition differs, follow the [porting workflow](../summer-pockets-ru-install/references/porting.md) before using its IDs. For an installed copy the tools read the preserved originals in `SummerRU\original`. Use the matching installer to validate the active game as well.

## Locate and translate a passage

1. Search `ru/scenes/*.tsv` for a distinctive fragment. Use the three-digit filename as the scene number and the first field as the string ID. Never substitute the physical TSV line number.
2. Read both sides of a dialogue and nearby choices. For example, `& $py scenario.py $game --show 1 3 16 --active` shows inclusive zero-based IDs, Japanese, active text and Russian. The supported edition retains a separate Japanese table inside the same archive. Prefer it for meaning, the spoken Japanese for readings and delivery, and the active table for script layout. Keep raw text local.
3. Follow the viewpoint, speaker, route, loop and relationship at that exact point. Check what the player can know. An English line may paraphrase, combine pieces or reveal a clue earlier. If a name or pun is uncertain, use adjacent dialogue and the corresponding voice in the user's game. Preserve meaningful ambiguity. See [editorial and engine notes](references/workflow.md) for terminology and edge cases.
4. Edit UTF-8 TSV as `id<TAB>kind<TAB>JSON string`. Keep the row order, gaps, IDs and kinds. Dialogue dashes belong to the JSON string. Preserve escapes and intentional spaces. Do not insert typesetting codes by hand. A JSON `null` delegates to `effects()` or retains a diagnostic label. Edit its real source.
5. Check duplicates by Japanese text, speaker and purpose, including the backlog, voiced variants, recap cards and minigames. Replay intended echoes consistently. Preserve differences caused by age, politeness, context or memory. Review every changed line in continuous Russian and then against Japanese for omissions, point of view and causality.

For a large translation split by coherent scenes with shared terminology and disjoint outputs. If the user requests Luna or Terra for drafting, delegate only to the requested available agents. Keep contextual comparison and final Russian editing with the lead editor. Respect any ban on local models, including OCR. Do not send the player's files to external translation services.

## Find the correct source

| Work | Entry points |
| --- | --- |
| Archive, string IDs, types, substitutions | `src/paths.py`, `src/scene_ids.py`, `src/scenes.py`, `src/repack.py` |
| Body, names, shouts, choices, fonts | `src/lettering.py`, `ru/emphasis.txt`, `src/fonts.py`, `src/config.py` |
| Graphics and text on objects | `ru/graphics`, `src/graphics/Type*.cs`, `src/assets.py`, `src/resources.tsv` |
| Database and battle lines | `ru/database`, `src/database.py`, `src/capture_text.py` |
| Menu layout, save previews, calendar | `src/save_text.py`, `src/config.py` |
| Player guide | `ru/manual/index.html` |
| Installer and rollback | `src/installer/Make.cs`, `Delta.cs`, `Package.cs`, `Setup.cs` and `build.py` |

Read [the relevant implementation notes](references/workflow.md) before changing a file format, font, offset, render layer or release package.

## Verify the result

```powershell
& $py build.py $game --check
if ($LASTEXITCODE -ne 0) { throw 'Text build failed' }
& $py build.py $game
if ($LASTEXITCODE -ne 0) { throw 'Package tests failed' }
```

The full build runs a real install, manual export, repeat install, damaged-input and rollback tests on disposable resources. It does not run the game. Use Python without optimization. Do not disable assertions or regenerate signatures to silence a failure. A failed build can leave an older `dist` artifact behind.

Test the exact new executable on an independent runnable copy. Start via `Summer Pockets RU.lnk` under the normal Windows locale. Check the edited path, both fonts, backlog, choices, save preview, reload and neighboring dialogue. For UI changes also test hover, pressed and disabled states, the longest label and relevant minigames. Verify rollback after closing the game. Report what was actually observed and any paths not exercised. Distinguish full script coverage from a full playthrough.

For release work, inspect the staged file list, test an archive of the commit in a clean environment and verify the exact installer digest. Keep game files and profiles private. Publication, tagging and changes to repository visibility require the user's authorization.
