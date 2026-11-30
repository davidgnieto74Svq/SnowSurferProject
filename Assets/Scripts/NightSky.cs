using UnityEngine;

// Cielo de noche: estrellas que brillan (se encienden y se apagan poco a poco) y una luna.
// Sigue a la cámara, como el cielo del fondo, y se dibuja detrás de las montañas.
[DefaultExecutionOrder(10001)]
public class NightSky : MonoBehaviour
{
    [SerializeField] private Sprite starSprite;
    [SerializeField] private Sprite moonSprite;
    [SerializeField] private int starCount = 80;
    // Ancho y alto de la zona del cielo con estrellas
    [SerializeField] private Vector2 skySize = new Vector2(70f, 12f);
    // Lo alto que empieza el cielo con estrellas respecto a la cámara
    [SerializeField] private float heightAboveCamera = 2f;
    [SerializeField] private float twinkleSpeed = 2f;
    // Orden de dibujo: delante del cielo (-100) y detrás de las montañas (-98)
    [SerializeField] private int sortingOrder = -99;

    Transform cameraTransform;
    SpriteRenderer[] stars;
    float[] phases;
    float[] speeds;

    void Start()
    {
        cameraTransform = Camera.main.transform;
        CreateStars();
        CreateMoon();
    }

    void LateUpdate()
    {
        transform.position = new Vector3(cameraTransform.position.x, cameraTransform.position.y + heightAboveCamera, 0f);

        // Cada estrella brilla a su ritmo
        for (int i = 0; i < stars.Length; i++)
        {
            float glow = Mathf.Sin(Time.time * speeds[i] + phases[i]);
            Color color = stars[i].color;
            color.a = 0.35f + 0.65f * glow * glow;
            stars[i].color = color;
        }
    }

    private void CreateStars()
    {
        stars = new SpriteRenderer[starCount];
        phases = new float[starCount];
        speeds = new float[starCount];

        for (int i = 0; i < starCount; i++)
        {
            GameObject star = new GameObject("Star");
            star.transform.SetParent(transform, false);

            float x = Random.Range(-skySize.x * 0.5f, skySize.x * 0.5f);
            float y = Random.Range(0f, skySize.y);
            star.transform.localPosition = new Vector3(x, y, 0f);
            star.transform.localScale = Vector3.one * Random.Range(0.45f, 1.1f);

            SpriteRenderer renderer = star.AddComponent<SpriteRenderer>();
            renderer.sprite = starSprite;
            renderer.sortingOrder = sortingOrder;
            // Unas más blancas y otras un poco amarillas
            renderer.color = Color.Lerp(Color.white, new Color(1f, 0.95f, 0.7f), Random.value);

            stars[i] = renderer;
            phases[i] = Random.Range(0f, Mathf.PI * 2f);
            speeds[i] = twinkleSpeed * Random.Range(0.5f, 1.5f);
        }
    }

    private void CreateMoon()
    {
        if (moonSprite == null) return;

        GameObject moon = new GameObject("Moon");
        moon.transform.SetParent(transform, false);
        moon.transform.localPosition = new Vector3(skySize.x * 0.22f, skySize.y * 0.65f, 0f);
        moon.transform.localScale = Vector3.one * 2.5f;

        SpriteRenderer renderer = moon.AddComponent<SpriteRenderer>();
        renderer.sprite = moonSprite;
        renderer.sortingOrder = sortingOrder;
    }
}
