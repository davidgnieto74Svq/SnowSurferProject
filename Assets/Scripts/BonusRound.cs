using UnityEngine;

// Ronda bonus: el jugador tiene unos segundos para coger todos los copos que pueda.
// Cuando se acaba el tiempo (o se choca) vuelve al nivel.
public class BonusRound : MonoBehaviour
{
    public static BonusRound Instance { get; private set; }

    [SerializeField] private float duration = 15f;

    public float TimeLeft { get; private set; }
    public int PointsWon => GameSession.Score - pointsAtStart;

    int pointsAtStart;
    bool ended;
    ScoreManager hud;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        TimeLeft = duration;
        pointsAtStart = GameSession.Score;

        hud = FindAnyObjectByType<ScoreManager>();
        if (hud != null) hud.ShowMessage("¡BONUS!\nRecoge los copos", 2.5f);
        Narrator.Say("bonusinicio");
    }

    void Update()
    {
        if (ended) return;

        TimeLeft -= Time.deltaTime;
        if (TimeLeft <= 0f)
        {
            TimeLeft = 0f;
            EndBonus();
        }
    }

    public void EndBonus()
    {
        if (ended) return;
        ended = true;

        if (hud != null) hud.ShowMessage("Bonus: +" + PointsWon, 2f);
        Narrator.Say("bonusfin");
        Invoke(nameof(GoBack), 2f);
    }

    private void GoBack()
    {
        GameSession.ReturnFromBonus();
    }
}
