# Shape’n’Slash — Dev Changelog

> A concise, phase-by-phase log of **what changed in the codebase and why**, so any developer can trace how the game was built from the ground up.

---

## Baseline Setup — `main` (`a270ff8`)
**Goal:** Clean Unity 2D URP project skeleton, shared docs, and Git rules.
- **Removed** default Unity Welcome assets (`Assets/Welcome`), `SampleScene.unity`, duplicate `.slnx` files, and an accidental nested `Shape-Slash/` git folder—kept `Assets/Settings/` so URP 2D and Input System stay intact.
- **Added** `Assets/_Project/` folder hierarchy with `.gitkeep` placeholders so Git tracks the structure.
- **Ignored** `.vscode/` in [.gitignore](../.gitignore) to avoid committing local IDE settings.
- **Docs added:** [Implementation-Plan.md](./Implementation-Plan.md), [Git-Workflow.md](./Git-Workflow.md), [Project-Structure.md](./Project-Structure.md).

---

## Phase 0 & 1 — Training Room MVP (`f7354f1`, `35e0163` → `main` `ae4f62d`)
**Goal:** Validate the core 1-input drag-and-release slingshot dash + auto-slash feel in a reusable `Tutorial.unity` sandbox ([MVP-Training-Room.md](./MVP-Training-Room.md)).

### Core (`Assets/_Project/Scripts/Core/`)
| File | What & Why |
| --- | --- |
| `SlingshotConfig.cs` | `ScriptableObject` holding tunable drag deadzone, max pull, dash distance (`1.5–5` units), duration, ease curve, and grace i-frames (GDD §12.3). |
| `WeaponConfig.cs` | `ScriptableObject` holding slash damage, range, cone angle, knockback, hitstop, and VFX duration. |
| `GeometricSpriteFactory.cs` | Runtime generator/cache for anti-aliased circles, polygons, and grid tile sprites—no external art assets required to prototype. |
| `CameraFollow2D.cs` | Smooth `SmoothDamp` camera follow centered on the player, plus optional screen shake (off by default per GDD §9.4). |
| `InfiniteGridBackground.cs` | Tiled `SpriteRenderer` snapped to camera grid increments for an infinite white graph-paper background. |
| `HitstopHelper.cs` | Brief `Time.timeScale` freeze-frame pulse on melee impact for tactile hit feel. |
| `TrainingRoomBootstrap.cs` | Auto-spawns Camera, Grid, Player, and 4 polygon dummies (`3–6 HP`) in Play Mode when `Tutorial.unity` has none placed yet. |

### Player (`Assets/_Project/Scripts/Player/`)
| File | What & Why |
| --- | --- |
| `SlingshotController.cs` | Uses Unity Input System (`Pointer.current`) for drag-and-release dashing, live `LineRenderer` aim preview, squash-and-stretch, and dash invulnerability (`IsInvulnerableFromDash`). |
| `BladeSlashWeapon.cs` | Subscribes to `OnDashStarted`, draws a fading slash arc VFX in the dash direction, and sweeps hits along the dash (`FixedUpdate`). |
| `PlayerHealth.cs` | Tracks player HP (3 hearts default), respects dash invulnerability, and grants brief post-hit i-frames. |

### Enemies & Editor (`Assets/_Project/Scripts/Enemies/`, `Editor/`)
| File | What & Why |
| --- | --- |
| `IDamageable.cs` | Minimal `TakeDamage` / `IsAlive` contract decoupling weapons from specific enemy types. |
| `EnemyDummy.cs` | Punching-bag target dummy with centered HP number, hit-flash, knockback + anchor return, and auto-respawn on `0 HP`. |
| `TrainingRoomSceneSetup.cs` | Editor menu `Tools > Shape'n'Slash > Populate Training Room Scene` to bake runtime objects into the scene for Inspector tweaking. |

### Scene
- **`Assets/_Project/Scenes/Tutorial.unity`** — Copied from `URP2DSceneTemplate.unity` to serve as both the MVP sandbox and future game tutorial.

