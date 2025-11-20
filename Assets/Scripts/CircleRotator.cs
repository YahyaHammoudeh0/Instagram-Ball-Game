using UnityEngine;
using System;


public class CircleRotator : MonoBehaviour
{
    private enum Direction {left, right};

    [Header("Player Settings")]
    public int playerNumber; // 1 or 2
    public CharacterData characterData;

    [Header("Rotation Settings")]
    [SerializeField] private float baseRotationSpeed = 100f;
    [SerializeField] private float maxRotationSpeed = 300f;
    [SerializeField] private Vector3 rotationAxis = Vector3.up;


    [SerializeField] private Direction direction = Direction.right;

    [Header("Health Settings")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth;

    [Header("Weapon Settings")]
    [SerializeField] private Transform weaponTransform;

    private float currentRotationSpeed;
    private bool isDead = false;

    // Events
    public event Action<CircleRotator> OnPlayerDied;
    
    void Start()
    {
        // Auto-set direction based on player number
        // P1 spins right, P2 spins left (so they face each other)
        if (playerNumber == 1)
        {
            direction = Direction.right;
        }
        else if (playerNumber == 2)
        {
            direction = Direction.left;
        }

        // Initialize stats from character data
        if (characterData != null)
        {
            maxHealth = characterData.baseHealth;
            baseRotationSpeed = characterData.baseRotationSpeed;
        }

        currentHealth = maxHealth;
        currentRotationSpeed = baseRotationSpeed;

        // Apply direction to rotation speed
        if (direction == Direction.left)
        {
            currentRotationSpeed = -Mathf.Abs(currentRotationSpeed);
        }
        else
        {
            currentRotationSpeed = Mathf.Abs(currentRotationSpeed);
        }

        SetupWeapon();
    }

    void Update()
    {
        if (isDead) return;

        // Rotate the weapon around the circle's current position
        // Using transform.position ensures it stays centered even when the ball moves
        if (weaponTransform != null)
        {
            // For 2D, use Vector3.forward (0, 0, 1) as the rotation axis for z-axis rotation
            Vector3 axis = new Vector3(0, 0, 1); // Z-axis for 2D rotation
            weaponTransform.RotateAround(transform.position, axis, currentRotationSpeed * Time.deltaTime);
        }
    }

    private void SetupWeapon()
    {
        if (weaponTransform != null)
        {
            // Set the owning rotator on the weapon
            Weapon weaponScript = weaponTransform.GetComponent<Weapon>();
            if (weaponScript != null)
            {
                // Use reflection to set the protected field
                var field = typeof(Weapon).GetField("owningRotator", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (field != null)
                {
                    field.SetValue(weaponScript, this);
                }
            }
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        Debug.Log($"{gameObject.name} took {damage} damage. Health: {currentHealth}/{maxHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void IncreaseSpeed(float amount)
    {
        float previousSpeed = Mathf.Abs(currentRotationSpeed);
        currentRotationSpeed += (currentRotationSpeed >= 0 ? amount : -amount);

        // Cap at max speed while preserving direction
        float absSpeed = Mathf.Abs(currentRotationSpeed);
        if (absSpeed > maxRotationSpeed)
        {
            currentRotationSpeed = currentRotationSpeed >= 0 ? maxRotationSpeed : -maxRotationSpeed;
            Debug.Log($"{gameObject.name} hit MAX SPEED! Capped at {maxRotationSpeed}");
        }
        else
        {
            Debug.Log($"{gameObject.name} speed increased by {amount}. New speed: {Mathf.Abs(currentRotationSpeed)}");
        }
    }

    public void ReverseDirection()
    {
        currentRotationSpeed = -currentRotationSpeed;
        Debug.Log($"{gameObject.name} reversed direction. New rotation speed: {currentRotationSpeed}");
    }

    public void ResetSpeed()
    {
        float direction = currentRotationSpeed >= 0 ? 1 : -1;
        currentRotationSpeed = baseRotationSpeed * direction;
        Debug.Log($"{gameObject.name} speed reset to base: {baseRotationSpeed}");
    }

    private void Die()
    {
        isDead = true;
        Debug.Log($"{gameObject.name} has died!");

        // Trigger the OnPlayerDied event
        OnPlayerDied?.Invoke(this);

        // Optional: Destroy self or disable
        // Destroy(gameObject);
        gameObject.SetActive(false);
    }

    public void SetCurrentRotationSpeed(float changedSpeed)
    {
        currentRotationSpeed = changedSpeed;
    }

    public float GetCurrentRotationSpeed() => currentRotationSpeed;
    public float GetHealth() => currentHealth;
    public float GetMaxHealth() => maxHealth;
    public bool IsDead() => isDead;

    public void ResetPlayer()
    {
        // Reset health and state
        currentHealth = maxHealth;
        isDead = false;

        // Reactivate the game object if it was disabled
        gameObject.SetActive(true);

        // Reset rotation speed based on direction
        currentRotationSpeed = Mathf.Abs(baseRotationSpeed);
        if (direction == Direction.left)
        {
            currentRotationSpeed = -currentRotationSpeed;
        }

        Debug.Log($"{gameObject.name} has been reset!");
    }
}
