# Shape’n’Slash — Implementation Plan

> **Source GDD:** [Nhom14-Proposal.docx](./Nhom14-Proposal.docx) (v0.1)  
> **Target Engine:** Unity 2D (URP 2D) | **Target Platform:** PC Windows & Web (itch.io) | **Mode:** Offline Single-Player

---

## 1. Guiding Technical Principles

To keep the codebase clean, testable, and aligned with the GDD:

1. **Data-Driven Configuration (GDD §12.3):** Store tunable parameters (player HP, dash distance, weapon range/damage, EXP curve, enemy stats, wave timings, upgrade values) in `ScriptableObject` assets so gameplay balance can be adjusted without touching code.
2. **Decoupled Game Loop & State Machine (GDD §3.5):** Manage `MainMenu → Tutorial/Playing → LevelUpPause / PauseMenu → Victory / GameOver` through a central `GameManager` / state machine that cleanly freezes simulation (`Time.timeScale = 0` or simulation pause) during level-ups and pauses.
3. **Object Pooling for Performance (GDD §12.4):** Pool frequently spawned objects (enemies, projectiles, EXP pickups, floating damage/VFX) to maintain the **60 FPS** target at `1920×1080` and `1280×720`.
4. **Externalized Text (GDD §9.8):** Keep all UI strings in a localization-ready table/dictionary (English for MVP, structured for Vietnamese later).

---

## 2. Recommended `Assets/` Folder Structure

```text
Assets/
├── _Project/
│   ├── Art/              # Geometric sprites, materials, shaders, VFX
│   ├── Audio/            # 8-bit music tracks & SFX (slash, woosh, exp)
│   ├── Data/             # ScriptableObjects (Characters, Weapons, Enemies, Upgrades, Waves)
│   ├── Localization/     # String tables (EN, future VI)
│   ├── Prefabs/          # Player, Enemies, Projectiles, EXP, Boss, UI prefabs
│   ├── Scenes/           # MainMenu.unity, Gameplay.unity, Tutorial.unity
│   ├── Scripts/
│   │   ├── Core/         # GameManager, StateMachine, ObjectPool, SaveSystem
│   │   ├── Player/       # SlingshotController, PlayerHealth, Weapons
│   │   ├── Enemies/      # EnemyBase, AI behaviors, WaveSpawner, Boss
│   │   ├── Progression/  # ExpManager, UpgradeSystem, MetaProgression
│   │   └── UI/           # HUD, LevelUpScreen, PauseMenu, Settings, Accessibility
│   └── UI/               # UI Toolkit / Canvas assets, fonts
├── Scenes/               # (Clean or move scenes into _Project/Scenes)
└── Settings/             # Existing URP 2D & Input System assets
```

---

## 3. Phased Implementation Roadmap

