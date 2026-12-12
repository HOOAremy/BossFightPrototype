# Boss Fight Prototype

A top-down 2D combat prototype built with Unity and C#. The first boss fires aimed shots and shakes before charging three times in a row. You can dodge, knock the boss back, or redirect a shot toward the cursor with a well-timed parry.

**Work in progress.** The first phase of Boss1 is the focus of this prototype. The boss's health refills at the phase transition, but the second attack loop, victory screen, and defeat screen are unfinished. Boss2 is outside the current build.

## Run in Unity

1. Install [Git LFS](https://git-lfs.com/) for the images and fonts, then clone the project.

   ```sh
   git lfs install
   git clone https://github.com/HOOAremy/BossFightPrototype.git
   cd BossFightPrototype
   git lfs pull
   ```

2. Add the project folder to Unity Hub and open it with **Unity 6000.5.0f1**. Wait for Unity to import the packages and assets.
3. Open [Lobby.unity](Assets/Scenes/Lobby.unity) and press **Play**. Walk right to the portal and press **Enter**. In the selection room, press **D** to highlight **Boss1**, then **Enter** to start.

To go straight to the encounter, open [Boss1.unity](Assets/Scenes/Boss1.unity) and press **Play**.

## Combat controls

| Input | Action |
| --- | --- |
| W A S D | Move |
| Space | Dash in the last movement direction and avoid damage during the dash |
| Mouse + left click | Aim and slash. A timed slash can also deflect an incoming shot. |
| E | Parry nearby attacks. Aim at the boss to return a shot. |
| Esc | Open the pause menu to resume, retry, or return to the lobby |

## How it works

- [PlayerController.cs](Assets/Script/PlayerController.cs) normalizes movement input and tracks dash direction, duration, and cooldown.
- [BossGreen.cs](Assets/Script/BossGreen.cs) uses coroutines to time attack cues and aim each charge at the player's position when it begins.
- [SwordAnimation.cs](Assets/Script/SwordAnimation.cs) uses animation events to open and close parry windows. [BossBulletScript.cs](Assets/Script/BossBulletScript.cs) changes a deflected shot's direction and lets it damage the boss.
