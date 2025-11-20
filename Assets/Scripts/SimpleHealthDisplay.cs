using UnityEngine;
using TMPro;

public class SimpleHealthDisplay : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CircleRotator circleRotator;

    [Header("Display Settings")]
    [SerializeField] private bool showMaxHealth = false;
    [SerializeField] private Color normalColor = Color.black;
    [SerializeField] private Color lowHealthColor = Color.red;
    [SerializeField] private float lowHealthThreshold = 0.3f;
    [SerializeField] private float fontSize = 3f;
    [SerializeField] private Vector3 textOffset = Vector3.zero;

    private GameObject textObject;
    private TextMeshPro healthText;

    void Start()
    {
        // Get CircleRotator from this GameObject
        if (circleRotator == null)
        {
            circleRotator = GetComponent<CircleRotator>();
            if (circleRotator == null)
            {
                Debug.LogError("SimpleHealthDisplay: No CircleRotator found! Add this script to the same GameObject as CircleRotator.");
                enabled = false;
                return;
            }
        }

        CreateHealthText();
    }

    void CreateHealthText()
    {
        textObject = new GameObject($"{gameObject.name}_HealthText");

        healthText = textObject.AddComponent<TextMeshPro>();

        // Configure the text
        healthText.fontSize = fontSize;
        healthText.alignment = TextAlignmentOptions.Center;
        healthText.color = normalColor;
        healthText.text = circleRotator.GetHealth().ToString();

        // Set sorting to render on top
        var meshRenderer = healthText.GetComponent<MeshRenderer>();
        meshRenderer.sortingLayerName = "Default";
        meshRenderer.sortingOrder = 100; // Very high to render on top of everything

        // Position it at the circle's position
        textObject.transform.position = transform.position + textOffset;

        Debug.Log($"SimpleHealthDisplay: Created health text for {gameObject.name}");
    }

    void Update()
    {
        if (circleRotator == null || healthText == null)
            return;

        // Don't update anything if dead
        if (circleRotator.IsDead())
        {
            if (textObject != null && textObject.activeSelf)
            {
                textObject.SetActive(false);
            }
            return;
        }

        UpdateHealthDisplay();
        UpdateTextPosition();
    }

    private void UpdateTextPosition()
    {
        // Keep text positioned at circle center, but don't make it a child
        if (textObject != null)
        {
            textObject.transform.position = transform.position + textOffset;
            textObject.transform.rotation = Quaternion.identity; // Always upright
        }
    }

    private void UpdateHealthDisplay()
    {
        // Check if dead FIRST - hide text and return early
        if (circleRotator.IsDead())
        {
            if (textObject != null && textObject.activeSelf)
            {
                textObject.SetActive(false);
            }
            return; // Don't update text if dead
        }

        float currentHealth = circleRotator.GetHealth();
        float maxHealth = circleRotator.GetMaxHealth();

        // Update text
        if (showMaxHealth)
        {
            healthText.text = $"{Mathf.CeilToInt(currentHealth)}";
        }
        else
        {
            healthText.text = Mathf.CeilToInt(currentHealth).ToString();
        }

        // Update color based on health percentage
        float healthPercentage = currentHealth / maxHealth;
        healthText.color = healthPercentage <= lowHealthThreshold
            ? Color.Lerp(lowHealthColor, normalColor, healthPercentage / lowHealthThreshold)
            : normalColor;
    }

    void OnDestroy()
    {
        // Clean up the text object when circle is destroyed
        if (textObject != null)
        {
            Destroy(textObject);
        }
    }
}
