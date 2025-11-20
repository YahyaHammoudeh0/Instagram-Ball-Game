# UI Setup Guide

Complete step-by-step guide to set up the UI system in Unity.

## Prerequisites
- All scripts are created in `Assets/Scripts/`
- Unity project is open
- TextMeshPro package is imported (if not, Unity will prompt you)

---

## Part 1: Create Character Data

### 1.1 Create CharacterData Folder
1. In Project window, create: `Assets/Resources/CharacterData/`
2. The "Resources" folder name is important for runtime loading

### 1.2 Create Test Characters
1. Right-click in `CharacterData/` folder
2. Select `Create > Game > Character Data`
3. Name it "TestCharacter1"
4. In Inspector, set:
   - Character Name: "Fighter"
   - Base Health: 100
   - Base Rotation Speed: 100
   - Base Damage: 10
   - Base Movement Speed: 10
   - Character Color: Red
5. Repeat to create "TestCharacter2" with different name and blue color

**Note:** Leave `characterPrefab` empty for now. We'll create these after the scenes.

---

## Part 2: Setup GameManager

### 2.1 Create GameManager GameObject
1. In any scene (or create a "Persistent" scene)
2. Create Empty GameObject named "GameManager"
3. Add Component: `GameManager` script
4. Leave Inspector values as default

**Important:** GameManager persists between scenes (DontDestroyOnLoad), so you only need one instance.

---

## Part 3: Character Select Scene

### 3.1 Create New Scene
1. `File > New Scene` (or save current)
2. Save as: `Assets/Scenes/CharacterSelect.unity`

### 3.2 Create UI Canvas
1. `GameObject > UI > Canvas`
2. Canvas settings:
   - Render Mode: Screen Space - Overlay
   - Canvas Scaler: Scale With Screen Size
   - Reference Resolution: 1920x1080

### 3.3 Create Title
1. Right-click Canvas > `UI > Text - TextMeshPro`
2. Name: "TitleText"
3. Set text: "CHARACTER SELECT"
4. Position at top center
5. Font size: 72

### 3.4 Create Character Button Prefab
1. Create: `Assets/Prefabs/UI/` folder
2. Right-click UI folder > `Create > Folder` > Name: "Prefabs"
3. In Hierarchy, right-click Canvas > `UI > Button - TextMeshPro`
4. Name: "CharacterButton"
5. Resize to 150x150
6. Delete or modify child "Text" to show character name
7. Drag from Hierarchy to `Assets/Prefabs/UI/` to create prefab
8. Delete from Hierarchy

### 3.5 Create Stat Row Prefab
1. In Hierarchy, right-click Canvas > `UI > Panel`
2. Name: "StatRow"
3. Add two TextMeshPro children:
   - "StatName" (left-aligned)
   - "StatValue" (right-aligned)
4. Use Horizontal Layout Group if desired
5. Drag to `Assets/Prefabs/UI/StatRow`
6. Delete from Hierarchy

### 3.6 Create Player 1 Selection Panel
1. Right-click Canvas > `UI > Panel`
2. Name: "P1Panel"
3. Position: Left side of screen
4. Add Component: `PlayerSelectionPanel` script
5. In Inspector:
   - Player Number: 1
6. Create child UI elements:
   - Panel named "CharacterButtonContainer" (for buttons)
   - Image named "CharacterPreview"
   - TextMeshPro named "CharacterName"
   - Panel named "StatsContainer"
   - Button named "ReadyButton" with "READY" text
7. In PlayerSelectionPanel Inspector, assign:
   - Character Button Parent: CharacterButtonContainer transform
   - Character Button Prefab: CharacterButton prefab
   - Character Preview: CharacterPreview image
   - Character Name Text: CharacterName TextMeshPro
   - Ready Button: ReadyButton button
   - Ready Button Text: ReadyButton's TextMeshPro child

