# Deadwood

Deadwood is a first-person wave shooter made with Unity 6. You fight off zombies on an outdoor map by a lake, and every wave brings more of them than the last. The look is cartoony and blocky, inspired by Call of Mini: Zombies, a mobile game we played as kids that is no longer available in the app stores.

Four students built the game in the summer semester of 2025 as Group 8 of the course CCL4, part of the bachelor programme [Creative Computing](https://www.ustp.at/en/study-programmes/media-digital-technologies/creative-computing) at the University of Applied Sciences St. Pölten (USTP).

- [Play in the browser](https://frvnzz.github.io/CCL4/) (needs a keyboard and mouse)
- [Download version 1.0](https://github.com/frvnzz/CCL4/releases/tag/v1.0) for macOS or Windows
- [Project report](./eCampusSubmission/Documentation/ProjectReport.md)
- [Presentation slides](./eCampusSubmission/Presentation/CCL4_presentation.pptx)

## Features

### Waves and Enemies

- Endless waves: the next one starts once all zombies are defeated. The first wave has 7 zombies, and each wave is 1.5 times the size of the one before, up to 50
- "Unlimited Enemies" option in the main menu settings: waves double in size each time, up to 1000 zombies
- Three zombie models with idle, walking and attack animations. They share the same stats and follow the player using NavMesh
- Zombies collapse as ragdolls when they die and disappear after a few seconds
- Every hit on a zombie scores 10 points, including hits by an explosion

### Weapons and Ammo

You carry all three weapons from the start and can switch between them at any time:

| Weapon | Fire mode | Damage per shot | Magazine | Starting reserve |
| --- | --- | --- | --- | --- |
| Pistol | Single shots | 15 | 8 | 24 |
| AK-47 | Automatic, 15 shots per second | 10 | 31 | 60 |
| Blaster | Automatic, 5 shots per second | 50 | 10 | 40 |

- Weapons sway with the mouse, bob while walking, kick back when fired and drop out of view while reloading
- Muzzle flashes, and blood splatter where a shot hits a zombie
- Four ammo crates appear at random places every wave. They refill the pistol or the AK-47, but there is no ammo for the blaster, so its shots are limited
- Four explosive barrels on the map. Shooting one deals 100 damage to every zombie nearby, enough to kill it

### Player and Interface

- Explore the map by walking, sprinting and jumping
- HUD with health, ammo, score, current wave and a crosshair
- Hit feedback: a hitmarker and a floating "+10" when you hit a zombie, and a red screen edge when you take damage
- A reload hint when the magazine is empty, and an animated wave number when a new wave starts
- Pause menu with volume and mouse sensitivity sliders, which are also in the main menu settings. The volume is saved between sessions
- Game over screen with the final score, and the choice to try again or return to the menu

### Sound

- Separate shot sounds for each weapon, plus sounds for reloading, jumping, footsteps, ammo pickups, explosions and menu buttons
- Zombie growls and footsteps, and the splashing of the lake, come from their position on the map
- Background music in the menu and in the game, and a signal when a new wave starts

We modelled the zombies, weapons, explosive barrel, car and house ourselves. The other assets are listed in [`ThirdPartyAssets.md`](./ThirdPartyAssets.md), the fonts in [`FontSources.md`](./UnityProject/Assets/Fonts/FontSources.md).

## Controls

| Action | Input |
| --- | --- |
| Move | ![W, A, S, D](https://capstroke.github.io/proof/wasd.svg) or ![Arrow keys](https://capstroke.github.io/proof/arrows.svg) |
| Look around | ![Move the mouse](https://capstroke.github.io/proof/mousemove.svg) |
| Sprint | ![Left Shift](https://capstroke.github.io/proof/leftshift.svg) |
| Jump | ![Space](https://capstroke.github.io/proof/space.svg) |
| Shoot | ![Left click](https://capstroke.github.io/proof/click.svg) |
| Reload | ![R](https://capstroke.github.io/proof/r.svg) |
| Switch weapon | ![Mouse wheel](https://capstroke.github.io/proof/scroll.svg) |
| Pause and resume | ![Esc](https://capstroke.github.io/proof/esc.svg) |

## Built With

- Unity 6 (`6000.0.50f1`) and C#
- Universal Render Pipeline
- Unity Input System for the controls
- Unity AI Navigation (NavMesh) for the enemies
- Wwise 2024.1.3 for the audio of the desktop versions
- Blender for the 3D models and animations

## Web Version

The [browser version](https://frvnzz.github.io/CCL4/) was added after the submission. Its source changes are kept on the separate branch [`feature/webgl-build`](https://github.com/frvnzz/CCL4/tree/feature/webgl-build), so `main` stays as it was submitted apart from documentation. The built files are on the branch [`gh-pages`](https://github.com/frvnzz/CCL4/tree/gh-pages), which GitHub Pages serves.

The web version plays its sounds through Unity's built-in audio, because the project's Wwise integration only includes the Mac and Windows plugins. The desktop versions use Wwise.

## Running the Project

To just play the desktop version, download the [release](https://github.com/frvnzz/CCL4/releases/tag/v1.0) and follow the notes there. To open the project in Unity:

1. **Install Unity 6.** The project was developed with version `6000.0.50f1`.

2. **Clone the repository.**

   ```bash
   git clone https://github.com/frvnzz/CCL4.git
   ```

   Alternatively, download it as a [.zip file](https://github.com/frvnzz/CCL4/archive/refs/heads/main.zip).

3. **Open the project.** Add the folder `UnityProject` from the repository in Unity Hub and open it.

4. **Import the third-party assets.** They are not part of the repository because of license restrictions. [`ThirdPartyAssets.md`](./ThirdPartyAssets.md) lists them and explains the import.

5. **Generate the SoundBanks.** The generated audio files are not part of the repository either. Open `UnityProject/UnityProject_WwiseProject/UnityProject_WwiseProject.wproj` in Wwise 2024.1.3 and generate the SoundBanks for your platform.

6. **Start the game** from the scene `Assets/Scenes/MainMenu.unity`. The level does not work on its own, because it needs the game manager from the menu.

## System Design

### Player

- Moves with a rigidbody. Jumping needs ground contact, which a short raycast checks
- Shoots with raycasts. Range, damage, fire rate and knockback are set per weapon
- Increases the score by hitting enemies
- Loses health when an enemy attack hits. The game is over at zero

### Spawn Controller

- Starts the next wave after a short cooldown once all enemies are defeated
- Calculates the number of enemies from a starting amount and a scaling factor, up to a maximum
- Picks a random enemy type and a random spawn point for each enemy, with a delay between spawns
- Places ammo crates at random crate spawn points at the start of each wave
- Updates and animates the wave number

### AI Controller

- Follows the player over the NavMesh and avoids obstacles
- Attacks when the player is in front of it and within range. The damage is delayed to match the attack animation
- Takes damage from weapons and explosions

### Environment

- Explosive barrels explode when they are shot and damage all enemies within their radius
- Ammo crates add ammunition for one weapon when the player walks into them

## Class Diagram

The diagram shows how the scripts in [`UnityProject/Assets/Scripts`](./UnityProject/Assets/Scripts) work together, reduced to their most important members. Solid lines are references stored in a field or property, with a diamond where the weapon manager owns its weapons. Dashed arrows are calls or other uses. All classes except `WeaponInstance` inherit from `MonoBehaviour`. Left out are `HealthBar`, which only test scenes use, and `UIButtonSound` and `SceneTransition`, which handle the menu buttons.

```mermaid
classDiagram
    direction TB

    class GameManager {
        +GameManager instance$
        +int maxHealth
        +float mouseSensitivity
        +float MasterVolume
        +bool LimitEnemySpawns
        +TakeDamage(int damage) void
        +AddScore(int score) void
        +GameOver() void
        +ResetGame() void
    }
    class SpawnController {
        -Transform[] spawnPoints
        -GameObject[] enemyPrefabs
        -int maxEnemiesAlive
        -HandleInfiniteWaves() IEnumerator
        -SpawnRandomEnemy() void
        -SpawnRandomCrate() void
    }
    class AIController {
        -NavMeshAgent agent
        -int health
        -int attackDamage
        +event Action OnEnemyDefeated
        +AttackPlayer() void
        +TakeDamage(int amount) void
        +DestroyEnemy() void
    }
    class Explosive {
        +float explosionRadius
        +int explosionDamage
        +Explode() void
    }
    class AmmoBoxPickup {
        +GameObject weaponPrefab
        +int ammoAmount
        -OnTriggerEnter(Collider other) void
    }
    class WeaponManager {
        +GameObject[] gunPrefabs
        +int CurrentAmmo
        +int TotalAmmo
        +AddAmmo(GameObject weaponPrefab, int amount) void
        -Fire() void
        -Reload() IEnumerator
        -EquipGun(int index) void
    }
    class WeaponInstance {
        +GameObject Prefab
        +int CurrentAmmo
        +int TotalAmmo
        +ResetAmmo() void
    }
    class GunStats {
        +int damage
        +float fireRate
        +int maxAmmo
        +bool isAutomatic
    }
    class WeaponWobble {
        +AddKnockback(float amount) void
        +PlayReloadAnimation(float reloadTime) IEnumerator
    }
    class PlayerCamera {
        +Transform CameraTransform
        +Vector2 LookInput
    }
    class PlayerMovement {
        +float moveSpeed
        +float sprintSpeed
        +float jumpForce
        +Vector2 MoveInput
    }
    class HUD {
        +HUD instance$
        +SetHealth(int health) void
        +SetAmmo(int current, int total) void
        +SetScore(int score) void
        +ShowGameOver(bool show) void
        +ShowPauseMenu(bool show) void
    }
    class PauseManager {
        +PauseGame() void
        +ResumeGame() void
    }
    class ScorePopup {
        +Init(int score) void
    }
    class DamageVignette {
        +ShowVignette() void
    }
    class SliderSettings {
        +Slider sensitivitySlider
    }
    class SliderVolume {
        +Slider volumeSlider
    }
    class HandleToggle {
        +ToggleActive() void
    }

    SliderSettings ..> GameManager
    SliderVolume ..> GameManager
    HandleToggle ..> GameManager
    GameManager <.. SpawnController
    GameManager <.. AIController : damage, score
    GameManager --> WeaponManager
    PlayerCamera ..> GameManager
    GameManager ..> HUD
    PauseManager ..> HUD
    HUD --> ScorePopup
    HUD --> DamageVignette
    SpawnController ..> AIController : spawns
    AIController <.. Explosive : damages
    AIController <.. WeaponManager : damages
    Explosive <.. WeaponManager : triggers
    AmmoBoxPickup ..> WeaponManager : adds ammo
    WeaponManager *-- "0..*" WeaponInstance
    WeaponInstance --> GunStats
    WeaponManager --> WeaponWobble
    WeaponManager --> PlayerCamera
    WeaponManager --> PlayerMovement
    WeaponWobble --> PlayerCamera
    WeaponWobble --> PlayerMovement
```

## Mockup

This early test scene shows the basic idea of the game. The enemy capsule follows the player capsule and uses a raycast to detect a hit, while the UI shows the current wave.

![Early test scene in the Unity editor with a player capsule, an enemy capsule and a wave counter](./img/mockup.png)

## Team

- Selina Hacker
- Alikhan Manat
- Marcus Fichtinger
- Franz-Aurel Huber
