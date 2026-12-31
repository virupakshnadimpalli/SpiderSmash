using UnityEngine;

public class SmashDummy : MonoBehaviour
{
    public float DamagePercent { get; private set; } = 0f;
    private Rigidbody2D _rb = null!;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    public void ApplyHit(float damage, Vector2 knockbackDir, float baseForce = 6f)
    {
        DamagePercent += damage;
        // Scale knockback with damage percent (classic Smash feel)
        float force = baseForce * (1f + DamagePercent / 50f);
        _rb.linearVelocity = Vector2.zero; // or _rb.velocity depending on Unity version
        _rb.AddForce(knockbackDir.normalized * force, ForceMode2D.Impulse);
    }

    public void ResetDamage()
    {
        DamagePercent = 0f;
    }
}