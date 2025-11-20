# Instagram Ball Game - UI System Implementation Plan

## Overview
Create a complete UI system with character selection, best-of-5 round management, automatic player configuration, and score tracking.

---

## Phase 1: Data Architecture

### 1.1 Create CharacterData ScriptableObject
**File:** `Assets/Scripts/Data/CharacterData.cs`

```csharp
    [CreateAssetMenu(fileName = "New Character", menuName = "Game/Character Data")]
public class CharacterData : ScriptableObject
{
    public string characterName;
    public GameObject weaponPrefab;

    // Base stats
    public float baseHealth = 100f;
    public float baseRotationSpeed = 100f;
    public float baseDamage = 10f;
    public float baseMovementSpeed = 10f;

    // Visual
    public Sprite characterIcon;
    public Color characterColor = Color.white;

    // Expandable unique stats
    public List<CharacterStat> uniqueStats = new List<CharacterStat>();
}

[System.Serializable]
public class CharacterStat
{
    public string statName;
    public string statValue;
    public string statDescription;
}
```

**To Do:**
- Create the script
- Create folder: `Assets/CharacterData/`
- Right-click → Create → Game → Character Data to make character assets
- Create 4-6 test characters with different weapons

---

### 1.2 Create GameManager Singleton
**File:** `Assets/Scripts/Managers/GameManager.cs`

```csharp
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    // Game state
    public enum GameState { CharacterSelect, Playing, RoundEnd, MatchEnd }
    public GameState currentState;

    // Selected characters
    public CharacterData selectedCharacterP1;
    public CharacterData selectedCharacterP2;

    // Match tracking
    public int currentRound = 1;
    public int p1RoundsWon = 0;
    public int p2RoundsWon = 0;
    public int maxRounds = 5;

    // Events
    public UnityEvent<int> OnRoundEnd; // parameter: winning player number
    public UnityEvent<int> OnMatchEnd; // parameter: winning player number
    public UnityEvent OnRoundStart;

    void Awake()
    {
        // Singleton pattern + DontDestroyOnLoad
    }

    public void ResetMatch()
    {
        // Reset all scores and round counters
    }

    public void RoundWon(int playerNumber)
    {
        // Increment winner's score, check if match is over
    }
}
```

**To Do:**
- Implement singleton pattern
- Add DontDestroyOnLoad so it persists between scenes
- Implement RoundWon logic (check if someone won best of 5)

---

### 1.3 Create RoundManager
**File:** `Assets/Scripts/Managers/RoundManager.cs`

```csharp
public class RoundManager : MonoBehaviour
{
    public float respawnDelay = 3f;

    private CircleRotator player1;
    private CircleRotator player2;

    void Start()
    {
        // Find players, subscribe to death events
    }

    void OnPlayerDied(CircleRotator deadPlayer)
    {
        // Determine winner
        // Call GameManager.Instance.RoundWon(winnerNumber)
        // Start respawn coroutine
    }

    IEnumerator RespawnSequence()
    {
        // Wait respawnDelay seconds
        // Reset both players
        // Trigger countdown (3, 2, 1, FIGHT!)
        // Resume game
    }
}
```

**To Do:**
- Add death event to CircleRotator (see Phase 4.1)
- Implement player detection logic
- Create respawn functionality

---

## Phase 2: Character Select Screen

### 2.1 Create Character Select Scene
**File:** `Assets/Scenes/CharacterSelect.unity`

**Scene Hierarchy:**
```
CharacterSelect
├── Canvas
│   ├── Title (TextMeshPro)
│   ├── P1SelectPanel
│   │   ├── Label "PLAYER 1"
│   │   ├── CharacterGrid (Vertical/Grid Layout)
│   │   │   └── CharacterButton (prefab) x N
│   │   ├── CharacterPreview (Image)
│   │   ├── StatsPanel
│   │   └── ReadyButton
│   ├── P2SelectPanel (same structure)
│   └── StartGameButton
└── CharacterSelectManager (empty GameObject with script)
```

**To Do:**
- Create new scene
- Set up Canvas (Screen Space - Overlay)
- Create UI layout (split screen for P1/P2)
- Use Layout Groups for organization

---

### 2.2 Create CharacterSelectUI Manager
**File:** `Assets/Scripts/UI/CharacterSelectUI.cs`

```csharp
public class CharacterSelectUI : MonoBehaviour
{
    public PlayerSelectionPanel p1Panel;
    public PlayerSelectionPanel p2Panel;
    public Button startGameButton;

    void Start()
    {
        startGameButton.interactable = false;
        // Subscribe to player ready events
    }

    void CheckBothReady()
    {
        // Enable start button if both players ready
    }

    public void OnStartGame()
    {
        // Save selections to GameManager
        // Load Game scene
    }
}
```

---

### 2.3 Create PlayerSelectionPanel
**File:** `Assets/Scripts/UI/PlayerSelectionPanel.cs`

