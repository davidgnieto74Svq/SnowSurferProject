using UnityEngine;

// Estrella dorada: cuando el jugador la toca, va a la escena de la ronda bonus.
// Después del bonus el jugador vuelve a este punto del nivel.
[RequireComponent(typeof(Collider2D))]
public class BonusPortal : MonoBehaviour
{
    [SerializeField] private string bonusScene = "Bonus";
    [SerializeField] private float pulseSpeed = 4f;
    [SerializeField] private float pulseAmount = 0.15f;
    // Dónde aparece el jugador al volver del bonus (desde la estrella)
    [SerializeField] private Vector3 returnOffset = new Vector3(4f, 1.5f, 0f);

    Vector3 startScale;
    bool used;

    void Start()
    {
        startScale = transform.localScale;
    }

    void Update()
    {
        // Late para que se vea bien
        float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
        transform.localScale = startScale * pulse;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (used) return;
        if (other.attachedRigidbody == null || !other.attachedRigidbody.CompareTag("Player")) return;

        used = true;
        // Accesibilidad: la voz dice lo que se ha cogido
        Narrator.Say("bonus");
        GameSession.MarkCollected(name);
        GameSession.GoToBonus(bonusScene, transform.position + returnOffset);
    }
}
