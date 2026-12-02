using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Accesibilidad: el botón que está elegido (con el ratón, el teclado o el mando) se hace
// un poco más grande y se le pone un borde amarillo grueso, así se ve bien cuál es.
[RequireComponent(typeof(Selectable))]
public class ButtonFocus : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private float focusScale = 1.08f;
    [SerializeField] private Color borderColor = new Color(1f, 0.88f, 0.2f, 1f);
    [SerializeField] private float borderWidth = 6f;

    Vector3 normalScale;
    Outline border;

    void Awake()
    {
        normalScale = transform.localScale;

        border = gameObject.AddComponent<Outline>();
        border.effectColor = borderColor;
        border.effectDistance = new Vector2(borderWidth, -borderWidth);
        border.enabled = false;
    }

    void OnDisable()
    {
        // Si se oculta el botón (por ejemplo al cerrar la pausa), vuelve a su tamaño normal
        ShowFocus(false);
    }

    public void OnSelect(BaseEventData eventData) => ShowFocus(true);
    public void OnDeselect(BaseEventData eventData) => ShowFocus(false);

    // Si ya hay otro botón elegido, al pasar el ratón la elección pasa a este:
    // así nunca hay dos resaltados a la vez. Si no lo hay (jugando, o escribiendo el nombre)
    // solo se resalta, para que el teclado o el mando no lo pulsen sin querer.
    public void OnPointerEnter(PointerEventData eventData)
    {
        GameObject selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
        bool otherButton = selected != null && selected.GetComponent<ButtonFocus>() != null;

        if (otherButton) EventSystem.current.SetSelectedGameObject(gameObject);
        else ShowFocus(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        // El elegido se queda marcado aunque se vaya el ratón
        bool selected = EventSystem.current != null && EventSystem.current.currentSelectedGameObject == gameObject;
        ShowFocus(selected);
    }

    private void ShowFocus(bool focused)
    {
        transform.localScale = focused ? normalScale * focusScale : normalScale;
        if (border != null) border.enabled = focused;
    }
}
