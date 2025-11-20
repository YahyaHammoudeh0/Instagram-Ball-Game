using UnityEngine;

abstract public class Weapon : MonoBehaviour
{
    [Header("Hit settings")]
    [SerializeField] protected float speedBoostAmount = 20f;
    [SerializeField] protected float boostDuration = 0f;
    [SerializeField] protected bool flipsOnWeaponHit = true;
    [SerializeField] protected float hitCooldown = 0.05f;
    [SerializeField] protected float bounceForce = 10f;

    [Header("Optional")]
    [SerializeField] protected CircleRotator owningRotator;

    protected float lastHitTime = -999f;

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"[TRIGGER] {gameObject.name} (Layer: {LayerMask.LayerToName(gameObject.layer)}) triggered with {other.gameObject.name} (Layer: {LayerMask.LayerToName(other.gameObject.layer)})");
        ProcessHit(other);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log($"[COLLISION] {gameObject.name} (Layer: {LayerMask.LayerToName(gameObject.layer)}) collided with {collision.collider.gameObject.name} (Layer: {LayerMask.LayerToName(collision.collider.gameObject.layer)})");
        ProcessHit(collision.collider);
    }

    protected virtual void ProcessHit(Collider2D other)
    {
        if (Time.time - lastHitTime < hitCooldown) return;
        lastHitTime = Time.time;

        Debug.Log($"{gameObject.name} hit {other.gameObject.name}");
        var otherWeapon = other.GetComponentInParent<Weapon>();
        if (otherWeapon != null) 
        { 
            OnHitWeapon(otherWeapon, other); return; 
        }

        var circle = other.GetComponentInParent<CircleRotator>();
        if (circle != null)
        {
            Debug.Log($"{gameObject.name} detected circle hit on {circle.gameObject.name}");
            OnHitCircle(circle, other);
            return;
        }
       

        Debug.Log($"{gameObject.name} hit other object {other.gameObject.name}");
        OnHitOther(other);
    }

    protected virtual void OnHitCircle(CircleRotator rotator, Collider2D collider)
    {
        if (rotator == null) return;

        // Apply bounce force
        Rigidbody2D rb = rotator.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            Vector2 bounceDirection = (rotator.transform.position - transform.position).normalized;
            rb.AddForce(bounceDirection * bounceForce, ForceMode2D.Impulse);
        }

        rotator.IncreaseSpeed(speedBoostAmount);
    }

    protected virtual void OnHitWeapon(Weapon other, Collider2D collider)
    {
        owningRotator.SetCurrentRotationSpeed(owningRotator.GetCurrentRotationSpeed());
    }

    protected virtual void OnHitOther(Collider2D collider) { /* override if needed */ }

}
