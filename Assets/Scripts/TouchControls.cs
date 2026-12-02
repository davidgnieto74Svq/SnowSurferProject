using UnityEngine;

// Botones grandes en la pantalla para jugar en tablet o móvil (girar, saltar, ir rápido).
// Cada botón lleva un "On Screen Button" que hace como si se pulsara una tecla,
// así el jugador funciona igual que con el teclado.
// Solo se enseñan en móvil o tablet (también en el navegador del móvil), nunca en PC.
public class TouchControls : MonoBehaviour
{
    void Start()
    {
        gameObject.SetActive(Application.isMobilePlatform);
    }
}
