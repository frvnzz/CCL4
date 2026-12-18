# CCL4 Group 8 - Deadwood Portfolio

The final project report can be found [here](/eCampusSubmission/Documentation/ProjectReport.md).  

### Latest Release
You can download the latest release (v1.0) [here](https://github.com/frvnzz/CCL4/releases/tag/v1.0).

### How to Run the Program (User Guideline)
1. **Download and Install Unity 6**  
   Ensure you have Unity installed on your system. The project was developed using Unity version `6000.0.50f1`.  

2. **Clone the Repository**  
   Clone the project repository to your local machine with:
   ```bash
   https://github.com/frvnzz/CCL4.git
   ```

   Alternatively, you can download the repository as a .zip file from 
   [here](https://github.com/frvnzz/CCL4/archive/refs/heads/main.zip).  

3. **Open the Project**  
   Open Unity Hub, add the folder `UnityProject` from the cloned repository, and open the project.  

4. **Import Third-Party Assets**  
   This project uses third-party assets that are not included in the repository due to license restrictions.
   Please refer to [`ThirdPartyAssets.md`](./ThirdPartyAssets.md) for a list of the required assets and download instructions. 

5. **Run the Scene**  
   Start the Game from the `MainMenu` scene

### Mockup
The test scene shows a player capsule that is followed by the enemy capsule that shoots out a raycast for the player hit. The player will be followed around by the enemy and the player needs to fight off the waves of enemies, which are displayed in the UI.
![Mockup](./img/mockup.png)

### Feature Description
- Explore the map by running, sprinting and jumping
- Defeat Enemy Waves
- Use various weapons with different stats
- Reload your weapons and pick up ammo crates once you run out of bullets
- Enemies have idle, walking, and attack animations and will always navigate to the player using NavMesh    

### System Design
#### Player:
- Shoots enemies with weapons
- Deals damage to enemies when hitting them with the weapons. Different weapons have different settings for the raycast
- Takes damage from enemies within range
- Increases score by shooting enemies

#### Spawn Controller:
- Once the player has defeated all enemies the next wave will start
- The waves are defined beforehand with the enemies stored in an array, to select different types of enemies, and the delay between spawns for each wave
- The Controller stores locations for the spawn points of the enemies
- One spawn location is randomly picked from all locations
- The wave text is updated

#### AI Controller:
- Navigates to the player with obstacle avoidance
- Deals damage to the player when in range
- Takes damage from the players weapon

#### Environment:
- Explosive barrels scattered around the level for damage to multiple enemies
- Ammo box spawns

### System infrastructure
#### Class diagram:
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
