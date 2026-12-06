# Architecture

## Layers

1. **Data** (`Scripts/Data`): ScriptableObject types for content. Designers (you, or Claude) add assets, not code.
2. **Rules** (`Castle`, `Dungeon`, `Core/Inventory`, `Save`): plain C# classes holding game logic and state. Testable without scenes.
3. **Presentation** (`Player`, `UI`, scenes, prefabs): MonoBehaviours that read input, call rules, and draw results.
4. **Services hub** (`Core/Game`): created before the first scene. Owns the save, inventory, castle and database.

## Content types

| Type | What it is | Links to |
| --- | --- | --- |
| CharacterDef | Playable fighter in the swap party | SpriteSetDef |
| RecruitDef | Castle resident, fixed template | FacilityDef, optional CharacterDef, quest dialogue |
| FacilityDef | Building in a fixed castle slot | offers ItemDefs |
| CastleStageDef | Preset growth stage | recruits required |
| ItemDef | Gear, materials, furniture, costumes | stats |
| EnemyDef | Enemy | SpriteSetDef, LootTableDef |
| LootTableDef | Weighted drops, rolled with SeededRandom | ItemDefs |
| DungeonDef | Dungeon template for story, daily and weekly runs | enemies, boss, loot, rescuable recruits |
| DungeonModifierDef | Daily or weekly rule twist | extra enemies |
| SpriteSetDef | Idle and walk frames in four directions | sprites |

## Core loop in code

Dungeon run (`DungeonRun`, seeded) -> loot into `Inventory`, rescued recruits into `CastleState.AddRecruit`
-> recruit opens their `FacilityDef` -> enough recruits raise the `CastleStageDef` -> `SaveSystem.Save`.

## Later hooks (not built yet)

- `ISaveStore`: add a cloud store when the backend is chosen (roadmap step 5).
- `RunSeed.OfflineDaily/OfflineWeekly`: replaced by server-issued seeds.
- Dialogue: Yarn Spinner or Ink, keyed from `RecruitDef.personalQuestDialogue`.
