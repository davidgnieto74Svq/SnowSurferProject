using UnityEngine;

// Recuerda el volumen original de una música y le aplica el volumen elegido en Opciones.
// GameSettings lo añade solo a las fuentes de audio que suenan en bucle.
[RequireComponent(typeof(AudioSource))]
public class MusicVolume : MonoBehaviour
{
    AudioSource source;
    float originalVolume = -1f;

    public void Apply()
    {
        if (source == null) source = GetComponent<AudioSource>();
        if (originalVolume < 0f) originalVolume = source.volume;

        source.volume = originalVolume * GameSettings.MusicVolume;
    }
}