### 3.7 Create CharacterStatDisplay
1. Select StatsContainer panel
2. Add Component: `CharacterStatDisplay`
3. In Inspector:
   - Stat Row Prefab: StatRow prefab
   - Stat Container: StatsContainer transform

### 3.8 Setup PlayerSelectionPanel Reference
1. Select P1Panel
2. In PlayerSelectionPanel Inspector:
   - Stat Display: StatsContainer's CharacterStatDisplay component

### 3.9 Create Player 2 Selection Panel
1. Duplicate P1Panel (Ctrl+D)
2. Rename to "P2Panel"
3. Position: Right side of screen
4. In PlayerSelectionPanel component:
   - Change Player Number to: 2

### 3.10 Create Start Button
1. Right-click Canvas > `UI > Button - TextMeshPro`
2. Name: "StartButton"
3. Position: Bottom center
4. Text: "START GAME"
5. Make it large and prominent

### 3.11 Setup CharacterSelectUI Manager
1. Create Empty GameObject under Canvas: "CharacterSelectUI"
2. Add Component: `CharacterSelectUI` script
3. In Inspector assign:
   - P1 Panel: P1Panel's PlayerSelectionPanel
   - P2 Panel: P2Panel's PlayerSelectionPanel
   - Start Game Button: StartButton
   - Game Scene Name: "Game"

---

## Part 4: Game Scene

### 4.1 Create Game Scene
1. `File > New Scene`
2. Save as: `Assets/Scenes/Game.unity`

### 4.2 Setup Spawn Points
1. Create Empty GameObject: "P1SpawnPoint"
   - Position: (-5, 2, 0)
2. Create Empty GameObject: "P2SpawnPoint"
   - Position: (5, 2, 0)

### 4.3 Create CharacterSpawner
1. Create Empty GameObject: "CharacterSpawner"
2. Add Component: `CharacterSpawner` script
3. In Inspector:
   - P1 Spawn Point: P1SpawnPoint transform
   - P2 Spawn Point: P2SpawnPoint transform

### 4.4 Create RoundManager
1. Create Empty GameObject: "RoundManager"
2. Add Component: `RoundManager` script
3. In Inspector:
   - Respawn Delay: 3
   - Character Spawner: CharacterSpawner component

### 4.5 Create Game UI Canvas
1. `GameObject > UI > Canvas`
2. Canvas settings same as before

### 4.6 Create HUD Elements
1. Under Canvas, create:
   - **Top Left Corner:**
     - TextMeshPro: "P1NameText" (e.g., "PLAYER 1")
   - **Top Right Corner:**
     - TextMeshPro: "P2NameText" (e.g., "PLAYER 2")
   - **Top Center:**
     - TextMeshPro: "ScoreText" (e.g., "0 - 0")
     - TextMeshPro: "RoundText" (e.g., "Round 1/5")

### 4.7 Create Round Winner Popup
1. Right-click Canvas > `UI > Panel`
2. Name: "RoundWinnerPopup"
3. Set background color with some transparency
4. Add child TextMeshPro: "RoundWinnerText"
   - Text: "PLAYER WINS ROUND!"
   - Font size: 48
   - Center aligned
5. **Important:** Disable RoundWinnerPopup GameObject

### 4.8 Create Match End Screen
1. Right-click Canvas > `UI > Panel`
2. Name: "MatchEndScreen"
3. Set background to dark semi-transparent
4. Add children:
   - TextMeshPro: "MatchWinnerText"
     - Text: "PLAYER WINS THE MATCH!"
     - Font size: 72
   - Button: "RematchButton" with text "REMATCH"
   - Button: "BackToSelectButton" with text "BACK TO SELECT"
5. **Important:** Disable MatchEndScreen GameObject

