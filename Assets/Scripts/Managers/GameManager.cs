using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public enum GameState { CharacterSelect, Playing, RoundEnd, MatchEnd }
    public GameState currentState;

    public CharacterData selectedCharacterP1;
    public CharacterData selectedCharacterP2;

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
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Initialize events if null
            if (OnRoundEnd == null) OnRoundEnd = new UnityEvent<int>();
            if (OnMatchEnd == null) OnMatchEnd = new UnityEvent<int>();
            if (OnRoundStart == null) OnRoundStart = new UnityEvent();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ResetMatch()
    {
        // Reset all scores and round counters
        currentRound = 1;
        p1RoundsWon = 0;
        p2RoundsWon = 0;
        maxRounds = 5;
        currentState = GameState.CharacterSelect;
    }

    public void RoundWon(int playerNumber)
    {
        // Increment winner's score
        if (playerNumber == 1)
        {
            p1RoundsWon++;
        }
        else if (playerNumber == 2)
        {
            p2RoundsWon++;
        }

        // Update state
        currentState = GameState.RoundEnd;

        // Trigger round end event
        OnRoundEnd?.Invoke(playerNumber);

        // Check if match is over (first to 3 wins in best of 5)
        int roundsToWin = Mathf.CeilToInt(maxRounds / 2f);
        if (p1RoundsWon >= roundsToWin || p2RoundsWon >= roundsToWin)
        {
            // Match is over
            currentState = GameState.MatchEnd;
            OnMatchEnd?.Invoke(playerNumber);
        }
        else
        {
            // Continue to next round
            currentRound++;
        }
    }

}
