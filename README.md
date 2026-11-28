# THE CUBE

A **2.5D action-platformer game** developed in **Unity** and **C#** as part of a Bachelor of Engineering (B.Eng.) thesis at Rzeszów University of Technology.

*The Cube* combines precision side-scrolling platforming (double jump, wall jumping, coyote time) with melee combat, raycast-driven enemy navigation, and a multi-phase boss fight set across three distinct levels.

---

## Gameplay & Level Structure

Although visual assets, dynamic lights, and multi-layered parallax backgrounds are arranged in 3D space (along the depth `X` axis), gameplay physics and movement are constrained to the `Y–Z` plane.

The game consists of **three progressively structured stages**:

1. **Level 1 — Exploration & Platforming:** A long-form side-scroller introducing movement physics, double jumps, wall jumps, environmental hazards, checkpoints, and dynamic cave lighting transitions.
2. **Level 2 — Combat Arena (Wave System):** An enclosed arena managed by `WaveManager` (configurable directly in the Unity Inspector) where the player survives three sequential waves of ground and flying enemies.
3. **Level 3 — Boss Encounter:** A dedicated arena showdown against `Boss_Ground`, testing pattern recognition, vertical mobility, and melee spacing.

---

## Core Mechanics

* **Hybrid Physics Character Controller (`Entity.cs`):**
  * Built on Unity's `Rigidbody` rather than `CharacterController` to preserve momentum, inertia, and physical interactions.
  * Uses `rb.MovePosition` for smooth horizontal interpolation and `AddForceAtPosition` (`ForceMode.Impulse`) for vertical/directional impulses.
* **Multi-Stage Jump & Game Feel:**
  * **Double Jump:** Programmatically resets the vertical velocity component (`Y`) before applying the second impulse, ensuring consistent jump height and preventing upward momentum stacking (sequence breaking).
  * **Wall Jump & Grip:** Detects `"Wall"` surfaces via collision tags, dynamically adjusts `RigidbodyConstraints` to prevent uncontrolled sliding, and launches the player along a resultant vector (`WallJumpPowerUp` + directional `WallJumpPowerLeft`).
  * **Coyote Time:** Input tolerance buffer (~`0.1–0.2 s`) allowing jumps shortly after leaving a ledge or wall.
* **Melee Combat & Knockback:**
  * Uses `Physics.OverlapSphere` filtered by `LayerMask` (`whatIsTarget`) and triggered via **Animation Events** so damage frames align with attack animations.
  * Directional knockback (`TakeDamage`) compares world-space `Z` coordinates between attacker and target rather than model rotation, ensuring enemies are always knocked away from the hit source.
* **Dynamic Environment Lighting:**
  * Entering trigger zones tagged `"Cave"` (`OnTriggerEnter`) starts a coroutine that smoothly interpolates (`Lerp`) directional and point light intensities without scene reloads.

---

## Enemy AI Architecture

Enemy behavior is built around a hierarchical **Finite State Machine (FSM)** inheriting from `Entity`:

* **Patrol & Chaser Units (`Enemy`, `Enemy_Chaser`):**
  * Patrol deterministically between waypoints (`pointA`, `pointB`) and switch to pursuit when `Physics.OverlapSphere` detects the player within `detectionRange`.
  * Includes a horizontal dead zone (`stopDistanceUnderPlayer`) to prevent model jittering beneath the player.
  * **`HandleSmartJump`:** Uses downward raycasts to detect platform edges/gaps, 45° upward raycasts to detect obstacles, and relative height checks to autonomously jump across chasms and onto elevated platforms.
* **Aerial Units (`Enemy_FlyingChaser`):**
  * Gravity-disabled 3D pursuit once activated (`isActivated`).
* **Boss AI (`Boss_Ground`):**
  * Operates across `Inactive`, `Combat`, and `Busy / Special Attack` states with a distance-and-elevation decision tree:
    * **Anti-Air Attack (`PerformAirAttack`):** Fires upward projectiles when the player is positioned high above (`ΔY > 2.5`).
    * **Melee Attack (`PerformMeleeAttack`):** Fast close-quarters strike (`distance < 1.3`).
    * **Area-Denial Wave (`PerformWaveAttack`):** Coroutine-driven sequence spawning ground geysers every `0.3 s` along the arena floor (`distance > 3.0`), forcing the player to time jumps.

---

## Performance & Optimization

* **Component Caching:** Core references (`Rigidbody`, `Animator`, `Collider`, `Transform`) are cached once in `Awake()` inside `Entity` to eliminate `GetComponent` overhead in `Update()`.
* **Physics Filtering:** `Physics.OverlapSphere` queries use explicit `LayerMask` bitmasks to ignore decorative and background geometry.
* **Object Pooling & Memory Lifecycle:** Boss wave effects reuse pre-instantiated objects via `GetPooledFireEffect()`, while standalone projectiles (`Projectile_Arc`, `ProjectileMover`) self-clean after a fixed `lifeTime`.
* **Early-Exit Guards & Coroutines:** State flags (`isPerformingSpecialAttack`) short-circuit `Update()` loops, and timed multi-step sequences run inside `IEnumerator` coroutines rather than per-frame timers.
* **Profiler Benchmarks:** Verified in Unity Profiler with physics overhead around `0.26 ms` per frame and measured jump input-to-logic latency of `0.0046 ms`.

---

## UI, Progression & Persistence

* **Save System:** Supports **4 independent save slots** stored as binary files in `Application.persistentDataPath`.
* **Level Selector:** Tracks unlocked stages (`LOCKED` state via `Button.interactable`) along with best and last completion times.
* **Checkpoint System:** Stores the player's last active checkpoint vector and resets entity state on death without reloading the entire scene.
* **HUD & Menus:** Hybrid health display (`HealthHeartSystem` icons for the player, `RectTransform`-scaled health bars for enemies/boss), real-time pause menu (`Time.timeScale = 0`), and persistent audio/graphics settings (`PlayerPrefs`, `QualitySettings`, `AudioListener`).

---

## Getting Started

### Prerequisites

* **Unity Hub** & **Unity Editor** (2022.3 LTS or newer)
* Git

### Installation

1. Clone the repository:
   ```bash
   git clone https://github.com/K3ster/The-Cube.git
   ```
2. Open **Unity Hub**, select **Add**, and choose the cloned project directory.
3. Open the Main Menu scene in Unity and press **Play**.

---

## Academic Context

* **Title:** *Gra platformowa* ("THE CUBE")
* **Author:** Michał Ginalski
* **Supervisor:** dr inż. Paweł Stawarz
* **Degree:** Bachelor of Engineering (Inżynier) in Computer Science
* **Institution:** Rzeszów University of Technology (Politechnika Rzeszowska im. Ignacego Łukasiewicza), Faculty of Electrical and Computer Engineering
* **Year:** 2026
