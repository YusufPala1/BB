# BB (Precision Pin Arcade)

A minimalist 2D **Precision Timing & Arcade** game built in **Unity (C#)**
for portrait mobile displays (`1080x1920`), engineered around a clean
**Manager–Element–UI architecture** and **procedural level generation**.

## Gameplay & Core Mechanics
* **Precision Pin Shooting:** Tap/click to launch numbered pins (`Stick`)
  from the bottom launcher (`Player`) into a continuously rotating central
  wheel (`MainCircle`) without colliding with existing pins.
* **Procedural Level Progression:** Each stage dynamically generates target
  pin counts (`Min Stick` to `Max Stick`) alongside pre-attached rotating
  obstacle pins (`ConstantStick`) for escalating difficulty.
* **Time-Attack Challenge:** Level-specific countdown timers (`00:03` to
  `00:16`+) add urgency to every stage, triggering a fail state if time
  runs out or two pins collide (`StickCollision`).
* **Complete State Loop:** Seamless transitions across Main Menu (`PLAY`),
  active numbered levels (`LEVEL 1`–`10+`), stage clear (`NEXT LEVEL`), and
  game over (`TRY AGAIN`) with persistent audio (`DontDestroyOnLoad`).

## Software Architecture (Manager – Element – UI)
To keep gameplay logic decoupled from interface rendering and scene
lifecycle management, the codebase is organized into three distinct layers:

* **Managers (System Layer):** Centralized controllers governing game
  flow, procedural stage setup, countdown timing, and audio persistence.
  * `GameManager`: Coordinates overall game states (`Menu`, `Playing`,
    `Win`, `Lose`) and scene/round transitions.
  * `LevelManager`: Tracks current stage progression and initializes
    procedural level parameters.
  * `TimeManager`: Manages per-level countdown timers and broadcasts
    time-expiration events.
  * `AudioManager`: Handles sound effects and background music across
    reloads via `DontDestroyOnLoad`.
* **Elements (Entity Layer):** Modular, prefab-driven components attached
  to interactive scene objects.
  * `Level`: Powers the `ProceduralLevel` prefab, instantiating
    `MainCircle` and configuring `Stick` and `ConstantStick` counts.
  * `MainCircle`: Controls central wheel rotation and holds attached pins.
  * `Player`: Handles player tap input and launches `Stick` projectiles.
  * `Stick` & `StickCollision`: Manage pin flight, attachment to the wheel,
    and inter-pin collision detection.
  * `PlayMusic`: Triggers audio playback hooks on gameplay events.
* **UI Controllers (View Layer):** State-specific scripts (`MenuUI`,
  `LevelUI`, `TimerUI`, `WinUI`, `LoseUI`) that update HUD counters and
  overlay panels independently of core physics.

## Project Structure
```text
Assets/_project/
├── Fonts/              # Typography assets
├── Musics/             # Background music and SFX
├── Prefabs/
│   ├── Level/          # ProceduralLevel prefab
│   ├── MainCircle/     # Rotating target wheel prefab
│   └── Stick/          # Stick and ConstantStick prefabs
└── Scripts/
    ├── Elements/       # Level, MainCircle, Player, Stick, StickCollision, PlayMusic
    ├── Managers/       # AudioManager, GameManager, LevelManager, TimeManager
    └── UI/             # LevelUI, LoseUI, MenuUI, TimerUI, WinUI
```
