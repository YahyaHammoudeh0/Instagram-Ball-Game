using UnityEngine;
using UnityEngine.InputSystem;

public enum PlayerControls
{
    None,           // No controls (AI or inactive)
    PlayerOne_AD,   // Player 1 - A/D keys
    PlayerTwo_Arrows // Player 2 - Arrow keys
}

public class BallPhysics : MonoBehaviour
{
    [Header("Player Settings")]
    public int playerNumber; // 1 or 2
    public CharacterData characterData;
    [SerializeField] private PlayerControls controlScheme = PlayerControls.None;

    [Header("Movement Settings")]
    [SerializeField] private float maxSpeed = 10f;
    [SerializeField] private float movementInfluence = 5f;
    [SerializeField] private float tiltSensitivity = 1f;

    [Header("Physics Settings")]
    [SerializeField] private float linearDrag = 1f;
    [SerializeField] private float velocityDampingFactor = 0.95f;

    [Header("Ball Collision Settings")]
    [SerializeField] private float ballKnockbackForce = 15f;

    [Header("Tilt Simulation (Keyboard)")]
    [SerializeField] private float maxTiltAngle = 45f;
    [SerializeField] private float tiltSmoothSpeed = 5f;

    private Rigidbody2D rb;
    private float currentTiltAngle = 0f;
    private float targetTiltAngle = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (rb == null)
        {
            Debug.LogError("BallPhysics requires a Rigidbody2D component!");
            enabled = false;
            return;
        }

        // Auto-assign controls based on player number
        if (playerNumber == 1)
        {
            controlScheme = PlayerControls.PlayerOne_AD;
        }
        else if (playerNumber == 2)
        {
            controlScheme = PlayerControls.PlayerTwo_Arrows;
        }

        // Initialize movement from character data
        if (characterData != null)
        {
            maxSpeed = characterData.baseMovementSpeed;
        }

        // Configure rigidbody for smooth physics-based movement
        rb.linearDamping = linearDrag;
        rb.gravityScale = 1f; // Keep gravity enabled for natural feel
    }

    void Update()
    {
        // Simulate tilt input using keyboard (A/D keys)
        HandleTiltInput();
    }

    void FixedUpdate()
    {
        // Apply physics-based movement in FixedUpdate for consistent physics
        ApplyVelocityInfluence();
    }

    private void HandleTiltInput()
    {
        // Skip input if no control scheme assigned
        if (controlScheme == PlayerControls.None)
        {
            targetTiltAngle = 0f;
            currentTiltAngle = Mathf.Lerp(currentTiltAngle, targetTiltAngle, Time.deltaTime * tiltSmoothSpeed);
            return;
        }

        // Keyboard simulation of tilt using new Input System
        float inputAxis = 0f;

        // Check for keyboard input using new Input System
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            switch (controlScheme)
            {
                case PlayerControls.PlayerOne_AD:
                    if (keyboard.aKey.isPressed)
                        inputAxis = -1f;
                    else if (keyboard.dKey.isPressed)
                        inputAxis = 1f;
                    break;

                case PlayerControls.PlayerTwo_Arrows:
                    if (keyboard.leftArrowKey.isPressed)
                        inputAxis = -1f;
                    else if (keyboard.rightArrowKey.isPressed)
                        inputAxis = 1f;
                    break;
            }
        }

        // Calculate target tilt angle based on input
        targetTiltAngle = inputAxis * maxTiltAngle * tiltSensitivity;

        // Smoothly interpolate current tilt toward target for natural feel
        currentTiltAngle = Mathf.Lerp(currentTiltAngle, targetTiltAngle, Time.deltaTime * tiltSmoothSpeed);
    }

    private void ApplyVelocityInfluence()
    {
        // Convert tilt angle to movement force
        // Normalize tilt angle to -1 to 1 range
        float normalizedTilt = currentTiltAngle / maxTiltAngle;

        // Calculate desired velocity influence based on tilt
        float targetHorizontalVelocity = normalizedTilt * maxSpeed;

        // Apply velocity influence with physics constraints
        // This creates "air control" style movement - player can influence velocity but physics still applies
        Vector2 currentVelocity = rb.linearVelocity;

        // Calculate velocity difference
        float velocityDifference = targetHorizontalVelocity - currentVelocity.x;

        // Apply influence force proportional to the difference
        float influenceForce = velocityDifference * movementInfluence;

        // Apply the force
        rb.AddForce(new Vector2(influenceForce, 0f), ForceMode2D.Force);

        // Clamp velocity to max speed to prevent unrealistic acceleration
        Vector2 clampedVelocity = rb.linearVelocity;
        clampedVelocity.x = Mathf.Clamp(clampedVelocity.x, -maxSpeed, maxSpeed);

        // Apply velocity damping for natural deceleration
        clampedVelocity.x *= velocityDampingFactor;

        rb.linearVelocity = clampedVelocity;
    }

    // Public methods for external control if needed
    public void SetMaxSpeed(float speed)
    {
        maxSpeed = Mathf.Max(0f, speed);
    }

    public void SetMovementInfluence(float influence)
    {
        movementInfluence = Mathf.Max(0f, influence);
    }

    public float GetCurrentSpeed()
    {
        return rb != null ? rb.linearVelocity.magnitude : 0f;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if we collided with another ball
        BallPhysics otherBall = collision.gameObject.GetComponent<BallPhysics>();
        CircleRotator myRotator = GetComponent<CircleRotator>();

        if (otherBall != null && myRotator != null && !myRotator.IsDead())
        {
            CircleRotator otherRotator = otherBall.GetComponent<CircleRotator>();
            if (otherRotator != null && !otherRotator.IsDead())
            {
                // Calculate knockback direction (from other ball to this ball)
                Vector2 knockbackDirection = (transform.position - collision.transform.position).normalized;

                // Apply knockback force in FixedUpdate-safe way
                if (rb != null)
                {
                    rb.AddForce(knockbackDirection * ballKnockbackForce, ForceMode2D.Impulse);
                    Debug.Log($"{gameObject.name} bounced off {otherBall.gameObject.name} with force {ballKnockbackForce}");
                }
            }
        }
    }
}