### 4.9 Setup GameUIManager
1. Create Empty GameObject under Canvas: "GameUIManager"
2. Add Component: `GameUIManager` script
3. In Inspector assign:
   - P1 Name Text: P1NameText
   - P2 Name Text: P2NameText
   - Score Text: ScoreText
   - Round Text: RoundText
   - Round Winner Popup: RoundWinnerPopup panel
   - Round Winner Text: RoundWinnerText TextMeshPro
   - Round Winner Display Time: 2
   - Match End Screen: MatchEndScreen panel
   - Match Winner Text: MatchWinnerText TextMeshPro
   - Character Select Scene Name: "CharacterSelect"

### 4.10 Connect Match End Buttons
1. Select RematchButton
2. In Button component, add OnClick event:
   - Target: GameUIManager
   - Function: `GameUIManager.RematchSameCharacters`
3. Select BackToSelectButton
4. In Button component, add OnClick event:
   - Target: GameUIManager
   - Function: `GameUIManager.ReturnToCharacterSelect`

---

## Part 5: Build Settings

### 5.1 Add Scenes to Build
1. `File > Build Settings`
2. Click "Add Open Scenes" while CharacterSelect is open
3. Switch to Game scene and add it too
4. Ensure order is:
   - 0: CharacterSelect
   - 1: Game

---

## Part 6: Create Character Prefabs

### 6.1 Create Base Character Prefab
1. In Game scene, create a new GameObject: "Player"
2. Add components:
   - Sprite Renderer (set a circle sprite)
   - Rigidbody2D (Gravity Scale: 1, Linear Drag: 1)
   - Circle Collider 2D
   - `CircleRotator` script
   - `BallPhysics` script
3. Create child GameObject: "Weapon"
   - Position slightly away from center
   - Add Sprite Renderer
   - Add Collider2D (set as Trigger)
   - Add your weapon script (e.g., Scythe, Hammer, etc.)
4. In CircleRotator Inspector:
   - Weapon Transform: Weapon transform
5. Drag Player to `Assets/Prefabs/` to create prefab
6. Name it "FighterCharacter"

### 6.2 Create Second Character
1. Duplicate the prefab
2. Name it "BrawlerCharacter"
3. Modify visuals (different color, size, etc.)

### 6.3 Link Prefabs to CharacterData
1. Open TestCharacter1 ScriptableObject
2. Drag FighterCharacter prefab to "Character Prefab" field
3. Open TestCharacter2
4. Drag BrawlerCharacter prefab to "Character Prefab" field

---

## Part 7: Testing

### 7.1 Test Character Select
1. Play CharacterSelect scene
2. Both players should see character buttons
3. Click a character to select
4. Click READY for both players
5. START button should become enabled
6. Click START

### 7.2 Test Game Flow
1. Game scene should load
2. Characters should spawn at spawn points with correct colors
3. Fight until one dies
4. Round winner popup should appear
5. After 3 seconds, players respawn
6. Play until one player wins 3 rounds
7. Match end screen should appear
8. Test REMATCH and BACK TO SELECT buttons

---

## Common Issues

### Characters not spawning
- Check GameManager has character selections
- Verify CharacterData has prefab assigned
- Check spawn points are assigned in CharacterSpawner

### UI not showing
- Check Canvas is present
- Verify UI elements aren't disabled
- Check Canvas Scaler settings

### Events not firing
- GameManager UnityEvents are initialized in Awake
- Check GameUIManager subscribed in Start
- Verify GameManager exists in scene

### Player controls not working
- BallPhysics auto-assigns controls based on playerNumber
- Make sure Input System package is installed

---

## Summary

You now have:
- ✅ Character selection screen with stat display
- ✅ Dynamic character spawning
- ✅ Round-based combat system
- ✅ Score tracking and match winner detection
- ✅ Automatic respawning between rounds
- ✅ Full UI flow from selection to match end

Next steps:
- Create actual weapon prefabs (Scythe, Hammer, etc.)
- Design character sprites
- Add sound effects
- Polish UI visuals
- Create more characters with unique stats
