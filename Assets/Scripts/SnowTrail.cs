using UnityEngine;

// Nieve que suelta la tabla del jugador y animación de salto del personaje.
// Sale más nieve cuanto más rápido va, y una nube de nieve al aterrizar.
public class SnowTrail : MonoBehaviour
{
    [SerializeField] private ParticleSystem snowTrailParticles;
    // Partículas por segundo cuando va despacio
    [SerializeField] private float minRate = 35f;
    // Partículas por segundo a toda velocidad
    [SerializeField] private float maxRate = 160f;
    [SerializeField] private float speedForMaxRate = 28f;
    // Partículas extra al aterrizar después de un salto
    [SerializeField] private int landingBurst = 40;

    Animator animator;
    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        Transform characters = transform.GetChild(0);
        int selected = PlayerPrefs.GetInt("SelectedCharacter", 0);
        if (selected < 0 || selected >= characters.childCount) selected = 0;
        animator = characters.GetChild(selected).GetComponent<Animator>();

        if (snowTrailParticles != null)
        {
            SnowSpray.Setup(snowTrailParticles, 1.1f, minRate);

            // El objeto SnowFX ya apunta hacia atrás: se inclina el cono un poco hacia arriba
            ParticleSystem.ShapeModule shape = snowTrailParticles.shape;
            shape.rotation = new Vector3(-25f, 0f, 0f);
        }
    }

    void Update()
    {
        if (snowTrailParticles == null) return;

        float speed01 = Mathf.Clamp01(rb.linearVelocity.magnitude / speedForMaxRate);
        ParticleSystem.EmissionModule emission = snowTrailParticles.emission;
        emission.rateOverTime = Mathf.Lerp(minRate, maxRate, speed01);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer != LayerMask.NameToLayer("Floor")) return;

        if (snowTrailParticles != null)
        {
            snowTrailParticles.Play();
            snowTrailParticles.Emit(landingBurst);
        }
        if (animator != null) animator.SetBool("isJumping", false);
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.layer != LayerMask.NameToLayer("Floor")) return;

        if (snowTrailParticles != null) snowTrailParticles.Stop();
        if (animator != null) animator.SetBool("isJumping", true);
    }
}
