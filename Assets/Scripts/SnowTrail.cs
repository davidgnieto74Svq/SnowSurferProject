using UnityEngine;

// Nieve que suelta la tabla del jugador.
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

    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        SnowSpray.Setup(snowTrailParticles, 1.1f, minRate);

        // El objeto SnowFX ya apunta hacia atrás: se inclina el cono un poco hacia arriba
        ParticleSystem.ShapeModule shape = snowTrailParticles.shape;
        shape.rotation = new Vector3(-25f, 0f, 0f);
    }

    void Update()
    {
        float speed01 = Mathf.Clamp01(rb.linearVelocity.magnitude / speedForMaxRate);
        ParticleSystem.EmissionModule emission = snowTrailParticles.emission;
        emission.rateOverTime = Mathf.Lerp(minRate, maxRate, speed01);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer != LayerMask.NameToLayer("Floor")) return;

        snowTrailParticles.Play();
        snowTrailParticles.Emit(landingBurst);
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.layer != LayerMask.NameToLayer("Floor")) return;

        snowTrailParticles.Stop();
    }
}
