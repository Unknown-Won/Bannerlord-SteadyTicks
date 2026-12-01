# Translating Steady Ticks

Every text Steady Ticks shows in game (its settings in Mod Configuration Menu, including the
"Steady Ticks: Mods" page) comes from `SteadyTicks/ModuleData/Languages/module_strings.xml`. That English
file is the template for a translation. Log files stay in English.

## Make a translation

1. In the installed mod, open `Modules/SteadyTicks/ModuleData/Languages` (or the same folder in your mod
   manager's copy of the mod).
2. Make a folder for your language next to `module_strings.xml`, for example `DE` for German.
3. Copy `module_strings.xml` into that folder and rename the copy, for example `module_strings_de.xml`.
4. In the copy, change `<tag language="English" />` to your language's name as the game spells it
   (see below), then translate each `text="..."` value.
5. In the same folder, create `language_data.xml`:

   ```xml
   <?xml version="1.0" encoding="utf-8"?>
   <LanguageData id="Deutsch">
     <LanguageFile xml_path="DE/module_strings_de.xml" />
   </LanguageData>
   ```

   `id` must be exactly the game's name for the language. `xml_path` is relative to the `Languages`
   folder, so it starts with your folder name.
6. Save both files as UTF-8, start the game with that language selected, load a campaign and check the
   Steady Ticks pages in Mod Options.

The result looks like this:

```
SteadyTicks/ModuleData/Languages/
  language_data.xml          (English, part of the mod)
  module_strings.xml         (English, part of the mod)
  DE/
    language_data.xml        (your file)
    module_strings_de.xml    (your translation)
```

## Rules for the texts

- Keep every `id` unchanged. Only `text` is translated.
- Keep `{HOURLY}`, `{DAILY}` and `{WEEKLY}` as they are: the mod puts the number of that mod's hourly,
  daily and weekly listeners there. You can move them anywhere in the sentence.
- Inside `text="..."`, write `&quot;` for `"`, `&amp;` for `&`, `&lt;` for `<` and `&gt;` for `>`.
- An id you leave out shows in English, so a partial translation still works.
- After a mod update, compare your file with the new English `module_strings.xml` and add any new
  ids. Ids whose English text changed in meaning get a new id, so old translations never show a
  wrong text.

## Language names

Use the `id` from the game's own file for your language, found in
`Modules/Native/ModuleData/Languages/<folder>/language_data.xml` in the game folder. The usual
folders are `BR`, `CNs`, `CNt`, `DE`, `FR`, `IT`, `JP`, `KO`, `PL`, `RU`, `SP` and `TR`.

## Sharing a translation

Upload it as its own mod that contains only `SteadyTicks/ModuleData/Languages/<folder>/` and requires
Steady Ticks, or send it to the Steady Ticks author to include in the mod.

## For the author

`tools/CheckStrings.ps1` checks that every `{=SteadyTicks_...}` text in the code matches
`module_strings.xml`. Run it before packaging; `-Write` rebuilds the XML from the code.
