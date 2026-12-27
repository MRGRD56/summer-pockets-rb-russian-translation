# Adaptation and recovery

Use the repository root for commands. Treat unrecognized source data as a compatibility problem. Do all experiments in a private working copy, with no shared writable game files, redirected directories or live saves. Keep the original installer, hashes and edition information together.

## Diagnose the mismatch

Resolve an incomplete path, running game, missing files or existing installation before attempting a port. Identify whether this is a supported Windows SiglusEngine edition. A different engine, console archive, managed package or different title needs separate tooling. For a compatibility layer, test in a copy of its environment. The included builder and installer target Windows x64.

With a verified source checkout and a trusted local game, use Python 3.12 x64. Reuse a prepared environment if available. See [the build guide](../../../../docs/build.md) for prerequisites. The full build requires the .NET Framework C# compiler and GDI+. Two staff signatures are copied from the original layers. Check their crop coordinates in `TypeCredits.cs` if the credits differ.

```powershell
python check_game.py $game --json
python -m venv .venv
$py = '.\.venv\Scripts\python.exe'
& $py -m pip install -r requirements.txt
& $py check_game.py $game --adapt-text --json
```

Read the JSON even on exit code 1. A safe local rebuild can be possible while the stock installer is incompatible. `details` contains relative paths and local fingerprints. `build_only` flags samples required for the renderer. A missing sample blocks a source rebuild, but the published installer does not consume that sample. Missing optional `reg.ini` is supported. A changed `reg.ini` may control an alternate profile and needs separate review.

| Status | Action |
| --- | --- |
| `supported` | Run the release installer's own `--check`. Resolve any installation or backup error first. |
| `installed` | Verify active files with the installer for that exact payload. Never layer a second build on top. |
| `repacked` | Build a local installer with `--repacked`. Only resources with matching decoded content qualify. |
| `alternate-text` | Use `--adapt-text` for the same Japanese source, script code, IDs and non-replaced strings. This includes lossless repacking. |
| `conflict` | Inspect existing files and redirections. Preserve them and work on a verified clean copy. |
| `different` | Determine the incompatible subsystem. Follow the manual port procedure below if the user requested adaptation. |
| `manual` or `incomplete` | These cover source overlay verification. Keep the original game intact. Compare against the actual overlay used. |

## Supported adaptations

Choose one mode from the report and use a separate checkout or retain any existing `dist` installer for rollback. Resolve mismatches in build-only samples first. A changed executable never qualifies automatically.

```powershell
$mode = '--repacked'  # use '--adapt-text' for alternate-text
& $py build.py $game --check $mode
if ($LASTEXITCODE -ne 0) { throw 'Source or layout mismatch' }
& $py build.py $game $mode
if ($LASTEXITCODE -ne 0) { throw 'Build or rollback test failed' }
$setup = (Resolve-Path -LiteralPath '.\dist\Summer-Pockets-RB-RU-Setup.exe').Path
```

Check the new executable against `dist\SHA256SUMS.txt`. It is bound to the actual input file hashes. Test `--check`, `--install`, `--check`, launch and `--restore` on a disposable full copy. Compare all restored resources with pre-install hashes. Apply to the user's target only after the requested adaptation passes and its state still matches the tested input. Keep the specific installer with the player. Do not publish a one-off build.

For a manual variant add `--manual` to the second build command. Use the resulting `dist\overlay` only with its original compatible copy. This mode does not produce or test an installer.

## Manual port for a genuinely changed edition

1. Inventory the edition, archive types, original executable version, resource layout, languages and save locations. Use locally available, readable files. Respect installation boundaries and avoid modifying platform clients or protection systems. Never use a different game's executable to force a match.
2. With an accessible Siglus scene archive run `& $py scenario.py $game --json`. Compare scene names by fingerprint, scene numbers, pack metadata, decoded hashes and Japanese blocks. `exact` means that the decoded script matched at the same ID. `moved` needs new references. `review` can indicate changed code even with an empty `unmatched_ranges`. A block covers up to 32 rows. `new` and `missing` require an explicit inventory. The report cannot establish whole-game compatibility on its own.
3. Inspect a changed region with `& $py scenario.py $game --show 1 0 20 --active`, substituting the actual scene and bounds. With a different language table check the Japanese reading, voice and speaker independently. Map relocated passages by exact source sequences with unique neighbors, role and voice. Reject ambiguous repeats. Never apply English matches or a fixed row shift as a global substitution. Use an available known edition for side-by-side comparison if needed. Record uncertain and untranslated sections in an ignored local report.
4. For a requested code port, maintain a separate profile in an isolated checkout. Re-derive every affected string reference, menu command, branch destination, exported function offset, calendar index, capture getter and save-preview layout from the target. `src/save_text.py` and `src/capture_text.py` are edition-specific. The baseline count of 517 scripts and 1,575 global commands is not universal. Review [the engineering notes](../../summer-pockets-ru-dev/references/workflow.md) for classification and validation.
5. Compare DBS column types, row keys, voice keys and formatting controls. Preserve gameplay data and numeric IDs. For changed G00s inspect dimensions, layers, alpha and state order. Reposition the lettering against that edition's own art. Verify the config, rendering grid, font names, input fields and default profile directory. Preserve platform-specific settings and unknown resources.
6. Keep strict fingerprints for the original release. A new profile needs its own reviewed manifest, structure checks and installer identity. Do not substitute a hash in `resources.tsv` to silence a failure. If the user asked for a local adaptation, package only the tested changes for that copy. Keep the original files and the full game out of distribution.
7. Compare re-decoded archives against the intended edits. Validate glyph coverage and line lengths. On a clean profile, verify boot without a locale change, title, first scene, one choice, backlog, saves and reload. Exercise changed screens and at least one point on each affected branch. Test restoration including lost or modified resources. If no safe port is possible, leave the live game unchanged and identify exactly which data or integration remains unsupported.

## Recovery

A `SummerRU\version.txt` marker identifies the payload and records whether `reg.ini` existed. Its matching backup is `SummerRU\original`. Do not edit the marker to impersonate another release. A modified shortcut can survive restoration. Preserve it and move it aside if it conflicts with a later installation.

If interrupted, preserve the whole game including `SummerRU`, any `.SummerRU-*` transaction directories, local `savedata` and Documents saves before inspecting hashes. Use a matching verified installer when possible. Recover partially installed files against known originals only in a separate copy. If the original files cannot be verified, retain the backups and use the player's own clean installation as the comparison source.