### Key Fixes & Decisions During Phase 1
- **Unity 6 obsolete API:** Replaced `Object.GetInstanceID()` with `HashSet<IDamageable>` in `BladeSlashWeapon.cs` to track hit targets per dash cleanly.
- **Slash arc direction bug:** `SlingshotController` rotates `transform` toward the dash direction while `BladeSlashWeapon` also rotated the local-space `LineRenderer` (double rotation). Fixed by switching the slash arc to `useWorldSpace = true` anchored to `transform.position`, and added continuous hit sweeping during `IsDashing`.
- **White background & contrast:** Switched camera + grid to white with light-gray lines, and darkened aim/slash/hit-flash colors so everything reads clearly on white.
- **Invisible dummy HP numbers:** `Assets/TextMesh Pro` essential resources weren't imported, so `TextMeshPro` had no default font. Switched `EnemyDummy` to Unity's built-in `TextMesh` (`LegacyRuntime.ttf`, `sortingOrder = 5`) so HP numbers always render out-of-the-box.

---

## Phase 2 — Core Roguelike Loop (`feat/phase2-progression`)
**Goal:** Add EXP drops, scaling leveling, pause-on-level-up with 3 random upgrade cards (including trade-offs), and the core in-run HUD.

### Progression (`Assets/_Project/Scripts/Progression/`)
| File | What & Why |
| --- | --- |
| `ExpGem.cs` | Green diamond pickup dropped on enemy defeat; smoothly magnetizes toward player within `PickupRadius` and grants EXP on collect. |
| `ExpManager.cs` | Tracks `CurrentLevel`, `CurrentExp`, and `+10%` scaling `ExpToNextLevel` (baseline `100`). Fires `OnExpChanged` and `OnLevelUp`. |
| `UpgradeDefinition.cs` | `ScriptableObject` defining `Common` pure buffs and `Rare` trade-off upgrades via a list of `StatModifier` entries. |
| `UpgradeManager.cs` | Pauses simulation (`Time.timeScale = 0f`) on level-up, rolls 3 unique cards, supports rerolls (`2` starting), queues multi-levels, and applies modifiers to cloned runtime configs. Includes a 9-card default runtime pool. |

### UI (`Assets/_Project/Scripts/UI/`)
| File | What & Why |
| --- | --- |
| `HudController.cs` | Builds a UGUI overlay (`LegacyRuntime.ttf`, `InputSystemUIInputModule`) with top-left red hearts + green EXP bar (`LV X cur/next EXP`) and top-right survival timer (`MM:SS`). |
| `LevelUpUI.cs` | White-theme pause overlay showing 3 clickable upgrade cards (blue border for `Common`, orange border for `Rare Trade-Off`) and a `REROLL` button. |

### Modified Existing Scripts
- **`SlingshotController.cs` / `BladeSlashWeapon.cs`:** Exposed `RuntimeConfig` and cloned `ScriptableObject` configs in `Awake()` so upgrades never mutate assets on disk. Added input guards so clicking level-up cards never triggers a slingshot dash.
- **`PlayerHealth.cs`:** Added `AddMaxHp(delta, healAdded)` (clamped to `>= 1`) for `MaxHp` buff and trade-off upgrades.
- **`EnemyDummy.cs`:** Added `expDropValue` (`40` default) to spawn green `ExpGem` pickups on defeat.
- **`TrainingRoomBootstrap.cs`:** Attached `ExpManager` + `UpgradeManager` to `PF_Player` and spawned/bound `HUD_Canvas` + `LevelUp_Canvas`.

