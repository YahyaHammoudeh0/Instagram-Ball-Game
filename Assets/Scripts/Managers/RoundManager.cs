using UnityEngine;
using System.Collections;


public class RoundManager : MonoBehaviour
{
    public float respawnDelay = 3f;
    public CharacterSpawner characterSpawner; // Optional - for respawning via spawner

    private CircleRotator player1;
    private CircleRotator player2;
    private bool roundInProgress = true;

    void Start()
    {
        // Find all players in the scene
        CircleRotator[] players = FindObjectsOfType<CircleRotator>();

        if (players.Length >= 2)
        {
            player1 = players[0];
            player2 = players[1];

            // Subscribe to death events
            player1.OnPlayerDied += OnPlayerDied;
            player2.OnPlayerDied += OnPlayerDied;
        }
        else
        {
            Debug.LogError("RoundManager: Could not find 2 CircleRotator objects in the scene!");
        }
    }

    void OnPlayerDied(CircleRotator deadPlayer)
    {
        if (!roundInProgress) return; // Prevent multiple calls

        roundInProgress = false;

        // Determine winner
        int winnerNumber = (deadPlayer == player1) ? 2 : 1;

        // Notify GameManager
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RoundWon(winnerNumber);

            // Check if match is over
            if (GameManager.Instance.currentState == GameManager.GameState.MatchEnd)
            {
                Debug.Log("Match ended! No respawn.");
                return; // Don't respawn if match is over
            }
        }

        // Start respawn sequence for next round
        StartCoroutine(RespawnSequence());
    }

    IEnumerator RespawnSequence()
    {
        // Wait respawnDelay seconds (for round winner display)
        yield return new WaitForSeconds(respawnDelay);

        // Respawn players
        if (characterSpawner != null)
        {
            // Use CharacterSpawner if available
            characterSpawner.RespawnCharacters();
        }
        else
        {
            // Fallback to direct reset
            if (player1 != null) player1.ResetPlayer();
            if (player2 != null) player2.ResetPlayer();
        }

        // Trigger round start event
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnRoundStart?.Invoke();
            GameManager.Instance.currentState = GameManager.GameState.Playing;
        }

        // Mark round as in progress
        roundInProgress = true;

        Debug.Log($"Round {GameManager.Instance?.currentRound} started!");
    }
}