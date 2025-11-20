# Scripts Reference Guide

Quick reference for all UI and game scripts with their dependencies and purposes.

---

## Data Scripts

### CharacterData.cs
**Location:** `Assets/Scripts/Data/`
**Type:** ScriptableObject
**Purpose:** Stores character stats and prefab reference

**Public Fields:**
- `string characterName` - Display name
- `GameObject characterPrefab` - Full character prefab (includes weapon)
- `float baseHealth` - Starting health
- `float baseRotationSpeed` - Weapon rotation speed
- `float baseDamage` - Base damage multiplier
- `float baseMovementSpeed` - Ball movement speed
- `Sprite characterIcon` - For UI display
- `Color characterColor` - Character tint
- `List<CharacterStat> uniqueStats` - Custom stats for display

**Dependencies:** None

---

## Manager Scripts

### GameManager.cs
**Location:** `Assets/Scripts/Managers/`
**Type:** Singleton MonoBehaviour
**Purpose:** Manages game state, scores, and events across scenes

**Public Fields:**
- `GameState currentState` - Current game phase
- `CharacterData selectedCharacterP1/P2` - Selected characters
- `int currentRound` - Current round number
- `int p1RoundsWon` / `p2RoundsWon` - Score tracking
- `int maxRounds` - Best of N rounds
- `UnityEvent<int> OnRoundEnd` - Triggered when round ends
- `UnityEvent<int> OnMatchEnd` - Triggered when match ends
- `UnityEvent OnRoundStart` - Triggered when new round starts

**Public Methods:**
- `void RoundWon(int playerNumber)` - Call when a player wins
- `void ResetMatch()` - Reset scores and state

**Dependencies:** CharacterData

**Notes:**
- Persists between scenes (DontDestroyOnLoad)
- Auto-initializes UnityEvents in Awake

---

### RoundManager.cs
**Location:** `Assets/Scripts/Managers/`
**Type:** MonoBehaviour
**Purpose:** Handles player death detection and respawning

**Public Fields:**
- `float respawnDelay` - Seconds before respawn
- `CharacterSpawner characterSpawner` - Optional spawner reference

**Dependencies:**
- GameManager
- CircleRotator
- CharacterSpawner (optional)

**Notes:**
- Automatically finds both players in scene
- Subscribes to OnPlayerDied events
- Checks if match ended before respawning
- Uses CharacterSpawner if available, otherwise resets directly

---

### CharacterSpawner.cs
**Location:** `Assets/Scripts/Managers/`
**Type:** MonoBehaviour
**Purpose:** Spawns and manages character instances

**Public Fields:**
- `Transform p1SpawnPoint` - Where P1 spawns
- `Transform p2SpawnPoint` - Where P2 spawns

**Public Methods:**
- `void SpawnCharacters()` - Initial spawn from GameManager selections
- `void RespawnCharacters()` - Reset both players to spawn points
- `GameObject GetPlayer1Instance()` - Get P1 reference
- `GameObject GetPlayer2Instance()` - Get P2 reference

**Dependencies:**
- GameManager
- CharacterData
- CircleRotator
- BallPhysics

**Notes:**
- Automatically called in Start()
- Sets up playerNumber, characterData, and colors
- Can be called by RoundManager for respawns

---

## Player Scripts

### CircleRotator.cs
**Location:** `Assets/Scripts/`
**Type:** MonoBehaviour
**Purpose:** Handles player health, weapon rotation, and death

**Public Fields:**
- `int playerNumber` - 1 or 2 (auto-sets spin direction)
- `CharacterData characterData` - Stats reference
- `float baseRotationSpeed` - How fast weapon spins
- `Transform weaponTransform` - Reference to weapon
- `float weaponRotationSpeed` - Current weapon speed

**Public Events:**
- `Action<CircleRotator> OnPlayerDied` - Triggered on death

**Public Methods:**
- `void TakeDamage(float damage)` - Apply damage
- `void IncreaseSpeed(float amount)` - Speed boost
- `void ReverseDirection()` - Flip spin direction
- `void ResetPlayer()` - Full health reset and respawn
- `float GetCurrentRotationSpeed()` - Get speed
- `float GetHealth()` - Get current HP
- `bool IsDead()` - Check if dead

**Dependencies:** CharacterData, Weapon

**Notes:**
- P1 spins right, P2 spins left
- Initializes from characterData if present
- Disables on death, reactivates on reset

---

### BallPhysics.cs
**Location:** `Assets/Scripts/`
**Type:** MonoBehaviour
**Purpose:** Handles player movement and physics

**Public Fields:**
- `int playerNumber` - 1 or 2 (auto-assigns controls)
- `CharacterData characterData` - Stats reference
- `float maxSpeed` - Movement speed limit
- `float movementInfluence` - How much tilt affects movement

**Public Methods:**
- `void SetMaxSpeed(float speed)` - Change speed
- `float GetCurrentSpeed()` - Get velocity magnitude

**Dependencies:** CharacterData

**Notes:**
- Auto-assigns: P1 = A/D keys, P2 = Arrow keys
- Initializes maxSpeed from characterData.baseMovementSpeed
- Uses Unity's new Input System
- Handles ball-to-ball collision knockback

---

## UI Scripts

### CharacterSelectUI.cs
**Location:** `Assets/Scripts/UI/`
**Type:** MonoBehaviour
**Purpose:** Main controller for character selection scene

**Public Fields:**
- `PlayerSelectionPanel p1Panel` - P1 panel reference
- `PlayerSelectionPanel p2Panel` - P2 panel reference
- `Button startGameButton` - Start button
- `string gameSceneName` - Scene to load (default: "Game")

