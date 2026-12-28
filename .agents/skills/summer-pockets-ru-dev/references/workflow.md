# Editing and engineering notes

Use the repository root for paths and commands. Read the sections relevant to the change.

## Recover a source alignment

The baseline package has 517 script entries. The 441 TSVs contain editable records. Several other scripts need layout edits only. A missing TSV does not by itself imply missing dialogue. The baseline includes 96,873 `text` and 310 `battle` records, plus 520 `choice` records.

- Read `src.paths.read_scenes`, `src.scenes.strings` and `src.scene_ids.japanese`. Match the zero-based scene and string IDs, including empty entries. Use the original Japanese table for meaning. A matching active string in another route does not establish that its underlying Japanese is identical.
- For newly introduced scripts, obtain a local `siglus_ssu.dat.dat_disassembly_bundle` using the item's blob, relative path and pack context with validated output. Verify completeness and equality of `str_list` to the active table. Classify dialogue and speaker labels with `textmap.iter_dat_string_uses` and `namae_list`. Inspect the actual call site for every ambiguous use.
- In the trace, follow string-valued `CD_PUSH` operands (form 20) to `global.selbtn`, `global.sel` and `global.selmsg`. Also inspect `CD_TEXT`, `CD_NAME`, history additions, ruby readings, string joins, dynamic counters, system dialogs, tutorial prompts and display-only database calls. A displayed word may be split around a pause or added only to the backlog. Exclude texture paths, voice IDs, internal lookups and variables.
- Build a private table keyed by scene and row. Include the Japanese text, active text, role, speaker, voice, neighboring context and the proposed Russian. Keep one record per emitted fragment. Export only reviewed Russian rows to the project. Preserve the story's branch graph, read markers and scene numbering.
- The structure checksum in `src/scenes.py` covers ordered `scene/id/kind` values with a trailing LF per row. A wording edit never needs a checksum change. For a genuinely new row, review the classification and all affected alignment and layout tests before updating the checksum in a dedicated port. `src/scene_ids.tsv` is a separate guard for the supported source edition.

## Editorial decisions

Use natural spoken Russian, consistent ё, «ёлочки», dialogue dashes and a single ellipsis. Preserve the comic beat, pauses, stutters and meaningful unfinished phrases. Check how a line sounds read aloud. Keep intentional child speech and distinctions between ты and вы. A speaker label can conceal an identity. Preserve the reveal point. Check pronouns and past-tense gender again whenever the narrator changes.

Use Polivanov transliteration from Japanese readings. Do not infer spellings from English romanization or supply unsupported readings for staff. Preserve Japanese family name order in introductions. Keep Цумуги Вендерс in that order. Before a name is revealed, check the speaker's age in context when translating 女の子 or 少女.

| Context | Established forms |
| --- | --- |
| Protagonist, nickname | Такахара Хайри, Пайри |
| Island and town | Торисиродзима, Торисиро |
| Names | Нарусэ Сироха, Соракадо Ао, Аи, Кусима Камомэ, Цумуги Вендерс |
| Names | Номура Мики, Номики, Мидзуори Сидзуку, Камияма Сики, Уми |
| Friends and family | Митани Рёити, Кано Тэндзэн, Кёко, Кобато, Нанами, Инари, Саги |
| Address | -сан, -тян, -кун, -сама, -сэмпай, -сенсей, братик |
| Established Russian spellings | сашими, темпура, сенсей, саке, цундере, вакаме, шисо |
| Retain these readings | сэмпай, моти, даси, куноити, кабэдон, сэппуку, караагэ, рамунэ, сётю, сёдзё, сэмбэй |
| Recurring terms | молодёжный союз, жареный рис, «Паринглс», Мугю, досукой |
| Games | симамон, «Битва симамонов», Король острова, симапонг, Гэмбу |

Use neuter singular agreement for сашими. In 011:130, Umi contrasts the sounds «са-са-ми» and «са-си-ми». Preserve the syllables and the later сасами / хасами joke. Keep Камэкамэха in both the dialogue and achievement, as the parody depends on the repeated syllables.

Preserve the significance of `■` in memory scenes. Retain intentional Japanese glyphs when the characters discuss their shapes. The clues on the map and book must agree with both the initial riddle and the later explanation. Do not resolve the ambiguous кайдзин / кайтэй joke in advance or make the faded title character fully legible. Check voice variants before propagating a change across similar scenes.

## Typography and runtime

The engine assigns discrete cell advances. Normal Unicode must remain in the editable files. `lettering.py` maps display strings and `fonts.py` creates matching internal Torishiro Round and Torishiro Sans faces from the supplied OFL fonts. Keep both faces and the conversion routines synchronized.

