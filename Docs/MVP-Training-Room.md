# Shape’n’Slash — First MVP: Training Room (`Tutorial.unity`)

> **Concept:** A focused, reusable "shooting range" sandbox where the player can immediately test and learn core movement, aiming, and slashing against punching-bag target dummies.  
> **Reuse:** This exact scene and its prefabs will serve as the **Tutorial / Onboarding** scene in the final game (GDD §5.2).

---

## 1. Goal of This MVP
Validate that the core **1-input slingshot dash + slash** mechanic feels smooth, responsive, and fun *before* adding wave spawners, timers, upgrade menus, or audio.

---

## 2. What Is Included
- **Scene (`Assets/_Project/Scenes/Tutorial.unity`):**
  - Smooth 2D orthographic camera centered on the player.
  - Infinite tiling 2D geometric grid background for clear spatial and speed feedback.
- **Player (`PF_Player` — Circle Starter):**
  - **Drag-and-Release Slingshot:** Click and drag anywhere to aim (with a small deadzone to ignore accidental clicks and a clamped max pull radius). Releasing dashes the player forward with fast burst + smooth deceleration.
  - **Aim Indicator:** Live `LineRenderer` / directional indicator showing dash direction and power while dragging.
  - **Auto-Slash Attack:** Triggers a directional blade slash arc on dash/release (~5 unit baseline range).
  - **Dash Invulnerability:** Player ignores contact damage while actively dashing.
- **Punching-Bag Target Dummy (`PF_Enemy_Dummy`):**
  - Simple geometric shape displaying its current **HP** in the center.
  - Reacts to hits (hit-flash, knockback/shake) and automatically resets/respawns when defeated so the player can practice endlessly.

---

## 3. Intentionally Deferred (Later Phases)
- Enemy wave spawner & 10-minute survival timer
- Full 6-shape enemy roster AI & Final Boss
- EXP drops, level-up pause, and 3-card upgrade UI
- Multiple playable characters, meta-progression saves, menus, and 8-bit music/SFX

---

## 4. Done Criteria (Playtest Check)
- [x] Dragging and releasing the mouse consistently dashes in the aimed direction with smooth camera tracking.
- [x] Slashes reliably hit the dummy with clear visual feedback (arc + hit flash + HP decrement).
- [x] Dummy resets cleanly after reaching `0 HP`, with **0 console errors** in Play Mode.