### Rendering Crispness Fix
- **`UniversalRP.asset`:** Enabled **4x MSAA** (`m_MSAA: 4`) to smooth `LineRenderer` aim lines and slash arcs.
- **`GeometricSpriteFactory.cs` / `InfiniteGridBackground.cs` / `ExpGem.cs` / `TrainingRoomBootstrap.cs` / `EnemyDummy.cs`:** Bumped procedural shapes to `512×512` (EXP gems `256×256`), switched grid tile to `256×256`, and enabled mipmaps + `Trilinear` filtering (`anisoLevel = 4`) to remove grid shimmering and pixelated edges.
- **`SlingshotController.cs`:** Set `Rigidbody2D.linearDamping = 14f` and cleared `linearVelocity` when idle so enemy collisions never cause the player to drift endlessly.
- **`LevelUpUI.cs`:** Enabled `childControlWidth`/`childControlHeight` on `CardsContainer` (cards were stuck at default `100×100` instead of `320×350`), added a `VerticalLayoutGroup` + divider + auto-sizing inside each card so text never overlaps or clips.
- **TMP SDF text upgrade:** Imported `Assets/TextMesh Pro` Essential Resources and switched `EnemyDummy.cs` (`TextMeshPro`), `HudController.cs` (`TextMeshProUGUI`), and `LevelUpUI.cs` (`TextMeshProUGUI`) to crisp vector/SDF rendering. Updated `AGENTS.md`.

---

## Menu & Main Integration — `feat/menu` synced with `main` (`d8397d9`)
**Goal:** Merge Phase 2 progression/HUD/level-up changes from `main` into `feat/menu` while preserving menu UI and pause flow cleanly.
- **`SlingshotController.cs`:** Resolved merge conflicts by keeping `RuntimeConfig`, cloned config instances, `linearDamping`, and `CancelDrag()` pause handling alongside precise `IsPointerOverUI(screenPos)` raycast checks; removed duplicate `Time.timeScale <= 0f` check in `HandlePointerInput()`.
- **`HudController.cs`:** Shifted `HUD_Timer` left (`(-150, -19)`) so it sits cleanly beside the top-right pause button without overlap.
- **`LevelUpUI.cs`:** Raised canvas `sortingOrder` to `120` so the level-up overlay renders above `[PauseMenuUI]` (`100`).
- **`PauseMenuController.cs`:** Guarded `PauseGame()` and pause hotkey toggle while `UpgradeManager.IsSelectionOpen` is active.
- **`HitstopHelper.cs`:** Guarded `HitstopRoutine` with `Time.timeScale > 0f` so a finishing hitstop pulse cannot restore `Time.timeScale = 1f` during a level-up pause.
## Phase 3 — Full Enemy Roster, Waves & Boss Fight (`feat/phase3-enemies-boss`)
**Goal:** Deliver a complete 10-minute playable run in `Gameplay.unity` with all 6 GDD enemy shapes, escalating off-screen waves, a multi-phase Decagon Boss, and Victory/Game Over resolution.

### Enemies & Boss (`Assets/_Project/Scripts/Enemies/`)
| File | What & Why |
| --- | --- |
| `EnemyDefinition.cs` | `ScriptableObject` defining all 6 enemy types (`EnemyBehaviorType`) with `CreateDefaultRoster()` so waves work out-of-the-box. |
| `EnemyProjectile.cs` | Trigger projectile fired by Triangles and the Boss; respects player dash invulnerability. |
| `ExplosionHazard.cs` | Telegraphed expanding ring hazard spawned on Pentagon (`5 HP`) death before detonating. |
| `EnemyController.cs` | Implements `IDamageable` for all 6 shapes (`1–6 HP`), center TMP HP label, ranged AI, Hexagon regen, Pentagon death blast, knockback, and EXP drops. |
| `PolygonBoss.cs` | Giant 10-sided Decagon Boss (`60 HP`) with 2 phases alternating radial projectile volleys, telegraphed dash charges, and minion summons. |
| `WaveSpawner.cs` | Escalating off-screen spawner (groups of 4 Circles, pairs of 2 HP Circles, etc.) over a `600s` run (`useFastDebugTimer` = `60s` + `Spawn Boss Now` context menu). |

