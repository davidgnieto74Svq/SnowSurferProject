using UnityEngine;
using UnityEngine.SceneManagement;

// Línea de meta: da el bonus de récord, enseña las estrellas y carga la siguiente escena
// de la lista de Build Settings.
public class FinishLine : MonoBehaviour
{
    [SerializeField] private ParticleSystem finishParticles;
    [SerializeField] private AudioClip finishSound;
    [SerializeField] private float timeBeforeNextLevel = 2.5f;

    AudioSource audioSource;
    // El jugador tiene varios colliders: solo se termina una vez
    bool hasFinished;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasFinished || !other.CompareTag("Player")) return;
        hasFinished = true;

        finishParticles.Play();
        audioSource.PlayOneShot(finishSound);

        ShowResults();
        Invoke(nameof(NextLevel), timeBeforeNextLevel);
    }

    // Récord de tiempo (+50 puntos solo si bate su mejor tiempo) y estrellas conseguidas
    private void ShowResults()
    {
        if (LevelManager.Instance == null) return;

        int bonus = LevelManager.Instance.FinishLevel();
        int stars = LevelManager.Instance.GetStars();
        string time = ScoreManager.FormatTime(GameSession.LevelTime);

        ScoreManager hud = FindAnyObjectByType<ScoreManager>();
        if (hud != null)
        {
            if (bonus > 0)
                hud.ShowMessage("¡Meta! " + time + "\n¡NUEVO RÉCORD! +" + bonus, timeBeforeNextLevel);
            else
                hud.ShowMessage("¡Meta! " + time, timeBeforeNextLevel);

            hud.ShowStars(stars);
        }

        // Dice "¡Una estrella!", "¡Dos estrellas!" o "¡Tres estrellas!"
        Narrator.Say("estrellas" + stars);
    }

    private void NextLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
