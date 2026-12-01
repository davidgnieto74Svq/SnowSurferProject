using UnityEngine;
using UnityEngine.InputSystem;

// Botones grandes en la pantalla para jugar en tablet o móvil (girar, saltar, ir rápido).
// Cada botón lleva un "On Screen Button" que hace como si se pulsara una tecla,
// así el jugador funciona igual que con el teclado.
// Solo se enseñan si el aparato tiene pantalla táctil.
public class TouchControls : MonoBehaviour
{
    void Start()
    {
        bool hasTouch = Touchscreen.current != null || Application.isMobilePlatform;
        gameObject.SetActive(hasTouch);
    }
}
