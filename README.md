# Woodland Wander

### A little explorer. Three magical orbs. One forest to save.

Woodland Wander is a 2D side-scrolling platformer built in **Unity and C#**. Play as **Willow**, a cheerful explorer on a journey through Elderwood to reach the ancient Guardian Tree. Collect treasures, bounce across mushroom platforms, and find all three Spirit Orbs before the journey ends.

I built this project to bring gameplay programming and character animation together. I drew Willow and her animation sprite sheet by hand, then brought her into Unity with movement, jumping, collectibles, sound, and a complete win/lose game loop.

https://github.com/user-attachments/assets/694b04b4-be1e-430b-81f8-817a0c4857c7

**[Download silent gameplay](https://github.com/srishtirai/WoodlandWander/raw/refs/heads/main/woodland-gameplay.mp4)** · [Explore the character sprite sheet](Spritesheet-complete.png) · [Read the game design document](Woodland%20Wander_%20Game%20Development%20Document.pdf)

## The adventure

Elderwood's Guardian Tree needs three magical Spirit Orbs to awaken its power. Guide Willow through the forest, gather coins and gems to build your score, and avoid obstacles that take points away. Reaching the tree with all three orbs completes the quest; arriving without them leads to a different ending.

The current project contains an introduction, a playable forest level, and separate victory and failure scenes.

## Gameplay highlights

- **Move, jump, explore.** A Rigidbody2D character controller handles horizontal movement, direction changes, and variable-height jumps: hold the jump button to reach higher.
- **A character brought to life.** Willow has hand-drawn idle, walking, and jumping frames, connected through Unity's Animator.
- **Collect with purpose.** Coins and gems increase your score, while three Spirit Orbs determine whether you can complete the level.
- **Bouncy mushroom platforms.** Mushroom collisions apply an upward impulse, with animation and sound hooks for feedback.
- **Obstacles with consequences.** Hazards deduct points, trigger feedback, and can send the player to the failure scene.
- **A complete game loop.** The introduction leads into the level, the Guardian Tree checks your orb collection, and the ending screens show your results and let you try again.

### Collectibles

| Collectible | Points | Purpose |
| --- | ---: | --- |
| Gold coin | 10 | Builds your score |
| Purple gem | 20 | Rewards exploration |
| Red gem | 30 | A higher-value treasure |
| Spirit Orb | 100 | Collect all three to complete the quest |

### Controls

| Action | Keyboard |
| --- | --- |
| Move left / right | Left / Right arrows or A / D |
| Jump | Space |
| Jump higher | Hold Space |
| Start from the introduction | Enter |
| Play again | Use the ending screen's button |

Click inside Unity's Game view before playing so it receives keyboard input.

## From drawing to gameplay

Willow started as a hand-drawn explorer with an oversized hat, a backpack, and a recognizable silhouette. I created her sprite sheet frame by frame and organized the artwork into idle, walking, and jumping animations for the game.

![Willow's hand-drawn animation sprite sheet](Spritesheet-complete.png)

Willow’s character art and sprite animations are my own work. Environment and other supporting assets are combined with custom gameplay code.

## Under the hood

**Unity 6 · C# · Unity 2D Physics · Sprite Animation · Universal Render Pipeline · TextMeshPro**

| System | Implementation |
| --- | --- |
| Character movement | `PlayerMovement` controls a Rigidbody2D and updates Animator states |
| Camera | `CameraFollow` tracks the player with directional look-ahead and configurable bounds |
| Collection | `Collectible` publishes collection events; `CollectibleManager` tracks items, score, and orbs |
| Player feedback | `PlayerCollector`, audio, particles, and screen-shake feedback handle interactions |
| Platforms | `MushroomBounce` applies a physics impulse on contact |
| Level completion | `GuardianTree` asks the collectible manager to select the win or fail scene |
| Results and retry | Ending screens read the saved run results and reset the game for another attempt |

Gameplay scripts are grouped by responsibility under [`Assets/Scripts`](WoodlandWander/Assets/Scripts).

## Run locally

1. Install **Unity Hub** and **Unity Editor 6000.0.34f1**, the version recorded in this project.
2. Clone the repository:

   ```bash
   git clone https://github.com/srishtirai/WoodlandWander.git
   ```

3. In Unity Hub, choose **Add project from disk** and select the inner **`WoodlandWander/`** directory containing `Assets`, `Packages`, and `ProjectSettings`.
4. Open the project and let Unity import its assets and resolve packages.
5. Open **`Assets/Scenes/IntroductionScreen.unity`** and press **Play**.
6. Click the Game view and press **Enter** to begin.

The configured build scene order is `IntroductionScreen` → `WillowWander` → `WinScene` → `FailScene`. To create a standalone build, open **File → Build Profiles**, choose your target platform, and retain those enabled scenes.

## Repository guide

```text
WoodlandWander/
├── Assets/
│   ├── Scenes/           # Introduction, level, and ending scenes
│   ├── Scripts/          # Movement, collectibles, platforms, camera, and game flow
│   ├── Sprites/          # Willow, collectibles, platforms, obstacles, and tree artwork
│   └── Backgrounds/      # Forest environment
├── Packages/             # Unity package dependencies
└── ProjectSettings/      # Editor version, input mappings, and build settings
```

The [design document](Woodland%20Wander_%20Game%20Development%20Document.pdf) captures the original concept, visual direction, and planned scope. Some ideas in that document go beyond the current implementation; the gameplay and features above describe this version of the project.

---

Created by **[Srishti Rai](https://github.com/srishtirai)**.