```csharp
public class PlayerSelectionPanel : MonoBehaviour
{
    public int playerNumber; // 1 or 2
    public CharacterData[] availableCharacters;

    public Transform characterButtonParent;
    public GameObject characterButtonPrefab;

    public Image characterPreview;
    public CharacterStatDisplay statDisplay;
    public Button readyButton;

    private CharacterData selectedCharacter;
    private bool isReady = false;

    public UnityEvent OnPlayerReady;

    void Start()
    {
        // Load all CharacterData from Resources
        // Create button for each character
        // Set up ready button
    }

    public void SelectCharacter(CharacterData character)
    {
        selectedCharacter = character;
        // Update preview and stats
    }

    public void ToggleReady()
    {
        isReady = !isReady;
        // Lock character selection
        // Notify CharacterSelectUI
    }
}
```

**To Do:**
- Create character button prefab with Image + Button components
- Load characters from Resources folder or assign in inspector
- Handle selection highlighting

---

### 2.4 Create CharacterStatDisplay
**File:** `Assets/Scripts/UI/CharacterStatDisplay.cs`

```csharp
public class CharacterStatDisplay : MonoBehaviour
{
    public GameObject statRowPrefab; // TextMeshPro with name: value format
    public Transform statContainer;

    public void DisplayStats(CharacterData character)
    {
        // Clear existing stats
        // Show: Damage, Rotation Speed, Movement Speed
        // Add unique stats from character.uniqueStats
    }

    void CreateStatRow(string statName, string statValue)
    {
        // Instantiate prefab
        // Set text
    }
}
```

**To Do:**
- Create stat row prefab (horizontal layout with two text elements)
- Implement dynamic stat generation

---

## Phase 3: Game Scene UI

### 3.1 Update Game Scene
**File:** `Assets/Scenes/Game.unity` (rename from SampleScene)

**Add to Hierarchy:**
```
Game
├── Canvas
│   ├── ScoreDisplay (top-center)
│   │   ├── P1NameText
│   │   ├── ScoreText ("2 - 1")
│   │   ├── P2NameText
│   │   └── RoundText ("Round 3/5")
│   ├── RoundWinnerPopup (initially hidden)
│   │   └── WinnerText
│   └── MatchEndScreen (initially hidden)
│       ├── WinnerText
│       └── ReturnButton
└── GameUIManager (empty GameObject)
```

---

### 3.2 Create GameUIManager
**File:** `Assets/Scripts/UI/GameUIManager.cs`

```csharp
public class GameUIManager : MonoBehaviour
{
    // Score display
    public TextMeshProUGUI p1NameText;
    public TextMeshProUGUI p2NameText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI roundText;

    // Popups
    public GameObject roundWinnerPopup;
    public TextMeshProUGUI roundWinnerText;
    public GameObject matchEndScreen;
    public TextMeshProUGUI matchWinnerText;

    void Start()
    {
        // Subscribe to GameManager events
        // Initialize UI with character names
        UpdateScoreDisplay();
    }

    void UpdateScoreDisplay()
    {
        scoreText.text = $"{GameManager.Instance.p1RoundsWon} - {GameManager.Instance.p2RoundsWon}";
        roundText.text = $"Round {GameManager.Instance.currentRound}/{GameManager.Instance.maxRounds}";
    }

    public void ShowRoundWinner(int playerNumber)
    {
        // Show popup for 2-3 seconds
    }

    public void ShowMatchWinner(int playerNumber)
    {
        // Show match end screen
    }
}
```

---

## Phase 4: Character System Integration

### 4.1 Modify CircleRotator.cs
**Location:** `Assets/Scripts/CircleRotator.cs`

**Add these fields:**
```csharp
public CharacterData characterData;
public string characterName;
public UnityEvent<CircleRotator> OnDeath;
```

**Modify Start():**
```csharp
void Start()
{
    if (characterData != null)
    {
        maxHealth = characterData.baseHealth;
        currentHealth = maxHealth;
        baseRotationSpeed = characterData.baseRotationSpeed;
        currentRotationSpeed = baseRotationSpeed;
        characterName = characterData.characterName;
    }
}
```

**Modify Die():**
```csharp
public void Die()
{
    isDead = true;
    OnDeath?.Invoke(this);
    gameObject.SetActive(false);
}
```

**To Do:**
- Add UnityEvent using UnityEngine.Events
- Initialize stats from CharacterData if present
- Fire death event

---

### 4.2 Modify BallPhysics.cs
**Location:** `Assets/Scripts/BallPhysics.cs`

**Add these fields:**
```csharp
public int playerNumber; // 1 or 2
public CharacterData characterData;
```

