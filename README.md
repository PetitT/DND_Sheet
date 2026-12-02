# D&D 3.5 Characters

A mobile (Android-first) character manager for Dungeons & Dragons 3.5, built with Unity 6.3 and UI Toolkit.

- Keep several characters and switch between them.
- Abilities, classes and levels (multiclass and custom/prestige classes), skills, feats, equipment, money, spells per day.
- You write your ability scores (current score + a temporary bonus/penalty) and your hit points (current and max);
  the app doesn't calculate those.
- Everything else is calculated from SRD rules and your scores: ability modifiers, AC / touch / flat-footed, saves,
  BAB and iterative attacks, weapon attack and damage lines, skill totals (ranks, armor check penalty, synergies,
  racial and feat bonuses), speed in armor, spell slots with bonus spells and save DCs.
- Item weight, carrying capacity and load are not tracked.
- 3.5 bonus stacking: same-type bonuses don't stack, except dodge, circumstance and untyped; penalties always stack.
- Tap any calculated number to see how it's built; tap an ability or the hit points to edit them.
- Effects (Bless, Mage Armor...) and magic items (Ring of protection, Cloak of resistance...) as toggleable modifiers.
- Characters saved by older versions are migrated: their calculated scores and HP become the written values.
- Saved on the device as JSON (autosave). Export/import through the clipboard.

Rules content comes from the D&D 3.5 System Reference Document (Open Game License). Non-SRD content can be entered
as custom feats, classes, items and effects.

## Project layout

| Path | What |
|---|---|
| `Assets/DnD/Core` | Rules engine: character model, SRD data, calculator. No Unity dependency (`noEngineReferences`). |
| `Assets/DnD/App` | Unity app: storage, UI Toolkit screens (built in C#), theme and stylesheet in `Resources/DnD`. |
| `Assets/DnD/Editor` | Menu **D&D**: apply player settings (portrait, windowed 480x900 on Windows), build the Windows player. |
| `Assets/DnD/Tests/Editor` | NUnit tests (Unity Test Runner, EditMode). |
| `Tools/CoreTests` | Runs the rules tests without Unity: `dotnet run` in that folder. |
| `Tools/CompileCheck` | Compiles all app code against the Unity 6.3 DLLs: `dotnet build` in that folder. |

The app starts itself in any scene (`AppBootstrap`), so there is nothing to wire up in the scene.

## Look and art

Parchment-sheet theme: paper cards with ink borders, crimson and gold accents, leather top and tab bars.

- Fonts: [Cinzel](https://github.com/NDISCOVER/Cinzel) (titles, labels, numbers) and
  [Crimson Pro](https://github.com/Fonthausen/CrimsonPro) (body), both from Google Fonts under the SIL Open Font
  License (`Assets/DnD/App/Fonts/OFL-*.txt`).
- Paper and leather textures are generated procedurally: **D&D > Generate Art (fonts + textures)** rebuilds them
  and the font assets.
- Ornaments, the d20 level badge and the tab icons are drawn in code with Painter2D (`App/UI/Art.cs`); their colors
  come from `App.uss` (`color` for strokes, `--fill` for fills).

## Running

- **Editor:** open the project in Unity 6000.3.22f1, press Play. Use the Game view's Simulator (or a portrait
  resolution like 1080x2400) to see the phone layout. The Escape key acts as the Android back button.
- **Windows:** menu **D&D > Build Windows Player** builds to `Builds/Windows/DND.exe`.
- **Android:** install the Android Build Support module for 6000.3.22f1 in Unity Hub, switch the platform to
  Android in Build Profiles, and build. Run **D&D > Apply App Player Settings** first to lock portrait orientation.

Characters are stored in `Application.persistentDataPath/characters` (deleted ones go to `characters/trash`).

## Screenshot tour

`DND.exe -dndTour <folder>` creates the example characters in a throwaway data folder, opens every screen,
saves a PNG of each into `<folder>` and quits. Handy for checking layout changes.
