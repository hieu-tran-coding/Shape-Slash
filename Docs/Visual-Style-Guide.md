# Shape’n’Slash — Visual Style Guide

> **Direction:** Flat indie arcade vector art (inspired by `MenuTheme.cs` & `HeroIllustrationGraphic.cs`) set on a **clean white 1:4 graph-paper arena** for crisp readability.

---

## 1. Arena Background
- **Base:** Pure white (`#FFFFFF`)
- **Minor grid lines:** `#E3E8F2` (1 cell = `2` world units)
- **Major grid lines (every 4 cells):** `#C9D6E8`
- **Major intersection dots:** Subtle blue-slate (`#739ECC` at ~48% alpha)

---

## 2. Core Shape Rules (`GeometricSpriteFactory`)
Every gameplay shape (Player, Dummies, Enemies, Boss, EXP Gems) shares the same flat-vector recipe:
1. **Crisp dark ink contour:** `#0B1328` (`InkColor`), ~4.6–4.8% of sprite width.
2. **Two-tone cel shading:** Base fill on the upper-left lit side, darker shaded facet/crescent on the lower-right (~28% toward `#0B1328`).
3. **Specular highlight:** Glossy pale oval + companion dot on circles; crisp upper-left bevel rim on polygons.
4. **Hard offset drop shadow:** Subtle navy-ink shadow (`#0B1328` at 18% alpha) offset down-right beneath the shape.
5. **Resolution & filtering:** `512×512` procedural textures with mipmaps, `FilterMode.Trilinear`, `anisoLevel = 4` (with `4x MSAA` in `UniversalRP.asset`).

---

## 3. Eyes Rule (Locked)
- **Player & Decagon Boss ONLY** display expressive dark-ink eyes with white sclera, focused pupils, tiny glints, and fierce slanted V-brows.
- **Regular enemies & dummies** keep their bodies clean so the centered **TMP SDF HP number** stays instantly readable.

---

## 4. Color Palette (`MenuTheme` Tokens)
| Entity / Element | Color | Hex |
| --- | --- | --- |
| Ink Outline & Borders | NavyBg | `#0B1328` |
| Player — Circle • Blade | Aqua | `#1EE8F5` |
| Player — Triangle • Spear | Vibrant Teal | `#0FC29E` |
| Player — Square • Hammer | Purple | `#9B51FF` |
| Enemy — 1 HP Circle | Orange | `#FF7A1A` |
| Enemy — 2 HP Circle | OrangeBright | `#FFA63B` |
| Enemy — 3 HP Triangle | Coral | `#F54254` |
| Enemy — 4 HP Square | CoralDeep | `#BC2236` |
| Enemy — 5 HP Pentagon | Purple | `#9B51FF` |
| Enemy — 6 HP Hexagon | AquaDeep | `#089DB8` |
| Boss — Decagon (P1 / P2) | Navy / Crimson | `#2E3347` / `#BF1F38` |
| EXP Gem | Emerald | `#24C76B` |
| Impact Sparks | Yellow / Orange | `#FFC714` / `#FF7A1A` |

---

## 5. Combat VFX (`CombatVfxSpawner`, `BladeSlashWeapon`, `SlingshotController`)
- **Dash Wake Trail:** Tapered `TrailRenderer` ribbon emitting only while actively dashing.
- **Crescent Slash:** 3-layer tapered world-space arc — dark ink silhouette (`#0B1328`), character-colored body, and pure white razor leading edge.
- **Aim Indicator:** Tapered cyan → orange line with a crisp V-arrowhead tip.
- **Hit Sparks:** Burst of 5 crisp 4-point yellow/orange stars radiating along the hit direction.
- **Death Shards:** 5 small spinning polygon/circle fragments flying outward and fading out (12 for Boss).

---

## 6. In-Game UI Framing
- **HUD (`HudController`) & Boss Bar (`RunEndUI`):** Dark `#0B1328` ink borders + hard offset drop shadows over white grid.
- **Modals (`LevelUpUI`, `PauseMenuController`, `RunEndUI`):** Dark navy arcade cards (`#101A36`) with `#1EE8F5` (Common/Primary) or `#FF7A1A` (Rare Trade-Off) borders, hard offset shadows, and crisp **TMP SDF** text.