**Modify Start():**
```csharp
void Start()
{
    // Existing code...

    // Auto-assign controls based on player number
    if (playerNumber == 1)
    {
        controls = PlayerControls.PlayerOne_AD;
    }
    else if (playerNumber == 2)
    {
        controls = PlayerControls.PlayerTwo_Arrows;
    }

    // Initialize movement from character data
    if (characterData != null)
    {
        maxSpeed = characterData.baseMovementSpeed;
    }
}
```

**To Do:**
- Remove manual inspector assignment of controls
- Set playerNumber in inspector or via CharacterSpawner

---

### 4.3 Create CharacterSpawner
**File:** `Assets/Scripts/Managers/CharacterSpawner.cs`

```csharp
public class CharacterSpawner : MonoBehaviour
{
    public GameObject characterPrefab; // Generic ball prefab
    public Transform p1SpawnPoint;
    public Transform p2SpawnPoint;

    private GameObject p1Instance;
    private GameObject p2Instance;

    void Start()
    {
        SpawnCharacters();
    }

    public void SpawnCharacters()
    {
        // Get selected characters from GameManager
        CharacterData p1Data = GameManager.Instance.selectedCharacterP1;
        CharacterData p2Data = GameManager.Instance.selectedCharacterP2;

        // Spawn P1
        p1Instance = Instantiate(characterPrefab, p1SpawnPoint.position, Quaternion.identity);
        SetupCharacter(p1Instance, p1Data, 1);

        // Spawn P2
        p2Instance = Instantiate(characterPrefab, p2SpawnPoint.position, Quaternion.identity);
        SetupCharacter(p2Instance, p2Data, 2);
    }

    void SetupCharacter(GameObject character, CharacterData data, int playerNum)
    {
        // Set CharacterData
        character.GetComponent<CircleRotator>().characterData = data;
        character.GetComponent<BallPhysics>().characterData = data;
        character.GetComponent<BallPhysics>().playerNumber = playerNum;

        // Instantiate weapon from data.weaponPrefab
        GameObject weapon = Instantiate(data.weaponPrefab, character.transform);
        character.GetComponent<CircleRotator>().weaponTransform = weapon.transform;

        // Set color
        character.GetComponent<SpriteRenderer>().color = data.characterColor;
    }

    public void RespawnCharacters()
    {
        // Reset positions
        // Reset health and states
        // Re-enable GameObjects
    }
}
```

**To Do:**
- Create empty GameObjects for spawn points
- Implement respawn logic
- Handle weapon instantiation

---

## Phase 5: Scene Flow & Loading

### 5.1 Scene Management
**File:** `Assets/Scripts/Managers/SceneController.cs` (optional helper)

**To Do:**
- Add scenes to Build Settings (File → Build Settings)
  - CharacterSelect (index 0)
  - Game (index 1)
- Use `SceneManager.LoadScene("GameScene")` to transition
- Ensure GameManager persists with DontDestroyOnLoad

---

## Phase 6: Testing Checklist

### Character Select
- [ ] Can select different characters for P1 and P2
- [ ] Stats display correctly for each character
- [ ] Unique stats show properly
- [ ] Both players must ready before START appears
- [ ] Clicking START loads game scene

### Game Scene
- [ ] Correct characters spawn with correct weapons
- [ ] P1 uses A/D, P2 uses arrows (automatic)
- [ ] Character names appear in UI
- [ ] Score displays at top
- [ ] When player dies, round ends
- [ ] Winner gets point, score updates
- [ ] Characters respawn after delay
- [ ] After 3 wins, match ends
- [ ] Match winner screen appears
- [ ] Can return to character select

---

## File Creation Order (Recommended)

1. **Data layer:** CharacterData.cs, CharacterStat.cs
2. **Create test characters:** 4-6 ScriptableObjects
3. **GameManager:** Singleton with basic state tracking
4. **Character Select UI:** Scene → PlayerSelectionPanel → CharacterStatDisplay
5. **Game UI:** GameUIManager and HUD elements
6. **Integration:** Modify CircleRotator and BallPhysics
7. **Spawning:** CharacterSpawner script
8. **Round logic:** RoundManager with respawn
9. **Testing:** End-to-end flow

---

## Quick Reference: Key Connections

| System | Connects To | Purpose |
|--------|-------------|---------|
| CharacterData SO | All character scripts | Defines stats |
| GameManager | All scenes | Persists selections & scores |
| PlayerSelectionPanel | CharacterData | Displays character info |
| CharacterSpawner | GameManager + CharacterData | Creates players in game |
| RoundManager | GameManager | Handles round lifecycle |
| CircleRotator.OnDeath | RoundManager | Triggers round end |
| GameUIManager | GameManager events | Updates HUD |

---

## Optional Enhancements (Future)
- Main menu scene before character select
- Pause menu during game
- Settings (volume, difficulty)
- Countdown timer ("3, 2, 1, FIGHT!")
- Damage numbers floating on hit
- Hit combo display
- Character unlock system
- Local profile saving

---

Good luck with implementation! Start with the data layer and work your way up through UI. Test each phase before moving to the next.
