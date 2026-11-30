using UnityEngine;

// Obstáculo (por ejemplo, una roca). Si el jugador lo toca, se choca y pierde una vida.
// Hay que saltarlo (y saltarlo da puntos extra con JumpOverBonus).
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

        CrashDetector crashDetector = body.GetComponent<CrashDetector>();
        if (crashDetector != null) crashDetector.Crash();
    }
}
