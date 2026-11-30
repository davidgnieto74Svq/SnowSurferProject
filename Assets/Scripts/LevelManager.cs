using UnityEngine;
using UnityEngine.SceneManagement;

// Hay uno en cada nivel. Cuenta el tiempo del nivel, da el bonus de récord y las estrellas
// en la meta, y coloca al jugador en su sitio al volver de la ronda bonus.
public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [SerializeField] private Transform player;
    // Puntos por batir el mejor tiempo de este nivel
    [SerializeField] private int recordPoints = 50;
    // Parte de los copos que hay que coger para 2 estrellas
    [SerializeField, Range(0f, 1f)] private float twoStars = 0.5f;
    // Parte de los copos que hay que coger para 3 estrellas
    [SerializeField, Range(0f, 1f)] private float threeStars = 0.85f;

    int totalSnowflakes;
    bool finished;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (GameSession.TryGetBonusReturn(out Vector3 returnPosition))
        {
            // Vuelve del bonus: sigue desde el mismo sitio, con el mismo tiempo y puntos
            player.position = returnPosition;
            player.rotation = Quaternion.identity;
        }
        else
        {
            GameSession.BeginLevel(SceneManager.GetActiveScene().name);
        }

        // Cuenta todos los copos del nivel y después quita los que ya se cogieron
        Collectible[] snowflakes = FindObjectsByType<Collectible>();
        totalSnowflakes = snowflakes.Length;

        foreach (Collectible item in snowflakes)
        {
            if (GameSession.IsCollected(item.name)) Destroy(item.gameObject);
        }
        foreach (BonusPortal portal in FindObjectsByType<BonusPortal>())
        {
            if (GameSession.IsCollected(portal.name)) Destroy(portal.gameObject);
        }
        foreach (PowerUpManager powerUp in FindObjectsByType<PowerUpManager>())
        {
            if (GameSession.IsCollected(powerUp.name)) Destroy(powerUp.gameObject);
        }
    }

    void Update()
    {
        // Time.deltaTime vale 0 mientras el juego está en pausa
        if (!finished) GameSession.LevelTime += Time.deltaTime;
    }

    // La llama la línea de meta. Devuelve el bonus de récord (50 si bate su mejor tiempo, 0 si no).
    // El mejor tiempo de cada nivel se guarda con PlayerPrefs, así no se pierde al cerrar el juego.
    public int FinishLevel()
    {
        if (finished) return 0;
        finished = true;

        string key = "BestTime_" + SceneManager.GetActiveScene().name;
        // Si todavía no hay récord, cualquier tiempo es récord
        float bestTime = PlayerPrefs.GetFloat(key, float.MaxValue);

        if (GameSession.LevelTime >= bestTime) return 0;

        PlayerPrefs.SetFloat(key, GameSession.LevelTime);
        PlayerPrefs.Save();
        GameSession.AddPoints(recordPoints);
        return recordPoints;
    }

    // 1 estrella por llegar a la meta; 2 o 3 estrellas por coger muchos copos
    public int GetStars()
    {
        if (totalSnowflakes == 0) return 3;

        float taken = (float)GameSession.CountCollected("Snowflake") / totalSnowflakes;
        if (taken >= threeStars) return 3;
        if (taken >= twoStars) return 2;
        return 1;
    }
}
