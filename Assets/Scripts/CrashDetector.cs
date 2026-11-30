using UnityEngine;
using UnityEngine.SceneManagement;

// Detecta cuándo se choca el jugador (aterriza de cabeza o cae a un agujero).
// Chocar quita una vida, los puntos vuelven a 0 y el jugador reaparece un poco antes.
// Sin vidas: fin del juego (game over).
// (Las rocas y las bolas de nieve no quitan vidas: solo hacen tropezar.)
[RequireComponent(typeof(AudioSource))]
public class CrashDetector : MonoBehaviour
{
    [SerializeField] private ParticleSystem crashParticles;
    [SerializeField] private AudioClip crashSound;
    // Suena al perder la última vida
    [SerializeField] private AudioClip gameOverSound;
    [SerializeField] private float timeBeforeRestart = 1.5f;
    [SerializeField] private float timeBeforeGameOver = 3f;

    public bool HasCrashed { get; private set; }

    AudioSource audioSource;
    PlayerController player;
    bool gameOver;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        player = GetComponent<PlayerController>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Floor"))
        {
            Crash();
        }
    }

    public void Crash()
    {
        // Solo una vez
        if (HasCrashed) return;
        // Acaba de reaparecer: no se puede chocar
        if (player != null && player.IsInvulnerable) return;
        HasCrashed = true;

        if (crashParticles != null) crashParticles.Play();

        // En la ronda bonus chocar no quita vida: solo termina el bonus
        if (BonusRound.Instance != null)
        {
            PlaySound(crashSound);
            BonusRound.Instance.EndBonus();
            return;
        }

        gameOver = !GameSession.LoseLife();

        PlaySound(gameOver && gameOverSound != null ? gameOverSound : crashSound);
        Narrator.Say(gameOver ? "gameover" : "vida");
        ShowMessage();

        // Espera para que se pueda leer el mensaje (y oír entero el sonido de game over)
        float wait = timeBeforeRestart;
        if (gameOver)
        {
            wait = gameOverSound != null ? Mathf.Max(timeBeforeGameOver, gameOverSound.length) : timeBeforeGameOver;
        }
        Invoke(nameof(Restart), wait);
    }

    private void ShowMessage()
    {
        ScoreManager hud = FindAnyObjectByType<ScoreManager>();
        if (hud == null) return;

        if (gameOver)
            hud.ShowMessage("GAME OVER", timeBeforeGameOver);
        else
            hud.ShowMessage("¡Has perdido una vida!\nTe quedan " + GameSession.Lives, timeBeforeRestart);
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null) audioSource.PlayOneShot(clip);
    }

    private void Restart()
    {
        if (gameOver)
        {
            // Sin vidas: vuelve a la primera pantalla (elegir personaje)
            GameSession.StartNewGame();
            SceneManager.LoadScene("Characters");
            return;
        }

        // Le quedan vidas: sigue desde un poco antes del choque (no hace falta empezar el nivel)
        if (crashParticles != null) crashParticles.Stop();
        if (player != null) player.Respawn();
        HasCrashed = false;
    }
}
