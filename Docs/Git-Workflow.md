# Shape’n’Slash — Git Workflow & Team Rules

> **Purpose:** Keep `main` always playable, avoid Unity YAML merge conflicts, and make it easy for both teammates to follow what is currently being built.

---

## 1. Branching Strategy

| Branch | Purpose | Rules |
| --- | --- | --- |
| `main` | Stable, playable baseline | Must always compile with **0 errors** and open cleanly in Unity. Do not push broken or half-finished work directly to `main`. |
| `feat/<topic>` | New feature or phase work | Branch off `main`. Keep branches small and focused (1–2 days max), then merge back to `main` after testing in Play Mode. |
| `fix/<topic>` | Bug fixes | Branch off `main`, fix and verify in Play Mode, then merge back to `main`. |

### Suggested Branch Names by Phase
- `feat/phase0-foundation`
- `feat/slingshot-combat`
- `feat/exp-upgrades`
- `feat/enemies-waves`
- `feat/boss-encounter`
- `feat/characters-meta`
- `feat/audio-polish`

---

## 2. Standard Daily Workflow

1. **Sync before starting work:**
   ```bash
   git checkout main
   git pull origin main
   ```
2. **Create a branch for your task:**
   ```bash
   git checkout -b feat/<your-task>
   ```
3. **Work & test in Unity:**
   - Save scenes and prefabs (`Ctrl + S`) in Unity before switching branches or committing.
   - Confirm **0 console errors** in Unity.
4. **Commit small, working checkpoints:**
   ```bash
   git status
   git add -A
   git commit -m "feat: short description of what works"
   ```
5. **Merge back to `main` when ready:**
   ```bash
   git checkout main
   git pull origin main
   git merge feat/<your-task>
   git push origin main
   ```

---

## 3. Unity-Specific Git Rules (Must Follow)

1. **Always commit `.meta` files together with their assets/folders.**  
   Unity links scripts, prefabs, scenes, and `ScriptableObject` assets using GUIDs inside `.meta` files. Missing `.meta` files will break references for your teammate.
2. **Never edit the same `.unity` scene or `.prefab` on two branches at the same time.**  
   Unity YAML scene/prefab files are very difficult to merge manually.
   - Coordinate who is editing `Gameplay.unity` or shared UI prefabs.
   - Use separate test scenes or `ScriptableObject` data assets when working in parallel.
3. **Never commit generated or local-only folders.**  
   `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `Builds/`, and `.slnx`/`.csproj` files are ignored by `.gitignore`.
4. **Keep large raw source files out of `Assets/`.**  
   Avoid committing heavy `.psd`, raw `.wav`, or build zips into `Assets/`.

---

## 4. Commit Message Convention

Use clear prefixes so both teammates can scan `git log` quickly:

- `chore:` Project setup, folder structure, package/config updates
- `docs:` Updates to `Docs/` (GDD, implementation plan, checklists, workflows)
- `feat:` New gameplay feature or UI screen
- `fix:` Bug fix
- `refactor:` Code cleanup without changing behavior

**Examples:**
- `chore: baseline Unity 2D project and docs`
- `feat: add slingshot drag-and-drop dash movement`
- `fix: prevent enemy contact damage during active dash`
- `docs: update Phase 1 checklist progress`

---

## 5. Tracking Progress Together

- Check [Implementation-Plan.md](./Implementation-Plan.md) for the current phase checklist and locked design decisions.
- When finishing a task or phase, check off the completed `- [x]` items in [Implementation-Plan.md](./Implementation-Plan.md) in the same commit or PR so your teammate always knows what's done and what's next.
