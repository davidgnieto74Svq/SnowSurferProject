using UnityEngine;
using UnityEngine.SceneManagement;

// Opciones de accesibilidad que elige el jugador en la pantalla "Opciones".
// Se guardan con PlayerPrefs, así se conservan aunque se cierre el juego.
//  - Volumen de la música y de la voz (por separado, para poder oír bien la voz).
//  - Juego lento: todo va más despacio, para niños que necesitan más tiempo para reaccionar.
//  - Vidas sin fin: al chocar se repite el nivel, pero no se pierden vidas.
public static class GameSettings
{
    // Niveles de volumen que se van eligiendo al pulsar el botón (alto, medio, bajo, apagado)
    public static readonly float[] VolumeSteps = { 1f, 0.6f, 0.3f, 0f };
    // Velocidad del juego en modo lento
    public const float SlowSpeed = 0.75f;

    public static float MusicVolume
    {
        get => PlayerPrefs.GetFloat("MusicVolume", 1f);
        set { PlayerPrefs.SetFloat("MusicVolume", value); PlayerPrefs.Save(); ApplyMusicVolume(); }
    }

    public static float VoiceVolume
    {
        get => PlayerPrefs.GetFloat("VoiceVolume", 1f);
        set { PlayerPrefs.SetFloat("VoiceVolume", value); PlayerPrefs.Save(); }
    }

    public static bool SlowGame
    {
        get => PlayerPrefs.GetInt("SlowGame", 0) == 1;
        set { PlayerPrefs.SetInt("SlowGame", value ? 1 : 0); PlayerPrefs.Save(); }
    }

    public static bool EndlessLives
    {
        get => PlayerPrefs.GetInt("EndlessLives", 0) == 1;
        set { PlayerPrefs.SetInt("EndlessLives", value ? 1 : 0); PlayerPrefs.Save(); }
    }

    // Velocidad normal del juego según la opción "Juego lento" (la usan el jugador y la pausa)
    public static float GameSpeed => SlowGame ? SlowSpeed : 1f;

    // Al empezar el juego se prepara para aplicar las opciones en cada escena que se cargue
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Por si se salió de un nivel desde la pausa (con el juego parado)
        Time.timeScale = 1f;
        ApplyMusicVolume();
    }

    // La música son los sonidos que se repiten en bucle (los efectos suenan una vez)
    static void ApplyMusicVolume()
    {
        foreach (AudioSource source in Object.FindObjectsByType<AudioSource>())
        {
            if (!source.loop) continue;

            MusicVolume music = source.GetComponent<MusicVolume>();
            if (music == null) music = source.gameObject.AddComponent<MusicVolume>();
            music.Apply();
        }
    }
}
