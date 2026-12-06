# Castle RPG (working title)

Solo developer, new to Unity, experienced software engineer. 2.5D pixel-art action RPG.
Unity 6.3 LTS, URP, C#. One project builds to PC (Steam first), Android and iOS.
Design source of truth: the Game Design Brief in the Claude project. If a request conflicts with it, say so.
Current goal: Milestone 1 (one map, one walkable character, three platforms). Push back on later-milestone work.

## Folder layout (Assets/)
- _Project/Scripts/Data/        ScriptableObject definitions (GameDef subclasses). Content types only, no behaviour.
- _Project/Scripts/Core/        Game service hub (Game.cs), inventory, quality settings
- _Project/Scripts/Castle/      Castle rules (recruits -> facilities -> stages), plain C#
- _Project/Scripts/Dungeon/     Seeded random, run seeds, run state, later the room generator
- _Project/Scripts/Player/      Input reader, movement, sprite billboard and animation
- _Project/Scripts/Save/        Save data and stores (local now, cloud later)
- _Project/Scripts/Text/        TextDB: all player-facing text by key
- _Project/Scripts/UI/          HUD, safe area, touch controls, debug overlays
- _Project/Scripts/Editor/      Editor-only tools (Bootstrap has no package deps)
- _Project/Data/<Type>/         Content assets: Items, Recruits, Facilities, Dungeons, ...
- _Project/Resources/           GameDatabase.asset and Text/<lang>.json only
- _Project/Art/{Sprites,Textures,Materials,Models}/   _Project/Audio/{Music,SFX}/
- _Project/Prefabs/  _Project/Scenes/  _Project/Settings/ (input actions, URP assets)
- _Project/Dialogue/            Yarn or Ink files (tool not chosen yet)
- ThirdParty/                   Imported assets and plugins, never edited

## Architecture rules
- Content is data. New items, recruits, facilities, enemies, dungeons = new GameDef assets, not new code.
  After adding assets run CastleRPG > Data > Refresh Database.
- Every GameDef has a stable string id. Saves and the future server use ids, never asset references.
- Game rules (CastleState, DungeonRun, Inventory) are plain C# classes with no scene dependencies.
  MonoBehaviours are thin: they read input and show state.
- Global services are reached through CastleRPG.Core.Game (Game.Save, Game.Castle, Game.Inventory, Game.Database).
- Dungeon generation uses SeededRandom only. Never UnityEngine.Random or System.Random for anything a seed must reproduce.
- All player-facing text goes through TextKey / TextDB and lives in Resources/Text/<lang>.json.
- Input: Unity Input System via Settings/GameInput.inputactions and InputReader. Never the old Input class.
  Touch first: every action needs an on-screen control.
- Camera: Cinemachine 3 (Unity.Cinemachine, CinemachineCamera). Never the legacy CinemachineVirtualCamera.
- Sprites: point filtering, no compression, one pixels-per-unit value for all characters (style lock).
- No new packages or Asset Store imports without asking.

## Naming
- C#: namespace CastleRPG.<Folder>; PascalCase types and methods; camelCase serialized fields; one class per file.
- Assets: TYPE_Name_Variant, e.g. SPR_Hero_Walk_Down, MAT_Ground_Grass, SFX_Sword_Hit_01, REC_Smith, DUN_OldCellar.
- Ids: lowercase dotted, e.g. recruit.smith, item.iron_ore. Text keys: <area>.<thing>.<field>, e.g. item.iron_ore.desc.
- Scenes: Map_<Name>, Castle_<Stage>, Test_<Name>.

## Working with the editor
- Use the Unity plugin skills and the `unity` CLI to inspect and change the open editor.
- After code changes, read the console and fix errors before saying a step is done.
- Explain each step in one or two lines and say how to test it in Play mode.

## Git
- One feature per commit. Message: `<area>: <what changed>`, e.g. `player: add dodge roll`.
- Binary assets go through Git LFS (.gitattributes). Never commit Library/, Temp/, Logs/, UserSettings/ or builds.
- Every AI-generated asset gets a row in Docs/asset-log.csv: file, tool, plan, date, licence link.
