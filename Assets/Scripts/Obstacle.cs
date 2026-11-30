using UnityEngine;

// Obstáculo (por ejemplo, una roca). Si el jugador lo toca, tropieza y pierde velocidad
// (no pierde vida, es un juego para niños pequeños) y la roca se rompe en nieve.
// Lo mejor es saltarlo para no perder velocidad (y ganar puntos con JumpOverBonus).
[RequireComponent(typeof(Collider2D))]
public class Obstacle : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D collision)
    {
        Hit(collision.rigidbody);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Hit(other.attachedRigidbody);
    }

    private void Hit(Rigidbody2D body)
    {
        if (body == null) return;

        PlayerController player = body.GetComponent<PlayerController>();
        if (player == null || player.IsInvulnerable) return;

        player.Stumble();
        SnowSpray.Burst(transform.position, 40, 1.5f, new Color(0.85f, 0.9f, 1f));
        gameObject.SetActive(false);
    }
}
