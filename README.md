# Space Blast

A top-down 2D space shooter built with **Unity** and **C#**, created as part of a
Coursera game development course. Pilot a ship through an asteroid field, aim with the
mouse, and blast waves of incoming enemy fighters while chasing a high score.

▶️ **Play in your browser:** https://phamducmanh.itch.io/space-blaster

<p align="center">
  <img src="Screenshots/Screenshot_1388x739_8.png" width="45%" alt="Space Blast main menu" />
  <img src="Screenshots/Screenshot_1388x739_3.png" width="45%" alt="Space Blast gameplay" />
</p>

## Features

- Free-roaming ship movement with mouse aiming
- Projectile shooting with adjustable fire rate and spread
- Enemy fighters that follow the player and shoot back
- Continuous enemy spawner with tunable spawn rate and limits
- Health, damage, and team-based collision system (with optional lives)
- Score and persistent high-score tracking (saved with `PlayerPrefs`)
- Win condition, main menu, level select, and level-complete UI
- Playable Unity WebGL build

## Tech Stack

- **Engine:** Unity 2022.3 LTS (`2022.3.62f3`)
- **Language:** C#
- **Input:** Unity Input System (new)
- **Physics:** 2D Rigidbody / Collider
- **UI:** uGUI + TextMeshPro
- **Build target:** WebGL (published on itch.io)

## How to Play

Default controls (configured via the Unity Input System):

| Action | Control |
| ------ | ------- |
| Move   | `W A S D` / Arrow keys |
| Aim    | Mouse |
| Fire   | Left mouse button |

Defeat the incoming enemies to complete the level. Best played on desktop with a
keyboard and mouse. Play the published build directly in your browser on itch.io, or
run it from source (below).

## Run from Source

1. Install **Unity 2022.3.62f3** (or a matching 2022.3 LTS release) via Unity Hub.
2. Clone this repository and add the project folder in Unity Hub.
3. Open the scene in `Assets/_Scenes/` and press **Play**.

## Project Structure

```
Assets/
  Scripts/
    Player/               # Player movement & controls
    ShootingProjectiles/  # Shooting controller & projectiles
    Enemies/              # Enemy behaviour & spawner
    Health&Damage/        # Health, damage, teams
    UI/                   # Menus, HUD, score & high-score display
    Utility/              # GameManager and helpers
  Art/  Audio/  Prefabs/  Resources/  _Scenes/
Packages/                 # Unity package manifest
ProjectSettings/          # Unity project settings
```

## Links

- 🎮 **itch.io:** https://phamducmanh.itch.io/space-blaster
- 💼 **Portfolio:** <!-- TODO: add your portfolio URL here, e.g. https://your-portfolio.vercel.app -->
- 👤 **GitHub:** https://github.com/ManhPhDuc

---

Built by Phạm Đức Mạnh — Unity Developer.
