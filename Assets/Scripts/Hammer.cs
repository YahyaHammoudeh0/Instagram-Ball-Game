using UnityEngine;

public class Hammer : Weapon
{
    [Header("Hammer Settings")]
    [SerializeField] private float mass = 5f; // Mass of the hammer
    [SerializeField] private float velocityMultiplier = 0.1f; // Multiplier for damage calculation
    [SerializeField] private float minDamageThreshold = 10f; // Minimum velocity to deal damage

    [Header("Display")]
    [SerializeField] private bool showDebugInfo = true;

    private Rigidbody2D rb;
    private float currentVelocity = 0f;
    private Vector3 lastPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        lastPosition = transform.position;
    }

    void Update()
    {
        // Calculate velocity based on position change
        float distance = Vector3.Distance(transform.position, lastPosition);
        currentVelocity = distance / Time.deltaTime;
        lastPosition = transform.position;

        // Debug display
        if (showDebugInfo && owningRotator != null)
        {
            float spinSpeed = owningRotator.GetCurrentRotationSpeed();
            // Debug info can be displayed in game UI later
        }
    }


    protected override void OnHitCircle(CircleRotator rotator, Collider2D collider)
    {
        if (rotator == null || rotator == owningRotator) return;

        // Check velocity threshold
        if (currentVelocity < minDamageThreshold)
        {
            Debug.Log($"Hammer hit too weak! Velocity: {currentVelocity:F2} (min: {minDamageThreshold})");

            // Still apply bounce but no damage
            ApplyBounce(rotator);
            return;
        }

        // Calculate damage based on Mass x Velocity
        float rotationSpeed = owningRotator != null ? owningRotator.GetCurrentRotationSpeed() : 0f;
        float kineticEnergy = mass * currentVelocity;
        float damage = kineticEnergy * velocityMultiplier;

        // Bonus damage if at high rotation speed
        if (rotationSpeed > 150f) // "Max Spin" threshold
        {
            damage *= 1.5f;
            Debug.Log($"<color=red>CRITICAL HIT! Max Spin Bonus Applied!</color>");
        }

        Debug.Log($"Hammer Hit! Velocity: {currentVelocity:F2}, Spin: {rotationSpeed:F2}, Damage: {damage:F2}");

        // Apply damage
        rotator.TakeDamage(damage);

        // Apply powerful knockback based on velocity
        ApplyBounce(rotator, currentVelocity * 0.1f);

        // Reset speed after successful hit
        if (owningRotator != null)
        {
            owningRotator.ResetSpeed();
            Debug.Log($"Hammer speed reset after hit");
        }
    }

    protected override void OnHitWeapon(Weapon other, Collider2D collider)
    {
        Debug.Log($"Hammer clashed with {other.gameObject.name}!");

        // Reverse direction on weapon clash
        if (owningRotator != null)
        {
            owningRotator.ReverseDirection();
            Debug.Log($"Hammer reversed direction on weapon clash!");
        }

        // Call base to handle standard weapon clash behavior
        base.OnHitWeapon(other, collider);
    }

    private void ApplyBounce(CircleRotator rotator, float bonusForce = 0f)
    {
        Rigidbody2D targetRb = rotator.GetComponent<Rigidbody2D>();
        if (targetRb != null)
        {
            Vector2 bounceDirection = (rotator.transform.position - transform.position).normalized;
            float totalBounce = bounceForce + bonusForce;
            targetRb.AddForce(bounceDirection * totalBounce, ForceMode2D.Impulse);
            Debug.Log($"Applied bounce force: {totalBounce:F2}");
        }
    }

    // Public method to get current velocity for UI display
    public float GetCurrentVelocity()
    {
        return currentVelocity;
    }

    // Public method to get max spin status
    public bool IsMaxSpin()
    {
        if (owningRotator == null) return false;
        return owningRotator.GetCurrentRotationSpeed() > 150f;
    }
}
