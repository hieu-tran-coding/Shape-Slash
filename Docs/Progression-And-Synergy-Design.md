# Shape’n’Slash — Progression, Synergy & Run Pacing Design

> **Status:** Design Spec (Approved via Design Interview — *no code changes applied yet*)  
> **Goal:** Make every run and every character feel mechanically distinct, deeply replayable, and exciting from minute 0 to the Decagon Boss.

---

## 1. Core Design Philosophy: Two Orthogonal Axes

Instead of a single flat pool of `+stat` cards, progression splits into **two distinct systems** that multiply each other:

| Axis | Controls | Unlocked Via |
| --- | --- | --- |
| **Axis 1 — Fighting Style (Weapon Branches)** | **HOW** you move, aim, and slash (changes player interaction) | Character base passive + **Lv 3 Branch A/B** + **Lv 7 Evolution** + normal style cards |
| **Axis 2 — Elemental Slots (1 → 2 → 3)** | **WHAT** happens on hit (burn, slow, chain, reactions) | Dedicated slots unlocked at **Lv 2**, **Act 1 Mini-Boss / Lv 5**, **Act 2 Mini-Boss / Lv 9** |

**Why this works:**
- Players never get drowned in random stat noise—every milestone gives an unmistakable, exciting shift.
- Mixing **4 Fighting Styles × 2 Branches × 10 Elemental Builds (Mono / Pair / Hybrid / Triple)** creates **dozens of genuinely distinct playstyles**.

---

## 2. Axis 1: Playable Shapes & Fighting Style Branching

Each shape starts with a **distinct passive & dash/attack identity from minute 0**, then picks **Branch A or B at Lv 3** and an **Evolution/Capstone at Lv 7**. Normal level-ups offer cards that reinforce the chosen style (plus Rare trade-off cards).

### 1. Circle • Blade *(Starter)*
- **Base Identity:** Balanced dash + forward slash arc; chaining hits builds quick **multi-slash combo tempo**.
- **Lv 3 Branch A — Auto-Whirlwind:** Periodically swings automatically around the Circle while moving/idle (lower damage per hit, high coverage and element application rate).
  - *Lv 7 Evolution:* **Tempest Ring** — twin counter-rotating blades; dashes trigger a high-speed spin burst.
- **Lv 3 Branch B — Wave-Projectile Slash:** Every dash slash launches a crisp crescent **energy wave** forward along the aim line.
  - *Lv 7 Evolution:* **Twin Crescent** — fires 3 fanned waves on full-pull dashes; waves pierce enemies.

### 2. Triangle • Spear
- **Base Identity:** Long piercing dash-through (`pierces line of enemies`), narrow forward strike, **crit trail** on precision hits.
- **Lv 3 Branch A — Precision Lunge (Tip-Crit):** Sweet-spot tip at the far end of the spear deals **heavy crit damage**.
  - *Lv 7 Evolution:* **Rail Pierce** — tip crits trigger instant partial dash refund / burst speed & massive knockback.
- **Lv 3 Branch B — Sweeping Halberd:** Transforms the narrow lunge into a **wide sweeping arc** that shoves enemies back into clusters.
  - *Lv 7 Evolution:* **Cyclone Sweep** — sweeps in two consecutive waves and pulls distant stragglers toward the center.

### 3. Square • Hammer
- **Base Identity:** Heavy hull (`4 HP`), shorter high-impact dash, **360° shockwave slam** + **retaliation/armor** feel.
- **Lv 3 Branch A — Aegis Shield:** Generates a rechargeable **absorb shield**; taking a hit (or dashing into projectiles) charges and releases a **counter-shockwave**.
  - *Lv 7 Evolution:* **Fortress Burst** — shield absorbs up to 2 hits; shattering triggers a huge screen-wide knockback wave with guaranteed elemental proc.
- **Lv 3 Branch B — Seismic Slam:** Dash landings trigger **cracking ground shockwaves** that stun/stagger and deal heavy AoE damage.
  - *Lv 7 Evolution:* **Aftershock** — every slam spawns 2 delayed secondary tremors (synergizes wildly with elemental reactions).

