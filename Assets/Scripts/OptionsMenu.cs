using TMPro;
using UnityEngine;

// Pantalla "Opciones": cada botón cambia una opción al pulsarlo y enseña su valor.
// Son botones grandes que se pulsan varias veces (más fácil para niños que un deslizador).
// La voz dice el valor nuevo ("alto", "medio", "sí", "no"...).
public class OptionsMenu : MonoBehaviour
{
    [SerializeField] private TMP_Text musicText;
    [SerializeField] private TMP_Text voiceText;
    [SerializeField] private TMP_Text slowText;
    [SerializeField] private TMP_Text livesText;

    static readonly string[] VolumeNames = { "ALTO", "MEDIO", "BAJO", "APAGADO" };
    static readonly string[] VolumeVoices = { "alto", "medio", "bajo", "apagado" };

    void Start()
    {
        Refresh();
    }

    // ---------- Botones (se asignan en el OnClick de cada botón) ----------

    public void ChangeMusic()
    {
        int next = NextVolumeStep(GameSettings.MusicVolume);
        GameSettings.MusicVolume = GameSettings.VolumeSteps[next];
        Narrator.Say(VolumeVoices[next]);
        Refresh();
    }

    public void ChangeVoice()
    {
        int next = NextVolumeStep(GameSettings.VoiceVolume);
        GameSettings.VoiceVolume = GameSettings.VolumeSteps[next];
        // La voz se oye con el volumen nuevo (si está apagada, no se oye nada)
        Narrator.Say(VolumeVoices[next]);
        Refresh();
    }

    public void ChangeSlowGame()
    {
        GameSettings.SlowGame = !GameSettings.SlowGame;
        Narrator.Say(GameSettings.SlowGame ? "si" : "no");
        Refresh();
    }

    public void ChangeEndlessLives()
    {
        GameSettings.EndlessLives = !GameSettings.EndlessLives;
        Narrator.Say(GameSettings.EndlessLives ? "si" : "no");
        Refresh();
    }

    // ---------- Textos ----------

    private void Refresh()
    {
        musicText.text = "MÚSICA: " + VolumeNames[CurrentVolumeStep(GameSettings.MusicVolume)];
        voiceText.text = "VOZ: " + VolumeNames[CurrentVolumeStep(GameSettings.VoiceVolume)];
        slowText.text = "JUEGO LENTO: " + (GameSettings.SlowGame ? "SÍ" : "NO");
        livesText.text = "VIDAS SIN FIN: " + (GameSettings.EndlessLives ? "SÍ" : "NO");
    }

    // Posición del volumen actual en la lista (alto, medio, bajo, apagado)
    private static int CurrentVolumeStep(float volume)
    {
        int closest = 0;
        for (int i = 1; i < GameSettings.VolumeSteps.Length; i++)
        {
            if (Mathf.Abs(GameSettings.VolumeSteps[i] - volume) < Mathf.Abs(GameSettings.VolumeSteps[closest] - volume))
                closest = i;
        }
        return closest;
    }

    // El siguiente de la lista; después de "apagado" vuelve a "alto"
    private static int NextVolumeStep(float volume)
    {
        return (CurrentVolumeStep(volume) + 1) % GameSettings.VolumeSteps.Length;
    }
}