### Core & UI
| File | What & Why |
| --- | --- |
| `RunEndUI.cs` | Top-center Boss HP bar + white-theme `VICTORY!` / `GAME OVER` overlay showing time survived, level reached, and `RETRY` button. |
| `GameplayBootstrap.cs` | Auto-bootstraps `Gameplay.unity` (leaving `Tutorial.unity` untouched) with player, white grid, `WaveSpawner`, `HudController`, `LevelUpUI`, and `RunEndUI`. |
| `Gameplay.unity` | Dedicated full-run scene copied from `Tutorial.unity`. |

---

## Phase 4 — Characters, Menus & Meta-Progression (`feat/phase4-characters-meta`)
**Goal:** Add the Main Menu, `Esc` Pause Menu, 3 distinct playable shapes, and offline JSON meta-progression saves.

### Data & Progression
| File | What & Why |
| --- | --- |
| `SaveData.cs` / `SaveSystem.cs` | Offline JSON save (`Application.persistentDataPath/shape_n_slash_save.json`) storing upgrade points, best time, boss defeats, unlocked/selected characters, EXP boost level, extra reroll level, and screen shake toggle. |
| `CharacterDefinition.cs` | `ScriptableObject` with `CreateDefaultRoster()` for **Circle • Blade** (unlocked), **Triangle • Spear** (10 pts, long narrow piercing dash), and **Square • Hammer** (15 pts, 4 HP heavy 360° shockwave). |

### UI & Scenes
| File | What & Why |
| --- | --- |
| `MainMenuUI.cs` / `MainMenuBootstrap.cs` / `MainMenu.unity` | White-grid Main Menu with `PLAY`, `TRAINING ROOM`, `CHARACTERS & UPGRADES` (unlock/select shapes + buy EXP/Reroll upgrades), `SETTINGS` (screen shake, reset save), and `QUIT`. |
| `PauseMenuUI.cs` | `Esc`-toggled pause menu during `Gameplay`/`Tutorial` (`RESUME`, `RESTART`, `SCREEN SHAKE`, `MAIN MENU`). Safely ignores `Esc` when Level-Up or Run-End overlays are active. |

