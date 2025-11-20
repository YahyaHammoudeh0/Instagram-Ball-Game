using UnityEngine;
using TMPro;

public class CharacterStatDisplay : MonoBehaviour
{
    public GameObject statRowPrefab; // TextMeshPro prefab for displaying stats
    public Transform statContainer;

    public void DisplayStats(CharacterData character)
    {
        if (character == null || statContainer == null)
        {
            return;
        }

        // Clear existing stats
        foreach (Transform child in statContainer)
        {
            Destroy(child.gameObject);
        }

        // Display base stats
        CreateStatRow("Health", character.baseHealth.ToString("F0"));
        CreateStatRow("Damage", character.baseDamage.ToString("F0"));
        CreateStatRow("Rotation Speed", character.baseRotationSpeed.ToString("F0"));
        CreateStatRow("Movement Speed", character.baseMovementSpeed.ToString("F1"));

        // Display unique stats
        if (character.uniqueStats != null)
        {
            foreach (CharacterStat stat in character.uniqueStats)
            {
                CreateStatRow(stat.statName, stat.statValue);
            }
        }
    }

    void CreateStatRow(string statName, string statValue)
    {
        if (statRowPrefab == null || statContainer == null)
        {
            return;
        }

        GameObject statRow = Instantiate(statRowPrefab, statContainer);

        // Try to find TextMeshPro components to set the text
        TextMeshProUGUI[] texts = statRow.GetComponentsInChildren<TextMeshProUGUI>();

        if (texts.Length >= 2)
        {
            // Assuming first text is for name, second for value
            texts[0].text = statName;
            texts[1].text = statValue;
        }
        else if (texts.Length == 1)
        {
            // If only one text component, combine them
            texts[0].text = $"{statName}: {statValue}";
        }
        else
        {
            // Fallback: try to get single TextMeshPro on the row itself
            TextMeshProUGUI singleText = statRow.GetComponent<TextMeshProUGUI>();
            if (singleText != null)
            {
                singleText.text = $"{statName}: {statValue}";
            }
        }
    }
}
