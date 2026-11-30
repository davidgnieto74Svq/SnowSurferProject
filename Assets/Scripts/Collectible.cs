using UnityEngine;

// Copo de nieve que da puntos cuando el jugador lo toca.
// Gira y flota arriba y abajo para que se vea bien.
[RequireComponent(typeof(Collider2D))]
public class Collectible : MonoBehaviour
{
    [SerializeField] private int points = 25;
    [SerializeField] private AudioClip collectSound;
    [SerializeField] private float spinSpeed = 60f;
    [SerializeField] private float floatHeight = 0.3f;
    [SerializeField] private float floatSpeed = 3f;

    Vector3 startPosition;
    float floatOffset;
    bool collected;

    void Start()
    {
        startPosition = transform.position;
        // Así no se mueven todos a la vez
        floatOffset = Random.Range(0f, 6f);
    }

    void Update()
    {
        transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime);
        float y = Mathf.Sin(Time.time * floatSpeed + floatOffset) * floatHeight;
        transform.position = startPosition + Vector3.up * y;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;
        if (other.attachedRigidbody == null || !other.attachedRigidbody.CompareTag("Player")) return;

        collected = true;
        GameSession.AddPoints(points);
        GameSession.MarkCollected(name);

        ScoreManager hud = FindAnyObjectByType<ScoreManager>();
        if (hud != null) hud.ShowMessage("+" + points, 0.6f);

        if (collectSound != null)
            AudioSource.PlayClipAtPoint(collectSound, Camera.main.transform.position);

        // Accesibilidad: la voz dice lo que se ha cogido
        Narrator.Say("copo");
        // Destello dorado
        SnowSpray.Burst(transform.position, 18, 0.7f, new Color(1f, 0.92f, 0.45f));

        Destroy(gameObject);
    }
}
