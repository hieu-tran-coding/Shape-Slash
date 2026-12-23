# Shape’n’Slash — AI Workspace Instructions

This is a **Unity 6 (`6000.6.7f1`) 2D URP** roguelike hack’n’slash project (offline single-player, PC Windows + WebGL itch.io).

## 1. Source-of-Truth Docs (Read Before Making Changes)
All plans, conventions, and progress live in `Docs/`:
- `Docs/Nhom14-Proposal.docx` — Original GDD (note: some template sections contain leftover *Lantern Keepers* examples).
- `Docs/Implementation-Plan.md` — Phased roadmap, checklists, and locked design decisions.
- `Docs/Project-Structure.md` — `Assets/_Project/` folder layout, naming prefixes, and namespaces (`ShapeNSlash.<Module>`).
- `Docs/Git-Workflow.md` — Branching rules, Unity `.meta` rules, and commit conventions.
- `Docs/Dev-Changelog.md` — Concise phase-by-phase log of what changed in code and why.
- `Docs/MVP-Training-Room.md` — Spec for the reusable `Tutorial.unity` Training Room.

## 2. Coding & Unity 6 Rules
- **Engine specifics:** Unity `6000.6.7f1`, `com.unity.inputsystem` (`Pointer.current`), URP 2D, `com.unity.ugui`.
  - Use `Rigidbody2D.linearVelocity` / `linearDamping` (not obsolete `velocity` / `drag`).
  - Never use `Object.GetInstanceID()` (obsolete in Unity 6); track hit entities with `HashSet<IDamageable>`.
- **No TMP Essentials imported:** Do **not** assume `TextMeshPro` has a default font asset in this repo—use Unity's built-in `TextMesh` (`LegacyRuntime.ttf`) for world-space labels unless TMP Essentials are imported.
- **Visual theme:** Clean **white** background with subtle light-gray grid lines; ensure all sprites, VFX, aim lines, and hit flashes have strong contrast against white.
- **Architecture:**
  - Keep tunable gameplay stats in `ScriptableObject` configs under `Assets/_Project/Data/` (or `Core/` config classes).
  - Always commit Unity `.meta` files alongside assets/folders; never edit the same `.unity`/`.prefab` simultaneously across branches.
  - Do not remove `Assets/Settings/` (active URP 2D & Input System config).

## 3. End-of-Phase Documentation & Git Workflow
1. **Update `Docs/Dev-Changelog.md`** at the end of every phase or significant code change (keep entries concise: file, what changed, and why).
2. **Check off completed items** in `Docs/Implementation-Plan.md`.
3. **Simple branching:** Keep `main` always playable. Use **1 branch per phase** (e.g., `feat/phase2-progression`), verify **0 Unity compile errors**, commit with `.meta` files, and merge back to `main` once playtested.
4. Suggest creating a new doc in `Docs/` whenever a reusable process or design decision emerges for the teammate.
