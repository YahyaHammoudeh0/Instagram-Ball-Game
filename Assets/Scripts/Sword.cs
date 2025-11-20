using UnityEngine;

public class Sword : Weapon
{
    [Header("Sword Specific Settings")]
    [SerializeField] private float baseDamage = 1f;
    [SerializeField] private float damageIncreasePerHit = 1f;

    [Header("Visual Settings")]
    [SerializeField] private Color baseColor = Color.white;
    [SerializeField] private Color maxRedColor = Color.red;
    [SerializeField] private bool enableColorChange = true;
    [SerializeField] private int maxHitsForFullRed = 14; // 1+2+3+...+14 = 105 damage (kills 100 HP)

    private float currentDamage;
    private int hitCount = 0;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        currentDamage = baseDamage;

        // Get sprite renderer for color changing
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            Debug.LogWarning("Sword: No SpriteRenderer found. Color changing will be disabled.");
            enableColorChange = false;
        }
        else if (enableColorChange)
        {
            // Set initial color
            spriteRenderer.color = baseColor;
        }
    }

    protected override void OnHitCircle(CircleRotator rotator, Collider2D collider)
    {
        if (rotator == null) return;

        // Don't damage our own rotator
        if (rotator == owningRotator) return;

        // Calculate scaled knockback based on current damage
        float damageMultiplier = currentDamage / baseDamage;
        float scaledBounceForce = bounceForce * damageMultiplier;

        // Apply scaled bounce force
        Rigidbody2D rb = rotator.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            Vector2 bounceDirection = (rotator.transform.position - transform.position).normalized;
            rb.AddForce(bounceDirection * scaledBounceForce, ForceMode2D.Impulse);
        }

        // Apply speed boost (from base class behavior)
        rotator.IncreaseSpeed(speedBoostAmount);

        // Deal damage to the circle
        rotator.TakeDamage(currentDamage);

        // Increase damage for next hit (additive)
        hitCount++;
        currentDamage = baseDamage + (damageIncreasePerHit * hitCount);

        // Update sword color based on hit count
        UpdateSwordColor();

        Debug.Log($"Sword dealt {currentDamage} damage (Hit #{hitCount}). Knockback: {scaledBounceForce:F1} ({damageMultiplier:F2}x)");
    }

    private void UpdateSwordColor()
    {
        if (!enableColorChange || spriteRenderer == null)
            return;

        // Calculate color based on hit count progression
        float hitPercentage = (float)hitCount / maxHitsForFullRed;
        hitPercentage = Mathf.Clamp01(hitPercentage);

        // Lerp from base color to max red color
        spriteRenderer.color = Color.Lerp(baseColor, maxRedColor, hitPercentage);
    }

    protected override void OnHitWeapon(Weapon other, Collider2D collider)
    {
        // TODO: Implement sword-specific clashing behavior here
        // This is called when this sword hits another weapon
        // You can add special effects, sounds, damage calculations, etc.
    }

    public float GetCurrentDamage() => currentDamage;
    public int GetHitCount() => hitCount;

    // Optional: Reset damage on certain conditions
    public void ResetDamage()
    {
        currentDamage = baseDamage;
        hitCount = 0;
        UpdateSwordColor(); // Reset color as well
        Debug.Log("Sword damage reset to base value");
    }
}