### 4. Diamond (Rhombus) • Katana *(Planned 4th Class)*
- **Base Identity — Iaijutsu Sheathe Mechanic:** Standing still / not attacking for a short charge time (`~1.2s` baseline) **sheathes the blade** with a visible glint ring. The next dash-slash unleashes a **high-crit draw strike**!
  - *Reinforcing Style Cards:* Lower sheathe charge time, widen draw arc, add bonus crit damage, or grant brief slow-mo focus while charging.
- **Lv 3 Branch A — Quick-Draw Crit:** Dramatically cuts sheathe time and stacks massive **single-target crit multiplier**.
  - *Lv 7 Evolution:* **Flash Step** — killing an enemy with a sheathed draw immediately re-sheathes the blade!
- **Lv 3 Branch B — Dimension Cleave:** Sheathed strikes release a **massive delayed slash line** across the entire dash path that cuts all enemies simultaneously after a crisp beat.
  - *Lv 7 Evolution:* **Thousand Cuts** — cleaved enemies suffer 3 rapid follow-up micro-slashes (amazing for triggering stacked elemental reactions).

---

## 3. Axis 2: The 3-Slot Elemental System

Players start with **0 active elements** until **Lv 2**, then progressively unlock **3 dedicated Elemental Slots** shown **directly under the EXP bar on the HUD** so their build is always visible.

### Slot Unlock Milestones
| Slot | Unlock Point | Design Purpose |
| --- | --- | --- |
| **Slot 1** | **Level 2** *(guaranteed)* | Teaches the player one element clearly. |
| **Slot 2** | **Act 1 Mini-Boss** *(or Level 5 fallback)* | Unlocks **pair reactions** (A+B) OR **double-stack mastery** (A+A). |
| **Slot 3** | **Act 2 Mini-Boss** *(or Level 9 fallback)* | Late-run power spike: **Triple Combo** (A+B+C), **2+1 Hybrid** (A+A+B), or **Mono Mastery** (A+A+A). |

### Core 3 Elements (MVP Roster)
| Element | Color Token | Base On-Hit Effect (`1×`) |
| --- | --- | --- |
| **Fire** | `MenuTheme.Orange` (`#FF7A1A`) | Applies **Burn** DoT; burning enemies burst weakly on death. |
| **Frost** | `MenuTheme.Aqua` (`#1EE8F5`) | Applies **Chill** (slows movement/fire rate); hits on frozen targets deal bonus shatter. |
| **Volt** | `MenuTheme.SparkYellow` (`#FFE047`) | **Chain Lightning** jumps to nearby enemies with crisp arc VFX. |

### Mono-Stacking vs. Mixing Reactions

#### A. Mono-Element Stacking (Same Element in 2 or 3 Slots)
- **`2× Fire` (Inferno):** Double burn DPS + larger death explosions that spread Burn.
- **`3× Fire` (Solar Core):** Every 3rd hit triggers a massive fiery supernova; huge burn ticks & chain-explosions.
- **`2× Frost` (Permafrost):** Deep freeze immobilizes enemies briefly; shattered foes spawn frost shards.
- **`3× Frost` (Absolute Zero):** Enemies shatter for AoE true damage & slow projectiles nearby.
- **`2× Volt` (Arc Storm):** Lightning jumps to 2× targets with stronger crit spark chance.
- **`3× Volt` (Overdrive):** Continuous lightning web between enemies; dashes leave crackling static wakes.

#### B. Pair Reactions (2 Different Elements)
- **`Fire + Frost` → Melt / Steam Burst:** High burst damage + brief blinding/slowing steam ring (great against Squares & Hexagons).
- **`Fire + Volt` → Overload:** Explosive knockback blast that interrupts Triangle shooters & launches swarms.
- **`Frost + Volt` → Superconduct:** Armor-shredding AoE pulse that makes all affected enemies take **+50% damage** (ideal boss killer).

