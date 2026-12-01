using UnityEngine;

// Oculta este objeto en la versión web (por ejemplo el botón "Salir"):
// en el navegador el juego no puede cerrarse solo, y un botón que no hace nada confunde.
public class HideOnWeb : MonoBehaviour
{
    void Awake()
    {
        if (Application.platform == RuntimePlatform.WebGLPlayer) gameObject.SetActive(false);
    }
}
