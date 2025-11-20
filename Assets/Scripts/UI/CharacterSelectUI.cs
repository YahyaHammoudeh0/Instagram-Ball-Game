using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class CharacterSelectUI : MonoBehaviour
{
    public PlayerSelectionPanel p1Panel;
    public PlayerSelectionPanel p2Panel;
    public Button startGameButton;
    public string gameSceneName = "Game";

    private bool p1Ready = false;
    private bool p2Ready = false;

    void Start()
    {
        if (startGameButton != null)
        {
            startGameButton.interactable = false;
            startGameButton.onClick.AddListener(OnStartGame);
        }

        // Subscribe to player ready events
        if (p1Panel != null)
        {
            p1Panel.OnPlayerReady.AddListener(OnPlayer1Ready);
        }

        if (p2Panel != null)
        {
            p2Panel.OnPlayerReady.AddListener(OnPlayer2Ready);
        }
    }

    void OnPlayer1Ready(bool ready)
    {
        p1Ready = ready;
        CheckBothReady();
    }

    void OnPlayer2Ready(bool ready)
    {
        p2Ready = ready;
        CheckBothReady();
    }

    void CheckBothReady()
    {
        // Enable start button if both players ready
        if (startGameButton != null)
        {
            startGameButton.interactable = p1Ready && p2Ready;
        }
    }

    public void OnStartGame()
    {
        // Save selections to GameManager
        if (GameManager.Instance != null && p1Panel != null && p2Panel != null)
        {
            GameManager.Instance.selectedCharacterP1 = p1Panel.GetSelectedCharacter();
            GameManager.Instance.selectedCharacterP2 = p2Panel.GetSelectedCharacter();
            GameManager.Instance.currentState = GameManager.GameState.Playing;
            GameManager.Instance.ResetMatch();

            // Load Game scene
            SceneManager.LoadScene(gameSceneName);
        }
        else
        {
            Debug.LogError("CharacterSelectUI: GameManager or panels not found!");
        }
    }
}