#### C. Triple & Hybrid Builds (Slot 3)
- **`Fire + Frost + Volt` (Triple) → Prism Nova:** Hitting an enemy marked by all 3 triggers a dramatic multi-colored prismatic shockwave resetting cooldowns/stacks.
- **`2× A + 1× B` (Hybrid):** Keeps the enhanced `2×` quirk of element **A** while still triggering the **A+B** reaction at amplified strength!

---

## 4. Run Length & Act-Based Pacing (8–10 Minutes)

**Verdict on 10 minutes:** **Yes—8–10 minutes is the ideal length** for an itch.io action roguelike, *as long as* it isn't a flat trickle of enemies. Break the run into **four ~2-minute Acts** so tension rises and releases with clear beats:

| Act | Time Window | Enemy Focus | Key Event / Milestone |
| --- | --- | --- | --- |
| **Act 1 — Warmup** | `0:00 – 2:00` | Circles (`1–2 HP`), light Triangles | **Lv 2:** Slot 1 · **Lv 3:** Style Branch A/B · **`1:45` Mini-Boss #1** (drops Chest + **Slot 2** orb) |
| **Act 2 — Escalation** | `2:00 – 4:30` | Triangles (`3 HP`), Squares (`4 HP`) | **`3:00` Timed Horde Spike** (20s ring of Circles for combo streaks) · **`4:15` Mini-Boss #2** |
| **Act 3 — Chaos** | `4:30 – 7:00` | Pentagons (`5 HP` exploders), Hexagons (`6 HP` regen) | **Lv 7:** Style Evolution · **`5:30` Timed Horde Spike** · **`6:45` Mini-Boss #3** (drops **Slot 3** orb) |
| **Act 4 — Climax** | `7:00 – 9:00` | Full mixed roster, high density | Peak power fantasy testing full 3-slot elemental reactions before the Boss! |
| **Finale** | `9:00` *(or `10:00`)* | **Decagon Boss** (2 phases) | Drops Victory screen + large Upgrade Point reward. |

### 3 Active Loop Mechanics Between Level-Ups
1. **Dash-Kill Combo Counter:** Chaining kills on consecutive dashes builds a visible combo multiplier (`x2`, `x3`, `x5`…) that boosts **EXP gain / crit / score**. Missing a dash or taking a hit decays the streak.
2. **Mini-Boss Chest / Slot Drops:** Mini-bosses (enlarged cel-shaded elite polygons with distinct outlines & HP bars) drop guaranteed **Upgrade Chests** or **Elemental Slot Orbs**—giving players concrete targets to hunt.
3. **Timed Horde Spikes:** Brief 20-second swarm events (e.g., dense ring of `1 HP` Circles closing in) that reward AOE dashes, chain reactions, and huge EXP pickups.

*(Future P2 idea: **Arena Shrines / Beacons** — dash into a spawned geometric zone on the grid for a risk/reward buff.)*

---

## 5. Suggested Implementation Order (When Ready to Code)

1. **System Foundation:** Add `WeaponStyleController` abstraction + `ElementalSystem` (3 elements, `1–3` slots, reaction matrix) + **3 Elemental Slot badges** under the HUD EXP bar.
2. **Milestone Prompts:** Hook **Lv 2** (Slot 1), **Lv 3** (Style Branch A/B), **Lv 7** (Evolution), and Mini-Boss **Slot 2 / Slot 3** orbs into `UpgradeManager` + `LevelUpUI`.
3. **First 3 Character Branches:** Implement A/B branches + Evolutions for **Circle • Blade**, **Triangle • Spear**, and **Square • Hammer**.
4. **Act-Based Wave Director & Events:** Upgrade `WaveSpawner` with the 4 Acts, Mini-Boss spawns, Timed Horde Spikes, and the **Dash-Kill Combo Counter**.
5. **4th Class — Diamond • Katana:** Add the Iaijutsu sheathe/idle-charge mechanic and its A/B branches + evolutions.
