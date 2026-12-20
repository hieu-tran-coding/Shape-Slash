# Shape’n’Slash — Project Structure & Naming Conventions

> **Purpose:** Define where every script, prefab, scene, asset, and `ScriptableObject` lives so both teammates can navigate and add content consistently. (Also serves as the reference for GDD §8.6.)

---

## 1. Folder Layout (`Assets/_Project/`)

```text
Assets/
├── _Project/
│   ├── Art/
│   │   ├── Sprites/         # 2D geometric shapes, icons, UI sprites
│   │   ├── Materials/       # 2D materials / shaders
│   │   └── VFX/             # Hit flashes, slash trails, death bursts
│   ├── Audio/
│   │   ├── Music/           # 8-bit tracks (Menu, Early, Mid, Late, Boss, End)
│   │   └── SFX/             # slash, woosh, exp_pickup, hit, explosion
│   ├── Data/
│   │   ├── Characters/      # CharacterDefinition ScriptableObjects
│   │   ├── Weapons/         # WeaponDefinition ScriptableObjects
│   │   ├── Enemies/         # EnemyDefinition ScriptableObjects
│   │   ├── Upgrades/        # UpgradeDefinition ScriptableObjects
│   │   └── Waves/           # WaveSchedule / RunConfig ScriptableObjects
│   ├── Localization/        # Externalized string tables (EN, future VI)
│   ├── Prefabs/
│   │   ├── Player/          # Player prefab & weapon visuals
│   │   ├── Enemies/         # Geometric enemy & boss prefabs
│   │   ├── Pickups/         # EXP gems
│   │   ├── Projectiles/     # Enemy & boss projectiles
│   │   └── UI/              # HUD, UpgradeCard, PauseMenu, etc.
│   ├── Scenes/
│   │   ├── MainMenu.unity
│   │   ├── Tutorial.unity
│   │   └── Gameplay.unity
│   ├── Scripts/
│   │   ├── Core/            # GameManager, StateMachine, ObjectPool, SaveSystem
│   │   ├── Player/          # SlingshotController, PlayerHealth, Weapons
│   │   ├── Enemies/         # EnemyBase, behaviors, WaveSpawner, Boss
│   │   ├── Progression/     # ExpManager, UpgradeSystem, MetaProgression
│   │   └── UI/              # HUDController, LevelUpUI, MenuUI, SettingsUI
│   └── UI/                  # Fonts, TextMeshPro assets, UI themes
├── Scenes/                  # Empty default folder (do not place game scenes here)
└── Settings/                # URP 2D & InputSystem_Actions configuration
```

---

## 2. Naming Conventions

### General Rules
- Use **PascalCase** for folders, C# scripts, Prefabs, Scenes, and `ScriptableObject` assets.
- Keep names descriptive and consistent with the GDD.

### Asset Prefixes & Examples
| Type | Pattern | Examples |
| --- | --- | --- |
| C# Scripts | `PascalCase.cs` | `SlingshotController.cs`, `EnemyBase.cs`, `ExpManager.cs` |
| ScriptableObjects (Defs) | `<Category>_<Name>.asset` | `Char_Circle.asset`, `Wpn_Blade.asset`, `Enemy_Triangle.asset`, `Upg_DashDistance.asset` |
| Prefabs | `PF_<Name>.prefab` | `PF_Player.prefab`, `PF_Enemy_Pentagon.prefab`, `PF_ExpGem.prefab`, `PF_UpgradeCard.prefab` |
| Sprites | `SPR_<Name>.png` | `SPR_Circle.png`, `SPR_Triangle.png`, `SPR_Heart.png` |
| Audio (Music / SFX) | `BGM_<Phase>.ogg` / `SFX_<Action>.wav` | `BGM_BossFight.ogg`, `SFX_Slash.wav`, `SFX_Woosh.wav`, `SFX_ExpPickup.wav` |
| Scenes | `<Name>.unity` | `MainMenu.unity`, `Gameplay.unity`, `Tutorial.unity` |

---

## 3. Coding & Architecture Rules
- **Namespace:** Wrap project scripts under `ShapeNSlash.<Module>` (e.g., `ShapeNSlash.Core`, `ShapeNSlash.Player`, `ShapeNSlash.Enemies`, `ShapeNSlash.Progression`, `ShapeNSlash.UI`).
- **Config over Hardcoding:** Put tunable stats (HP, speed, damage, dash distance, spawn intervals) in `ScriptableObject` assets under `Assets/_Project/Data/` rather than hardcoding magic numbers in scripts.
- **Pooling:** Spawned enemies, projectiles, and EXP gems must go through `ObjectPool` rather than repeated `Instantiate`/`Destroy` calls during a run.
