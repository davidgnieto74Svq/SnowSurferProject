using UnityEngine;

// Power-up de turbo: cuando el jugador lo toca, va muy rápido durante unos segundos.
// El icono (primer hijo) late para que se vea bien.
[RequireComponent(typeof(Collider2D))]
public class PowerUpManager : MonoBehaviour
{
    [SerializeField] private float turboDuration = 3f;
    [SerializeField] private AudioClip powerUpSound;
    [SerializeField] private float pulseSpeed = 5f;
    [SerializeField] private float pulseAmount = 0.15f;

    AudioSource audioSource;
    Transform icon;
    Vector3 iconScale;
    bool used;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        icon = transform.GetChild(0);
        iconScale = icon.localScale;
    }

    void Update()
    {
        if (used) return;
        icon.localScale = iconScale * (1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (used) return;

        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player == null) return;

        used = true;
        // Así no vuelve a salir si el jugador se choca y repite el nivel
        GameSession.MarkCollected(name);
        GetComponent<Collider2D>().enabled = false;
        icon.gameObject.SetActive(false);

        if (audioSource != null && powerUpSound != null) audioSource.PlayOneShot(powerUpSound);

        player.ActivateTurbo(turboDuration);

        ScoreManager hud = FindAnyObjectByType<ScoreManager>();
        if (hud != null) hud.ShowMessage("¡TURBO!", 1.5f);
        Narrator.Say("turbo");
    }
}
