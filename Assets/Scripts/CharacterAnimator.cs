using UnityEngine;

// Anima al personaje elegido según lo que hace el jugador:
// desliza sobre la tabla en el suelo, sube y cae en el aire, y hace "golpe" al chocar.
// Se pone en cada personaje (hijo de "Characters", dentro del jugador).
[RequireComponent(typeof(Animator))]
public class CharacterAnimator : MonoBehaviour
{
    // Tiempo en el aire antes de cambiar a saltar o caer (así los baches pequeños no cuentan)
    [SerializeField] private float airTimeForJump = 0.12f;

    static readonly int InAir = Animator.StringToHash("inAir");
    static readonly int Rising = Animator.StringToHash("rising");
    static readonly int Crash = Animator.StringToHash("crash");

    Animator animator;
    PlayerController player;
    CrashDetector crashDetector;
    Rigidbody2D body;
    float airTime;
    bool crashShown;

    void Start()
    {
        animator = GetComponent<Animator>();
        player = GetComponentInParent<PlayerController>();
        crashDetector = GetComponentInParent<CrashDetector>();
        body = GetComponentInParent<Rigidbody2D>();
    }

    void Update()
    {
        if (crashDetector.HasCrashed)
        {
            // La animación de golpe solo una vez
            if (!crashShown) animator.SetTrigger(Crash);
            crashShown = true;
            return;
        }

        airTime = player.IsGrounded ? 0f : airTime + Time.deltaTime;

        animator.SetBool(InAir, airTime >= airTimeForJump);
        animator.SetBool(Rising, body.linearVelocity.y > 0f);
    }
}
