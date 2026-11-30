using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Marcador (HUD): enseña los puntos, el tiempo del nivel (o la cuenta atrás del bonus),
// los corazones de las vidas, las estrellas de la meta y mensajes grandes en el centro
// de la pantalla ("+25", "¡Vuelta!"...).
public class ScoreManager : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text messageText;
    // Un corazón por vida
    [SerializeField] private Image[] lifeIcons;
    [SerializeField] private Color lostLifeColor = new Color(0.15f, 0.15f, 0.2f, 0.6f);
    // Panel con las 3 estrellas que se enseña en la meta
    [SerializeField] private GameObject starsPanel;
    [SerializeField] private Image[] starIcons;
    [SerializeField] private Color missingStarColor = new Color(0.2f, 0.2f, 0.3f, 0.7f);

    float messageTimer;

    void Start()
    {
        if (messageText != null) messageText.gameObject.SetActive(false);
        if (starsPanel != null) starsPanel.SetActive(false);
    }

    void Update()
    {
        if (scoreText != null)
        {
            scoreText.text = "Puntos: " + GameSession.Score;
        }

        if (timeText != null)
        {
            if (BonusRound.Instance != null)
                timeText.text = "Bonus: " + Mathf.CeilToInt(BonusRound.Instance.TimeLeft) + " s";
            else
                timeText.text = "Tiempo: " + FormatTime(GameSession.LevelTime);
        }

        UpdateHearts();

        // Oculta el mensaje pasado un rato (tiempo real, así también funciona con la pausa)
        if (messageText != null && messageText.gameObject.activeSelf)
        {
            messageTimer -= Time.unscaledDeltaTime;
            if (messageTimer <= 0f) messageText.gameObject.SetActive(false);
        }
    }

    public void AddPoints(int points)
    {
        GameSession.AddPoints(points);
    }

    public void ShowMessage(string text, float seconds)
    {
        if (messageText == null) return;

        messageText.text = text;
        messageText.gameObject.SetActive(true);
        messageTimer = seconds;
    }

    // Enseña las estrellas de la meta: doradas las conseguidas, oscuras las demás
    public void ShowStars(int stars)
    {
        if (starsPanel == null) return;
        starsPanel.SetActive(true);

        for (int i = 0; i < starIcons.Length; i++)
        {
            starIcons[i].color = i < stars ? Color.white : missingStarColor;
        }
    }

    // Convierte segundos en texto "minutos:segundos" (por ejemplo 1:05.3)
    public static string FormatTime(float seconds)
    {
        int minutes = (int)(seconds / 60f);
        float rest = seconds - minutes * 60f;
        return minutes + ":" + rest.ToString("00.0");
    }

    // Corazones: de color las vidas que quedan, oscuros los que se han perdido
    private void UpdateHearts()
    {
        if (lifeIcons == null) return;

        for (int i = 0; i < lifeIcons.Length; i++)
        {
            if (lifeIcons[i] != null)
                lifeIcons[i].color = i < GameSession.Lives ? Color.white : lostLifeColor;
        }
    }
}
