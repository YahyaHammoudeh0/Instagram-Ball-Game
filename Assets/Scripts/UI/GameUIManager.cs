using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class GameUIManager : MonoBehaviour
{
    [Header("Score Display")]
    public TextMeshProUGUI p1NameText;
    public TextMeshProUGUI p2NameText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI roundText;

    [Header("Popups")]
    public GameObject roundWinnerPopup;
    public TextMeshProUGUI roundWinnerText;
    public float roundWinnerDisplayTime = 2f;

    [Header("Match End Screen")]
    public GameObject matchEndScreen;
    public TextMeshProUGUI matchWinnerText;
    public string characterSelectSceneName = "CharacterSelect";

    void Start()
    {
        // Hide popups initially
        if (roundWinnerPopup != null)
        {
            roundWinnerPopup.SetActive(false);
        }

        if (matchEndScreen != null)
        {
            matchEndScreen.SetActive(false);
        }

        // Subscribe to GameManager events
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnRoundEnd.AddListener(ShowRoundWinner);
            GameManager.Instance.OnMatchEnd.AddListener(ShowMatchWinner);

            // Initialize UI with character names
            if (p1NameText != null && GameManager.Instance.selectedCharacterP1 != null)
            {
                p1NameText.text = GameManager.Instance.selectedCharacterP1.characterName;
            }

            if (p2NameText != null && GameManager.Instance.selectedCharacterP2 != null)
            {
                p2NameText.text = GameManager.Instance.selectedCharacterP2.characterName;
            }

            UpdateScoreDisplay();
        }
        else
        {
            Debug.LogError("GameUIManager: GameManager instance not found!");
        }
    }

    void UpdateScoreDisplay()
    {
        if (GameManager.Instance == null) return;

        if (scoreText != null)
        {
            scoreText.text = $"{GameManager.Instance.p1RoundsWon} - {GameManager.Instance.p2RoundsWon}";
        }

        if (roundText != null)
        {
            roundText.text = $"Round {GameManager.Instance.currentRound}/{GameManager.Instance.maxRounds}";
        }
    }

    public void ShowRoundWinner(int playerNumber)
    {
        UpdateScoreDisplay();

        if (roundWinnerPopup != null && roundWinnerText != null)
        {
            string playerName = playerNumber == 1 ?
                (GameManager.Instance.selectedCharacterP1?.characterName ?? "Player 1") :
                (GameManager.Instance.selectedCharacterP2?.characterName ?? "Player 2");

            roundWinnerText.text = $"{playerName} Wins Round {GameManager.Instance.currentRound - 1}!";
            StartCoroutine(ShowRoundWinnerCoroutine());
        }
    }

    IEnumerator ShowRoundWinnerCoroutine()
    {
        roundWinnerPopup.SetActive(true);
        yield return new WaitForSeconds(roundWinnerDisplayTime);
        roundWinnerPopup.SetActive(false);
    }

    public void ShowMatchWinner(int playerNumber)
    {
        UpdateScoreDisplay();

        if (matchEndScreen != null && matchWinnerText != null)
        {
            string playerName = playerNumber == 1 ?
                (GameManager.Instance.selectedCharacterP1?.characterName ?? "Player 1") :
                (GameManager.Instance.selectedCharacterP2?.characterName ?? "Player 2");

            matchWinnerText.text = $"{playerName} Wins the Match!\n\n{GameManager.Instance.p1RoundsWon} - {GameManager.Instance.p2RoundsWon}";
            matchEndScreen.SetActive(true);
        }
    }

    public void ReturnToCharacterSelect()
    {
        SceneManager.LoadScene(characterSelectSceneName);
    }

    public void RematchSameCharacters()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetMatch();
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
