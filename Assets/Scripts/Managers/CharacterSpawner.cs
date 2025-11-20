using UnityEngine;

public class CharacterSpawner : MonoBehaviour
{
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
        if (GameManager.Instance == null)
        {
            Debug.LogError("CharacterSpawner: GameManager instance not found!");
            return;
        }

        CharacterData p1Data = GameManager.Instance.selectedCharacterP1;
        CharacterData p2Data = GameManager.Instance.selectedCharacterP2;

        if (p1Data == null || p2Data == null)
        {
            Debug.LogError("CharacterSpawner: Character data not set in GameManager!");
            return;
        }

        // Spawn P1
        if (p1Data.characterPrefab != null)
        {
            p1Instance = Instantiate(p1Data.characterPrefab, p1SpawnPoint.position, Quaternion.identity);
            p1Instance.name = "Player1_" + p1Data.characterName;
            SetupCharacter(p1Instance, p1Data, 1);
        }
        else
        {
            Debug.LogError("CharacterSpawner: P1 character prefab is null!");
        }

        // Spawn P2
        if (p2Data.characterPrefab != null)
        {
            p2Instance = Instantiate(p2Data.characterPrefab, p2SpawnPoint.position, Quaternion.identity);
            p2Instance.name = "Player2_" + p2Data.characterName;
            SetupCharacter(p2Instance, p2Data, 2);
        }
        else
        {
            Debug.LogError("CharacterSpawner: P2 character prefab is null!");
        }
    }

    void SetupCharacter(GameObject character, CharacterData data, int playerNum)
    {
        // Set CharacterData and player number on CircleRotator
        CircleRotator rotator = character.GetComponent<CircleRotator>();
        if (rotator != null)
        {
            rotator.characterData = data;
            rotator.playerNumber = playerNum;
        }
        else
        {
            Debug.LogError($"CharacterSpawner: CircleRotator not found on {character.name}");
        }

        // Set CharacterData and player number on BallPhysics
        BallPhysics physics = character.GetComponent<BallPhysics>();
        if (physics != null)
        {
            physics.characterData = data;
            physics.playerNumber = playerNum;
        }
        else
        {
            Debug.LogError($"CharacterSpawner: BallPhysics not found on {character.name}");
        }

        // Set color from character data
        SpriteRenderer spriteRenderer = character.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.color = data.characterColor;
        }
    }

    public void RespawnCharacters()
    {
        // Reset positions
        if (p1Instance != null && p1SpawnPoint != null)
        {
            p1Instance.transform.position = p1SpawnPoint.position;
            CircleRotator p1Rotator = p1Instance.GetComponent<CircleRotator>();
            if (p1Rotator != null)
            {
                p1Rotator.ResetPlayer();
            }
        }

        if (p2Instance != null && p2SpawnPoint != null)
        {
            p2Instance.transform.position = p2SpawnPoint.position;
            CircleRotator p2Rotator = p2Instance.GetComponent<CircleRotator>();
            if (p2Rotator != null)
            {
                p2Rotator.ResetPlayer();
            }
        }
    }

    public GameObject GetPlayer1Instance() => p1Instance;
    public GameObject GetPlayer2Instance() => p2Instance;
}