**Dependencies:**
- PlayerSelectionPanel
- GameManager

**Notes:**
- Subscribes to both panels' ready events
- Enables start button only when both ready
- Saves selections to GameManager on start
- Loads game scene

---

### PlayerSelectionPanel.cs
**Location:** `Assets/Scripts/UI/`
**Type:** MonoBehaviour
**Purpose:** Individual player's character selection UI

**Public Fields:**
- `int playerNumber` - 1 or 2
- `CharacterData[] availableCharacters` - Characters to show
- `Transform characterButtonParent` - Where to spawn buttons
- `GameObject characterButtonPrefab` - Button template
- `Image characterPreview` - Selected character image
- `TextMeshProUGUI characterNameText` - Character name
- `CharacterStatDisplay statDisplay` - Stats panel
- `Button readyButton` - Ready/Cancel button
- `TextMeshProUGUI readyButtonText` - Button label

**Public Events:**
- `BoolEvent OnPlayerReady` - Triggered when ready state changes

**Public Methods:**
- `CharacterData GetSelectedCharacter()` - Get selection
- `bool IsReady()` - Check ready state

**Dependencies:**
- CharacterData
- CharacterStatDisplay
- TextMeshPro

**Notes:**
- Auto-loads characters from Resources/CharacterData/ if not assigned
- Creates buttons dynamically
- Locks selection when ready
- First character auto-selected

---

### CharacterStatDisplay.cs
**Location:** `Assets/Scripts/UI/`
**Type:** MonoBehaviour
**Purpose:** Displays character stats in UI

**Public Fields:**
- `GameObject statRowPrefab` - Template for stat rows
- `Transform statContainer` - Parent for stat rows

**Public Methods:**
- `void DisplayStats(CharacterData character)` - Update display

**Dependencies:**
- CharacterData
- TextMeshPro

**Notes:**
- Clears old stats before displaying new ones
- Shows base stats + unique stats
- Handles multiple TextMeshPro layout patterns

---

### GameUIManager.cs
**Location:** `Assets/Scripts/UI/`
**Type:** MonoBehaviour
**Purpose:** In-game HUD and event display

**Public Fields:**
- `TextMeshProUGUI p1NameText` - P1 name display
- `TextMeshProUGUI p2NameText` - P2 name display
- `TextMeshProUGUI scoreText` - Score display (e.g., "2 - 1")
- `TextMeshProUGUI roundText` - Round display (e.g., "Round 3/5")
- `GameObject roundWinnerPopup` - Round end popup
- `TextMeshProUGUI roundWinnerText` - Winner announcement
- `float roundWinnerDisplayTime` - How long to show popup
- `GameObject matchEndScreen` - Match end overlay
- `TextMeshProUGUI matchWinnerText` - Match winner text
- `string characterSelectSceneName` - Scene to return to

**Public Methods:**
- `void ReturnToCharacterSelect()` - Load select scene
- `void RematchSameCharacters()` - Restart with same chars

**Dependencies:**
- GameManager
- TextMeshPro

**Notes:**
- Subscribes to GameManager events in Start
- Auto-updates scores when events fire
- Round popup auto-hides after delay
- Match end screen stays until button press

---

## Weapon Scripts

### Weapon.cs (Abstract Base)
**Location:** `Assets/Scripts/`
**Type:** Abstract MonoBehaviour
**Purpose:** Base class for all weapons

**Protected Fields:**
- `float speedBoostAmount` - Speed gained on hit
- `float boostDuration` - How long boost lasts
- `bool flipsOnWeaponHit` - Reverse on weapon clash
- `float hitCooldown` - Minimum time between hits
- `float bounceForce` - Knockback force
- `CircleRotator owningRotator` - Parent rotator

**Protected Virtual Methods:**
- `void ProcessHit(Collider2D other)` - Main hit handler
- `void OnHitCircle(CircleRotator rotator, Collider2D collider)` - Hit player
- `void OnHitWeapon(Weapon other, Collider2D collider)` - Weapon clash
- `void OnHitOther(Collider2D collider)` - Hit environment

**Dependencies:** CircleRotator

**Notes:**
- Handles both triggers and collisions
- Uses reflection to set owningRotator
- Override OnHitCircle for damage logic
- Hit cooldown prevents spam

---

## Script Dependency Tree

```
GameManager (Singleton)
├── CharacterData (ScriptableObject)
│
CharacterSelectUI
├── PlayerSelectionPanel
│   ├── CharacterStatDisplay
│   │   └── CharacterData
│   └── CharacterData
│
Game Scene:
├── CharacterSpawner
│   ├── GameManager
│   ├── CharacterData
│   ├── CircleRotator
│   └── BallPhysics
│
├── RoundManager
│   ├── GameManager
│   ├── CircleRotator
│   └── CharacterSpawner (optional)
│
├── GameUIManager
│   └── GameManager
│
Player Prefab:
├── CircleRotator
│   ├── CharacterData
│   └── Weapon (child)
│
└── BallPhysics
    └── CharacterData
```

---

## Required Unity Packages

- **TextMesh Pro** (Built-in, Unity will prompt to import)
- **Input System** (For BallPhysics keyboard controls)
  - Install via Package Manager
  - Enable "Both" in Player Settings > Active Input Handling

---

## Summary

All scripts are interconnected through:
1. **GameManager** - Central state and data
2. **CharacterData** - Shared stat definitions
3. **Events** - GameManager UnityEvents for UI updates

The system is modular:
- UI scripts can be used independently
- Managers work together but fallback if missing
- Player scripts auto-initialize from CharacterData
