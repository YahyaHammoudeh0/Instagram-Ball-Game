using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "New Character", menuName = "Game/Character Data")]
public class CharacterData : ScriptableObject
{
    public string characterName;
    public GameObject characterPrefab;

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