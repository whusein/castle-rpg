# Castle RPG (working title)

2.5D pixel-art action RPG for PC, Android and iOS. Unity 6.3 LTS, URP.
This repo holds the game framework: folder layout, rules for the AI coding agent, data-driven content types,
core runtime systems and editor tools that build a playable test map.

## First-time setup (about an hour)

1. **Install tools.** Unity Hub, then the Unity CLI:
   - macOS: `curl -fsSL https://unity.com/install.sh | bash`
   - Windows (PowerShell): `irm https://unity.com/install.ps1 | iex`
   - Then `unity install lts -m android ios` and check it resolves to 6000.3.x.
   - Git and Git LFS, then run `git lfs install` once.
2. **Create the Unity project.** In Unity Hub: New project > **Universal 3D** template > name `CastleRPG`. Close Unity once it opens.
3. **Pull this framework into it.** In a terminal, inside the new project folder:
   ```
   git init -b main
   git remote add origin <this repo's URL>
   git fetch origin
   git checkout -t origin/main
   git add -A && git commit -m "project: add Unity project files"
   git push
   ```
4. **Open the project in Unity**, then run the menu items in order:
   - **CastleRPG > Setup > 1. Install packages and project settings** (adds Input System and Cinemachine; Unity may ask to restart for the Input System: say Yes)
   - **CastleRPG > Setup > 2. Build test map scene**
   - **CastleRPG > Setup > 3. Create sample data**
5. **Press Play** in `Assets/_Project/Scenes/Map_Test`. Move with WASD or arrows, a gamepad, or the on-screen stick.
6. **Connect Claude Code.** In Claude Code:
   ```
   /plugin marketplace add Unity-Technologies/unity-agent-plugin
   /plugin install unity@unity-agent-plugin
   ```
   Then in the project folder run `unity pipeline install` and, with the editor open, `unity status`.
7. **Smart Merge (optional, recommended).** Add Unity's YAML merge tool to git so scene conflicts merge cleanly:
   ```
   git config merge.unityyamlmerge.name "Unity SmartMerge"
   git config merge.unityyamlmerge.driver "'<path to UnityYAMLMerge>' merge -p %O %B %A %A"
   ```
   UnityYAMLMerge ships with the editor under `Editor/Data/Tools/`.

## Why scripts may not compile at first

The game scripts need the Input System and Cinemachine. Their assembly only compiles once both packages are
present, so step 4.1 always works on a fresh project. If you see no CastleRPG > Setup > 2 menu, step 4.1 has not
finished yet: check the Console.

## Where things go

See `CLAUDE.md` for folder layout, naming and code rules, and `Docs/architecture.md` for how the systems fit.
Log every AI-generated asset in `Docs/asset-log.csv`.