### Phase 0 — Foundation & Baseline Setup
*Goal: Establish a clean project skeleton and version control baseline.*
- [x] Create initial git commit with the cleaned workspace.
- [x] Set up `Assets/_Project/` folder hierarchy and naming conventions ([Project-Structure.md](./Project-Structure.md)).
- [ ] Configure `InputSystem_Actions.inputactions` for mouse drag-and-drop (press, drag vector, release) and `Esc` pause.
- [x] Create `Tutorial.unity` (our first Training Room MVP, also reused as the final game's tutorial scene) with a 2D orthographic camera smoothly tracking the player at screen center (GDD §8.4, §9.4).
- [x] Add an infinite/tiling 2D geometric grid background to give clear motion feedback in all 4 directions (GDD §4.2, §6.1).

---

### Phase 1 — Core Mechanic Prototype (Training Room MVP)
*Goal: Build a reusable Training Room / Shooting Range (`Tutorial.unity`) to validate and polish the USP—mouse drag-and-drop movement combined with attacking (GDD §1.8, §2.3, §4.2, §5.2).*
- [x] **Slingshot Movement (`MEC-01`):**
  - Click-and-drag with deadzone & max pull clamp; release dashes the player forward (baseline: ~5 units dash distance) with smooth deceleration.
  - Visual aim/trajectory indicator while dragging; dash invulnerability while actively dashing.
- [x] **Basic Weapon & Combat Feel:**
  - Auto-slash arc triggered with the dash (~5 unit swing range baseline) with crisp slash trail feedback.
  - Punchy hit feedback: enemy hit-flash, knockback/squash-stretch, and optional light hitstop.
- [x] **Punching-Bag Target Dummy (`MEC-05`):**
  - Stationary/respawning geometric dummy with center HP number display (GDD §9.1) that reacts to hits and resets when defeated.
- [x] **Prototype Playtest Gate:** Verify that a player can intuitively aim, dash, and slash the dummy using only the mouse, and that movement/combat feel responsive and fun.

---

### Phase 2 — Core Roguelike Loop (EXP, Level-Up & Upgrades)
*Goal: Complete the moment-to-moment survival loop (GDD §3.2, §4.3, §4.4, §4.7, §4.8).*
- [x] **EXP & Leveling (`MEC-03`, `MEC-07`):**
  - Enemies drop green EXP pickups on death.
  - Player collects EXP; threshold scales per level (baseline: 100 units, +10% per level).
- [x] **Upgrade Selection (`MEC-02`, `MEC-08`):**
  - Reaching full EXP pauses the game and opens the Upgrade Selection UI (player must pick an upgrade to resume).
  - Implement a modular `UpgradeDefinition` system supporting stat boosts, weapon modifiers, healing (GDD §4.6), and trade-off upgrades (stronger buffs with stat downsides).
- [x] **Core HUD (GDD §9.1):**
  - Top-left: Hearts (HP) + EXP bar underneath.
  - Top-right: Run survival timer.

---

### Phase 3 — Full Enemy Roster, Wave Director & Boss Fight
*Goal: Build a complete 10–15 minute playable run (GDD §3.1, §3.4, §4.5).*
- [x] **6 Geometric Enemy Types (Sides = HP):**
  - `1 HP` **Circle:** Fast, spawns in groups of 4.
  - `2 HP` **Circle:** Medium speed, spawns in pairs.
  - `3 HP` **Triangle:** Ranged attacker (keeps distance and fires projectiles).
  - `4 HP` **Square:** Medium speed bruiser.
  - `5 HP` **Pentagon:** Explodes on death (area hazard/damage).
  - `6 HP` **Hexagon:** Slow, regenerates HP if not damaged continuously.
- [x] **Wave & Spawn Director:**
  - Spawn enemies off-screen from all 4 sides with escalating spawn rate and enemy tier mix over time.
- [x] **Final Boss & Run Resolution:**
  - Spawn the Boss when the run timer reaches the target duration (10 min MVP, plus fast debug timer option).
  - Implement Victory state (boss defeated → run summary) and Game Over state (0 HP → retry/reset run).

---

### Phase 4 — Characters, Tutorial & Meta-Progression
*Goal: Add replayability and onboarding (GDD §3.3, §5.1–5.3, §7.1).*
- [x] **Multiple Playable Shapes:**
  - Create distinct `CharacterDefinition` assets/roster (Circle • Blade, Triangle • Spear, Square • Hammer) with different HP, dash profiles, and slash arcs.
- [x] **Meta-Progression & Local Save (`MEC-07`, §4.10, §5.1):**
  - Persist local save data (JSON in `Application.persistentDataPath`) for unlocked characters, permanent meta-upgrades (EXP gain boost, extra rerolls), best time, and boss wins.
- [x] **Onboarding Tutorial (GDD §5.2):**
  - Reusable Training Room (`Tutorial.unity`) accessible straight from the Main Menu.
- [x] **Full Menu Flow (GDD §9.2):**
  - Main Menu (navy/cyan arcade theme: `PLAY` → shape carousel, `TRAINING ROOM`, `UPGRADES`, `SETTINGS` incl. confirmed `RESET SAVE`, `CREDITS`, `QUIT`) + shared `Esc` Pause Menu on `Gameplay` and `Tutorial` (`RESUME`, `SETTINGS`, `RESTART`, `MAIN MENU`) and arcade-styled Victory / Game Over overlay (`RETRY`, `MAIN MENU`, points earned). Gameplay scenes keep the white grid background.

---

### Phase 5 — Polish, Audio, Accessibility & Release
*Goal: Vertical slice / release-ready quality for Windows & itch.io (GDD §8, §9.7, §10, §12.4, §16).*
- [ ] **Audio Integration (GDD §10):**
  - Dynamic 8-bit music transitions: `Menu → Early → Mid → Late → Boss Fight → End`.
  - Core SFX: `slash`, `woosh` (dash), `exp pickup`, hit/explosion/level-up cues + volume sliders.
- [ ] **Accessibility & Settings (GDD §9.4, §9.7):**
  - Camera shake toggle (off by default).
  - UI text size scaling & high-contrast visual indicators.
- [ ] **Performance & QA Pass (GDD §12.4, §15):**
  - Profile heavy late-game waves to ensure 60 FPS at `1920×1080` and readability at `1280×720`.
  - Verify all core test cases (slingshot edge cases, level-up pause freeze, save/load integrity).
- [ ] **Build & Release:**
  - Package PC Windows build and WebGL build for **itch.io**.

---

## 4. Locked Design Decisions

The following decisions were finalized to guide implementation:

1. **Slingshot + Attack Timing:** Pure 1-input drag-and-release — releasing the mouse dashes the player and automatically triggers the weapon attack during/at the end of the dash.
2. **Dash Collision & Invulnerability:** The player is invulnerable to contact damage while actively dashing (takes contact damage only when not dashing or after the dash ends, with standard brief post-hit i-frames).
3. **MVP Character Scope:** Start with **1 starter character** (Circle + Blade slash) through Phases 1–3, then expand with **2 additional shapes/weapons** (e.g., Triangle/Spear, Square/Hammer) in Phase 4.
4. **Stat Scaling & Caps:** GDD §4.4 numbers (`Dmg: 1`, `Dash: 5`, `Swing range: 5`) serve as starting baselines; use **soft diminishing returns** rather than a strict hard damage cap of 10 so late-game waves and Boss fights scale smoothly.
5. **Run Duration & Final Boss:** **10-minute run** for MVP (with a fast debug timer option for testing), culminating in a **Giant Multi-Phase Polygon Boss** (e.g., Octagon/Decagon that dashes, fires projectiles, and spawns minions).
6. **Upgrade Cards & Trade-offs:** Present **3 random upgrade cards** per level-up (with optional reroll); common upgrades are pure buffs, while rare/strong upgrades include a stat trade-off.
7. **Tech & UI Stack:** Use **Unity UGUI (Canvas + TextMeshPro)** for HUD and menus, clean **2D geometric sprites + LineRenderers** for shapes/effects, and target both **Windows PC** and **WebGL (itch.io)**.