- Main text starts at x=369 (window 7 + message 362) with or without portraits. Keep 34 px, tracking −14, full cells of 20 px and narrow advances of 3 px. Wrap on words at 1,228 px and keep all four rows clear of the animated butterfly. Keep the 35 px hanging indent for dash dialogue only. Check joined fragments in the running game even when individual strings pass.
- Check the message and backlog separately. The 32 px monologue at 41:157 uses 18/2 px advances in the message and 18/3 in the log. Keep log lines within 1,200 px to avoid the scrollbar. Verify the following line returns to 34 px. Four entries in `SHORT_SHOUTS` use 47 px. Keep the matching size commands in `src/save_text.py` and preserve script offsets for old saves.
- Keep the source dialogue dash in the TSV. The builder produces both styles from the same rows. Update `SPEECH_END` in `src/lettering.py` if the last visible fragment of a split utterance changes. Verify that the straight quotation marks enclose the whole utterance, including any interruptions, and preserve inner «quotes». Test the installer switch in both directions.
- Speaker labels and backlog spaces have different advances. `name_codes` and `word_codes` cover names up to four words. Test a multiword name such as «Мальчишка В» in its panel, the backlog, save previews and a reloaded slot. The preview helper in `src/save_text.py` must understand every new display code.
- Check `ru/emphasis.txt` for 48 px shouts, scene 5 row 3547 for the 28 px whisper, and full-screen captions in 200 and 483. Keep scene 184 row 84 right-aligned. The engine supplies special spacing for ruby, choice buttons and half-width text.
- `src/config.py` sets window and menu properties and the battle palette. `src/save_text.py` changes presentation code in selected scenes. `src/capture_text.py` redirects seven display lookups to full-width columns. Confirm matches at every bytecode edit and relocate branch targets and exported function offsets when sizes change. The baseline has 1,575 exported commands.
- Keep the stock executable. The installer moves a matching `reg.ini` into the backup if present. The supported build then uses local `savedata`. Preserve the ability to launch with the normal Windows locale. Old saves can cache text, glyph metrics and program positions.

## Graphics and databases

`src/resources.tsv` has five tab-separated fields per resource. They are the type, relative filename, SHA-256, selected cuts and decoded fingerprint. `image` files are targets. `sample` files are local references used when rendering. Graphics assets are never part of the source checkout.

`src/assets.py` decodes selected layers into the temporary `ui` directory. `Type.cs` and its partial classes render at original resolution into `rendered`. The packer checks dimensions, cut rectangles and the output set. The baseline changes 622 G00 files with 2,368 layers including two extra calendar month layers.

- Look for menu text in `TypeControls`, `TypeSettings`, `TypeSave` and `TypeMaps`. Inspect `TypeFight`, `TypeHelp`, `TypeTennis` and `TypePongHelp` for minigames. Check all cut states and overlays against the original UI. Hitboxes and layers can extend past a visible label.
- In `ru/graphics/ef_*.txt` a bar breaks a line. Some cards also feed `src.scenes.effects`. `TypeDiary` and `TypeProps` typeset notes and books. Preserve writing angle, ruling, texture, legibility and reveal timing.
- In credit files a single bar separates role and credit. A double bar separates peer names. `#` starts a heading and `@` reserves a blank. Keep each `.rows` aligned with its `.ru`. Two staff signatures intentionally retain their Japanese spelling. Verify joins across roll segments.
- `ru/database/tennis.ru` uses voice ID and text separated by a tab. Keep all 701 distinct keys. Each half of a paired bubble must fit 44 cells. Synchronize the corresponding voice lines in the script. Preserve `#D` breaks in battle descriptions. Keep opponent titles at most 27 characters. Do not alter stats, item identifiers or move effects.
- The capture text uses separate display columns in `sfight_shimamon`, `sfight_feed` and `sfight_capture_spot`. Keep menu half-width strings separate from dialogue text. Check a capture, the battle log, library, deck naming and score screen.

## Verify and package

Use `build.py --check` while editing and the full build for release. The packer checks IDs, glyphs, re-decoded text, expected code edits, exported offsets and output layers. The full installer test compares decompressed graphics because equivalent compression can produce different file bytes. Test both fonts, representative choices, saves, hover states and the changed path in a disposable runnable copy.

`src/installer/Make.cs` constructs the differential payload from the user's originals. `Delta.cs` handles raw and image deltas. `Package.cs` checks the version and hashes, stages changes and preserves originals. `Setup.cs` implements the GUI and CLI. A rebuild that changes the payload needs its own installer for restoration. Keep the matching executable for every deployed version.

Before any authorized release, build a clean snapshot of the intended commit. Verify installation and restoration, audit tracked paths and diff for game assets, extracted source, personal paths, logs and profiles. Retain the OFL notices. Attach only `Summer-Pockets-RB-RU-Setup.exe` and `SHA256SUMS.txt`. Compare the uploaded SHA-256 against the local artifact and verify tag, commit and visibility. Do not publish an adaptation tested only on an individual user's files as a general release.
