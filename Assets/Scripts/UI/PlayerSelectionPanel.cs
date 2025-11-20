using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using TMPro;

[System.Serializable]
public class BoolEvent : UnityEvent<bool> { }

public class PlayerSelectionPanel : MonoBehaviour
{
    [Header("Player Settings")]
    public int playerNumber; // 1 or 2

    [Header("Character Selection")]
    public CharacterData[] availableCharacters;
    public Transform characterButtonParent;
    public GameObject characterButtonPrefab;

    [Header("Display")]
    public Image characterPreview;
    public TextMeshProUGUI characterNameText;
    public CharacterStatDisplay statDisplay;
    public Button readyButton;
    public TextMeshProUGUI readyButtonText;

    private CharacterData selectedCharacter;
    private bool isReady = false;
    private Button[] characterButtons;

    public BoolEvent OnPlayerReady = new BoolEvent();

    void Start()
    {
        // Load all CharacterData from Resources folder if not assigned
        if (availableCharacters == null || availableCharacters.Length == 0)
        {
            availableCharacters = Resources.LoadAll<CharacterData>("CharacterData");
        }

        // Create button for each character
        CreateCharacterButtons();

        // Set up ready button
        if (readyButton != null)
        {
            readyButton.onClick.AddListener(ToggleReady);
            UpdateReadyButtonText();
        }
    }

    void CreateCharacterButtons()
    {
        if (characterButtonParent == null || characterButtonPrefab == null)
        {
            Debug.LogError($"PlayerSelectionPanel (P{playerNumber}): Button parent or prefab not assigned!");
            return;
        }

        characterButtons = new Button[availableCharacters.Length];

        for (int i = 0; i < availableCharacters.Length; i++)
        {
            CharacterData character = availableCharacters[i];
            GameObject buttonObj = Instantiate(characterButtonPrefab, characterButtonParent);
            Button button = buttonObj.GetComponent<Button>();

            if (button != null)
            {
                characterButtons[i] = button;

                // Set button appearance
                Image buttonImage = button.GetComponent<Image>();
                if (buttonImage != null && character.characterIcon != null)
                {
                    buttonImage.sprite = character.characterIcon;
                }
                else if (buttonImage != null)
                {
                    buttonImage.color = character.characterColor;
                }

                // Add click listener
                int index = i; // Capture for closure
                button.onClick.AddListener(() => SelectCharacter(character, index));

                // Set button text if it has a TextMeshProUGUI child
                TextMeshProUGUI buttonText = buttonObj.GetComponentInChildren<TextMeshProUGUI>();
                if (buttonText != null)
                {
                    buttonText.text = character.characterName;
                }
            }
        }

        // Auto-select first character
        if (availableCharacters.Length > 0)
        {
            SelectCharacter(availableCharacters[0], 0);
        }
    }

    public void SelectCharacter(CharacterData character, int buttonIndex)
    {
        if (isReady) return; // Can't change while ready

        selectedCharacter = character;

        // Update preview
        if (characterPreview != null)
        {
            if (character.characterIcon != null)
            {
                characterPreview.sprite = character.characterIcon;
                characterPreview.color = Color.white;
            }
            else
            {
                characterPreview.sprite = null;
                characterPreview.color = character.characterColor;
            }
        }

        // Update character name
        if (characterNameText != null)
        {
            characterNameText.text = character.characterName;
        }

        // Update stats display
        if (statDisplay != null)
        {
            statDisplay.DisplayStats(character);
        }

        // Highlight selected button
        HighlightButton(buttonIndex);
    }

    void HighlightButton(int index)
    {
        if (characterButtons == null) return;

        for (int i = 0; i < characterButtons.Length; i++)
        {
            if (characterButtons[i] != null)
            {
                ColorBlock colors = characterButtons[i].colors;
                if (i == index)
                {
                    colors.normalColor = new Color(1f, 1f, 0.5f, 1f); // Highlighted
                }
                else
                {
                    colors.normalColor = Color.white;
                }
                characterButtons[i].colors = colors;
            }
        }
    }

    public void ToggleReady()
    {
        if (selectedCharacter == null)
        {
            Debug.LogWarning($"Player {playerNumber} tried to ready up without selecting a character!");
            return;
        }

        isReady = !isReady;

        // Lock/unlock character selection
        if (characterButtons != null)
        {
            foreach (Button btn in characterButtons)
            {
                if (btn != null)
                {
                    btn.interactable = !isReady;
                }
            }
        }

        UpdateReadyButtonText();

        // Notify CharacterSelectUI
        OnPlayerReady?.Invoke(isReady);
    }

    void UpdateReadyButtonText()
    {
        if (readyButtonText != null)
        {
            readyButtonText.text = isReady ? "CANCEL" : "READY";
        }
    }

    public CharacterData GetSelectedCharacter()
    {
        return selectedCharacter;
    }

    public bool IsReady()
    {
        return isReady;
    }
}
