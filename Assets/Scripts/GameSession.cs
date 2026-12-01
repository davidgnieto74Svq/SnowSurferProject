using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Guarda los datos de la partida entre escenas: puntos, vidas, tiempo del nivel y la ronda bonus.
// Es una clase estática: no va en ningún objeto y no se borra al cambiar de escena.
public static class GameSession
{
    public const int MaxLives = 3;

    public static int Score { get; private set; }
    public static int Lives { get; private set; } = MaxLives;
    public static float LevelTime { get; set; }

    static int scoreAtLevelStart;
    static string currentLevel = "";
    static bool returningFromBonus;

    // Adónde volver después de la ronda bonus
    static string bonusReturnScene;
    static Vector3 bonusReturnPosition;
    static float bonusReturnTime;

    // Copos y estrellas ya cogidos en este nivel (para que no vuelvan a salir después del bonus)
    static readonly HashSet<string> collectedItems = new HashSet<string>();

    // Lo reinicia todo al pulsar Play (también si el "Domain Reload" está desactivado en el editor)
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetOnPlay()
    {
        StartNewGame();
    }

    // Partida nueva: 0 puntos y 3 vidas
    public static void StartNewGame()
    {
        Score = 0;
        Lives = MaxLives;
        scoreAtLevelStart = 0;
        currentLevel = "";
        LevelTime = 0f;
        returningFromBonus = false;
        collectedItems.Clear();
    }

    public static void AddPoints(int points)
    {
        Score += points;
    }

    // El jugador se ha chocado: una vida menos y los puntos vuelven a 0.
    // Con la opción "Vidas sin fin" no se pierde la vida.
    // Devuelve true si le quedan vidas (false = fin del juego).
    public static bool LoseLife()
    {
        if (!GameSettings.EndlessLives) Lives = Mathf.Max(0, Lives - 1);
        Score = 0;
        scoreAtLevelStart = 0;
        return Lives > 0;
    }

    // Se llama cuando empieza un nivel.
    // Si es el mismo nivel otra vez (el jugador se chocó), los objetos que ya usó
    // (copos, estrella, turbo) no vuelven a salir.
    public static void BeginLevel(string levelName)
    {
        if (levelName == currentLevel)
        {
            Score = scoreAtLevelStart;
        }
        else
        {
            currentLevel = levelName;
            scoreAtLevelStart = Score;
            collectedItems.Clear();
        }

        LevelTime = 0f;
    }

    public static bool IsCollected(string id)
    {
        return collectedItems.Contains(id);
    }

    public static void MarkCollected(string id)
    {
        collectedItems.Add(id);
    }

    // Cuántos objetos cogidos en este nivel empiezan por este nombre (por ejemplo "Snowflake")
    public static int CountCollected(string namePrefix)
    {
        int count = 0;
        foreach (string id in collectedItems)
        {
            if (id.StartsWith(namePrefix)) count++;
        }
        return count;
    }

    public static void GoToBonus(string bonusScene, Vector3 returnPosition)
    {
        bonusReturnScene = SceneManager.GetActiveScene().name;
        bonusReturnPosition = returnPosition;
        bonusReturnTime = LevelTime;
        SceneManager.LoadScene(bonusScene);
    }

    public static void ReturnFromBonus()
    {
        returningFromBonus = true;
        SceneManager.LoadScene(bonusReturnScene);
    }

    // Lo usa el LevelManager cuando el nivel se carga al volver del bonus
    public static bool TryGetBonusReturn(out Vector3 position)
    {
        position = bonusReturnPosition;
        if (!returningFromBonus) return false;

        returningFromBonus = false;
        LevelTime = bonusReturnTime;
        return true;
    }
}