### Modified Existing Scripts
- **`GameplayBootstrap.cs` / `TrainingRoomBootstrap.cs`:** Apply selected `CharacterDefinition` (sprite, color, slash color, HP, dash/weapon stats), meta-upgrade bonuses, screen shake setting, and spawn `PauseMenuUI`.
- **`BladeSlashWeapon.cs` / `PlayerHealth.cs` / `UpgradeManager.cs`:** Added `SetSlashColor`, `SetMaxHp`, and `AddBonusRerolls` helpers.
- **`RunEndUI.cs`:** Awards Upgrade Points on run end (`+5` base + `1/30s` + `+20` Boss win), saves best time & boss defeats, and adds a `MAIN MENU` button next to `RETRY`.
- **`ProjectSettings/EditorBuildSettings.asset`:** Added `MainMenu.unity` (index 0), `Gameplay.unity`, and `Tutorial.unity` with valid GUIDs (replaced deleted `SampleScene.unity`).
- **Scene transition bootstrap fix (`MainMenuBootstrap.cs`, `GameplayBootstrap.cs`, `TrainingRoomBootstrap.cs`):** Switched from one-shot `AfterSceneLoad` to `BeforeSceneLoad` + `SceneManager.sceneLoaded` so navigating between `MainMenu`, `Gameplay`, and `Tutorial` always runs the target scene's bootstrapper.
- **`DebugMenuUI.cs`:** Added an Editor/Development-only corner debug menu (`F1` / `` ` `` or bottom-right badge) for adding upgrade points, unlocking all shapes, triggering level-ups, buffing damage, healing, spawning the Boss, triggering Game Over, reloading scenes, and resetting saves. Excluded from release builds via `#if UNITY_EDITOR || DEVELOPMENT_BUILD`.
- **`MainMenuUI.cs`:** Pressing `PLAY` now opens a roundabout/carousel **Character Select** screen (`<` and `>` arrows cycling through Circle, Triangle, Square with side previews, attribute box below displaying HP/DMG/Dash/Range/Arc/Knockback, and `UNLOCK` / `START RUN` button). Separated permanent meta-upgrades into an `UPGRADES` button on the Home screen.

---

## Visual Polish Pass (`feat/visual-polish`)
**Goal:** Bring in-game shapes, VFX, and HUD up to the same arcade flat-vector quality as `MainMenu` while keeping the **white grid background** and placing **eyes on the Player and Boss only** ([Visual-Style-Guide.md](./Visual-Style-Guide.md)).

### Core & VFX
| File | What & Why |
| --- | --- |
| `GeometricSpriteFactory.cs` | Added `GetStyledCircle` / `GetStyledPolygon` (`#0B1328` ink contour, two-tone cel shade, glossy highlight/rim), `GetArcadeEyes`, `GetSpark4Point`, and `GetGridTileMajorMinor` (white 1:4 graph grid with subtle intersection dots). |
| `CombatVfxSpawner.cs` | Reusable spawner for 4-point yellow/orange hit sparks, flying polygon death shards, hard offset drop shadows, and arcade eyes. |
| `InfiniteGridBackground.cs` | Switched to `GetGridTileMajorMinor` snapping cleanly on 4-cell steps for an infinite white 1:4 graph-paper arena. |

### Gameplay Entities & VFX
- **`SlingshotController.cs`:** Added tapered kinetic `TrailRenderer` dash wake and crisp V-arrowhead tip on the aqua→orange aim line.
- **`BladeSlashWeapon.cs`:** Upgraded slash VFX to a 3-layer tapered crescent (dark ink silhouette, character-color body, white razor leading edge) and spawns 4-point hit sparks on contact.
- **`CharacterDefinition.cs` / `EnemyDefinition.cs`:** Aligned all character and enemy colors directly to `MenuTheme` tokens.
- **`GameplayBootstrap.cs` / `TrainingRoomBootstrap.cs`:** Applied styled ink-outlined Player sprites, drop shadows, **Player arcade eyes**, and matching dash trail colors.
- **`EnemyController.cs` / `EnemyDummy.cs` / `ExpGem.cs`:** Applied styled cel-shaded sprites, drop shadows, and death shards (no eyes on regular enemies so center HP numbers stay crystal clear).
- **`PolygonBoss.cs`:** Applied styled Decagon Boss sprites (P1/P2), drop shadow, **Boss arcade eyes** (HP label shifted cleanly underneath), and 12-shard death burst.

### UI Consistency
- **`HudController.cs`:** Wrapped hearts and EXP bar in `#0B1328` ink-bordered frames with offset shadow.
- **`LevelUpUI.cs`:** Restyled cards to match `MenuTheme` dark navy chamfered arcade aesthetic (`#101A36` fill, `#1EE8F5` Common / `#FF7A1A` Rare Trade-Off borders, hard offset drop shadow, orange `REROLL` button).
- **`RunEndUI.cs`:** Added `#0B1328` ink border + offset shadow + `MenuTheme.Coral` fill to the top-center Boss HP bar (preserving existing chamfered end-screen modal).

---

## Menu & Main Integration — `feat/menu` merged with `main` (`da63ef6`)
**Goal:** Combine Phase 3/4 gameplay (enemies, boss, characters, save, Gameplay scene) with the `feat/menu` arcade UI without duplicate menus, pause systems or event systems.

### Kept from `feat/menu` (ours)
- `MainMenu.unity` + meta GUID `4a8d91e3...` (build list: `MainMenu` → `Gameplay` → `Tutorial`), `GameMenuBootstrap`, `MainMenuController`, `PauseMenuController`, `SharedModals`, `MenuTheme`, vector art, credits, volume/fullscreen/VSync settings and exit confirmation.

### Removed (redundant incoming UI)
- `MainMenuUI.cs`, `MainMenuBootstrap.cs`, `PauseMenuUI.cs` (+ `.meta`): replaced by the arcade equivalents. `DebugMenuUI` has no dependency on them.

### Changes
| File | What & Why |
| --- | --- |
| `MetaProgressionModals.cs` (new) | `CharacterSelectModalView` (carousel with `<`/`>` arrows, side previews, vector shape, stats from `CharacterDefinition`, `START RUN` / `UNLOCK` by point cost), `UpgradesModalView` (EXP Boost / Extra Rerolls, original costs/caps), `ConfirmModalView`, `ShapePreviewGraphic`. |
| `MainMenuController.cs` | Home now shows save-backed **Upgrade Points / Best Time / Boss Wins**; added `TRAINING ROOM` (`Tutorial`) and `UPGRADES`; `PLAY` opens the carousel which loads `Gameplay`; Reset Save requires confirmation; refreshes on `SaveSystem.OnSaveChanged`; Left/Right/A/D cycle shapes. |
| `SharedModals.cs` | `SettingsModalView` gets an optional `SAVE DATA` row (Main Menu only) wired to the reset confirmation. |
| `GameSettings.cs` / `SaveSystem.cs` | Screen shake now lives only in `SaveData.enableScreenShake` (no PlayerPrefs duplicate). Added `SaveSystem.OnSaveChanged` + static reset for Domain Reload off. JSON schema unchanged. |
| `GameMenuBootstrap.cs` | Mounts the single `PauseMenuController` on both `Tutorial` and `Gameplay`. |
| `PauseMenuController.cs` | Never opens over Level-Up / Run-End, yields if either opens while paused, scene-aware subtitle. |
| `RunEndUI.cs` | Arcade-styled end overlay (TMP): time, level, **points earned**, total points, best time (+ new-best), `RETRY` (active scene) / `MAIN MENU`; exposes `IsRunEnded`; freezes via `HitstopHelper.IsGamePaused`. Boss HP bar and reward formula unchanged. |
| `GameplayBootstrap.cs` / `TrainingRoomBootstrap.cs` | Keep character/meta-upgrade/boss/wave setup; removed `PauseMenuUI` spawn; scene hook uses `SubsystemRegistration` reset + `AfterSceneLoad` init + `sceneLoaded` (Domain Reload off safe). |
| `MenuTheme.cs` | Added `CreateTmp` (auto-shrink TMP label) for new arcade screens. |
| `DebugMenuUI.cs` | Toggle badge moved to right-edge mid-height so it never overlaps the menu footer / HUD. |
| `ProjectSettings/EditorBuildSettings.asset` | `MainMenu` (ours), `Gameplay`, `Tutorial` GUIDs verified. |

### Stable UI object names (tests)
`MainMenu`: `PlayButton`, `TrainingRoomButton`, `UpgradesButton`, `SettingsButton`, `CreditsButton`, `QuitButton`, `StatPoints/StatBestTime/StatBossWins` (child `Value`), modals `CharacterSelectModal` (`CarouselPrevButton`, `CarouselNextButton`, `CurrentShape`, `PrevShape`, `NextShape`, `CharacterName`, `StartRunButton`, `UnlockButton`, `CharacterSelectBackButton`), `UpgradesModal` (`ExpBoostRow`, `ExpBoostBuyButton`, `ExtraRerollsRow`, `RerollBuyButton`, `UpgradesBackButton`), `SettingsModal` (`ResetSaveButton`), `ResetSaveConfirmModal` (`ResetSaveCancelButton`, `ResetSaveConfirmButton`). Pause: `[PauseMenuUI]` → `HudPauseButton`, `PauseModal` (`ResumeButton`, `SettingsButton`, `RestartButton`, `MainMenuButton`). End: `RunEndOverlay` (`RunEndTitle`, `PointsEarnedRow`, `TotalPointsRow`, `RetryButton`, `MainMenuButton`).
- **HUD & Settings polish:** Enabled `childControlWidth`/`childControlHeight` on `HudController` hearts row (fixes HP overlapping EXP bar) and widened `SettingsModal` `ResetDefaultsButton` (`236f` → `288f`).
