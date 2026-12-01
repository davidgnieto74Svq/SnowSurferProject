using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Controla al jugador: girar en el aire, ir más rápido (tecla W o turbo), saltar y pausa
// (Escape, el botón Start del mando o el botón PAUSA de la pantalla).
// Da puntos por cada vuelta completa en el aire, y más si se encadenan en el mismo salto
// (vuelta +100, doble vuelta +200, triple vuelta +300...).
// Ayudas para niños pequeños: si no se pulsa girar, se endereza solo antes de aterrizar,
// y el salto perdona si se pulsa un poco antes o un poco después.
public class PlayerController : MonoBehaviour
{
    [Header("Velocidad")]
    // Velocidad normal de la nieve (los Surface Effector del suelo)
    [SerializeField] private float baseSpeed = 15f;
    // Velocidad mientras se pulsa W o con el turbo
    [SerializeField] private float boostMultiplier = 30f;

    [Header("Salto y giro")]
    [SerializeField] private float jumpForce = 8f;
    [SerializeField] private float spinTorque = 3f;
    // Velocidad máxima de giro, en grados por segundo
    [SerializeField] private float maxSpinSpeed = 650f;

    [Header("Vueltas")]
    // Puntos de la primera vuelta; la segunda en el mismo salto da el doble, la tercera el triple...
    [SerializeField] private int pointsPerFlip = 100;
    // Un poco menos de 360 para que sea más fácil
    [SerializeField] private float degreesPerFlip = 340f;

    [Header("Ayudas para niños")]
    // Por debajo de esta altura, si no se pulsa girar, el personaje se endereza solo
    [SerializeField] private float landingHelpDistance = 2.5f;
    // Velocidad a la que se endereza, en grados por segundo
    [SerializeField] private float landingHelpSpeed = 300f;
    // Si pulsa saltar un poco antes de tocar el suelo, también salta
    [SerializeField] private float jumpBufferTime = 0.2f;
    // Si pulsa saltar justo después de dejar el suelo, también salta
    [SerializeField] private float coyoteTime = 0.15f;

    [Header("Referencias")]
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private GameObject pauseMenuPanel;
    [SerializeField] private AudioClip jumpSound;

    public bool IsGrounded => isGrounded;

    Rigidbody2D rb;
    AudioSource audioSource;
    CrashDetector crashDetector;
    // Todos los suelos (icebergs, plataformas, rampas) que empujan al jugador
    SurfaceEffector2D[] surfaceEffectors;

    InputAction moveAction;
    InputAction jumpAction;
    Vector2 moveValue;

    bool isGrounded;
    bool isPaused;
    float totalRotation;
    float previousRotation;
    // Vueltas hechas en el salto actual
    int flipsThisJump;
    float turboTimeLeft;
    float lastGroundedTime = -10f;
    float jumpPressedTime = -10f;

    void Start()
    {
        // Velocidad normal, o más lenta con la opción "Juego lento"
        Time.timeScale = GameSettings.GameSpeed;
        ShowSelectedCharacter();

        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");

        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        crashDetector = GetComponent<CrashDetector>();
        surfaceEffectors = FindObjectsByType<SurfaceEffector2D>();

        previousRotation = transform.eulerAngles.z;
    }

    void Update()
    {
        bool pausePressed = (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            || (Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame);
        if (pausePressed)
        {
            TogglePause();
        }

        // Después de chocar no se puede mover ni ganar puntos
        if (isPaused || HasCrashed()) return;

        moveValue = moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;

        Spin();
        UpdateSpeed();
        CountFlips();
        Jump();
    }

    void FixedUpdate()
    {
        if (HasCrashed()) return;
        HelpLanding();
    }

    // Lo llama el power-up de turbo
    public void ActivateTurbo(float seconds)
    {
        turboTimeLeft = Mathf.Max(turboTimeLeft, seconds);
    }

    private bool HasCrashed()
    {
        return crashDetector != null && crashDetector.HasCrashed;
    }

    // ---------- Controles ----------

    // Muestra solo el personaje elegido (son hijos del primer hijo del jugador)
    private void ShowSelectedCharacter()
    {
        Transform characters = transform.GetChild(0);
        int selected = PlayerPrefs.GetInt("SelectedCharacter", 0);

        // Si el número guardado no existe (por ejemplo, un personaje borrado), usa el primero
        if (selected < 0 || selected >= characters.childCount)
        {
            selected = 0;
            PlayerPrefs.SetInt("SelectedCharacter", 0);
        }

        characters.GetChild(selected).gameObject.SetActive(true);
    }

    private void Spin()
    {
        if (moveValue.x > 0f)
        {
            // Gira en el sentido de las agujas del reloj
            rb.AddTorque(-spinTorque);
        }
        else if (moveValue.x < 0f)
        {
            // Gira en sentido contrario a las agujas del reloj
            rb.AddTorque(spinTorque);
        }

        rb.angularVelocity = Mathf.Clamp(rb.angularVelocity, -maxSpinSpeed, maxSpinSpeed);
    }

    // Velocidad de la nieve: más rápida mientras se pulsa W (arriba) o con el turbo
    private void UpdateSpeed()
    {
        if (turboTimeLeft > 0f) turboTimeLeft -= Time.deltaTime;

        bool fast = moveValue.y > 0f || turboTimeLeft > 0f;
        float speed = fast ? boostMultiplier : baseSpeed;

        foreach (SurfaceEffector2D effector in surfaceEffectors)
        {
            effector.speed = speed;
        }
    }

    // Suma lo que gira en el aire. Cada vuelta completa da puntos, y más si se encadenan.
    private void CountFlips()
    {
        float currentRotation = transform.eulerAngles.z;

        if (isGrounded)
        {
            // Solo cuentan las vueltas en el aire
            totalRotation = 0f;
            flipsThisJump = 0;
        }
        else
        {
            totalRotation += Mathf.DeltaAngle(previousRotation, currentRotation);
        }

        if (Mathf.Abs(totalRotation) >= degreesPerFlip)
        {
            totalRotation = 0f;
            flipsThisJump++;
            GiveFlipPoints();
        }

        previousRotation = currentRotation;
    }

    private void GiveFlipPoints()
    {
        int points = pointsPerFlip * flipsThisJump;
        GameSession.AddPoints(points);

        string text = "¡Vuelta!";
        if (flipsThisJump == 2) text = "¡Doble vuelta!";
        if (flipsThisJump >= 3) text = "¡Triple vuelta!";

        scoreManager.ShowMessage(text + " +" + points, 1f);
        Narrator.Say("vuelta");
    }

    // Salto que perdona: funciona si se pulsa un poco antes de aterrizar o justo al dejar el suelo
    private void Jump()
    {
        bool jumpPressed = jumpAction != null
            ? jumpAction.WasPressedThisFrame()
            : Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;

        if (jumpPressed) jumpPressedTime = Time.time;
        if (isGrounded) lastGroundedTime = Time.time;

        bool wantsToJump = Time.time - jumpPressedTime <= jumpBufferTime;
        bool canJump = Time.time - lastGroundedTime <= coyoteTime;

        if (wantsToJump && canJump)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Max(rb.linearVelocity.y, 0f));
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            audioSource.PlayOneShot(jumpSound);

            isGrounded = false;
            jumpPressedTime = -10f;
            lastGroundedTime = -10f;
        }
    }

    // También lo llaman los botones PAUSA y SEGUIR de la pantalla
    public void TogglePause()
    {
        // Después de chocar ya no se puede pausar (el nivel va a empezar otra vez)
        if (HasCrashed()) return;

        isPaused = !isPaused;
        pauseMenuPanel.SetActive(isPaused);
        Time.timeScale = isPaused ? 0f : GameSettings.GameSpeed;
        Narrator.Say(isPaused ? "pausa" : "seguir");

        // En la pausa queda elegido el primer botón (SEGUIR): así se puede usar con teclado o mando
        if (isPaused && EventSystem.current != null)
        {
            Button firstButton = pauseMenuPanel.GetComponentInChildren<Button>();
            if (firstButton != null) EventSystem.current.SetSelectedGameObject(firstButton.gameObject);
        }
    }

    // ---------- Ayuda para aterrizar ----------

    // Al caer cerca del suelo SIN pulsar girar, la tabla se pone como la cuesta.
    // Si se está pulsando girar, no ayuda: así se pueden hacer volteretas hasta el final.
    private void HelpLanding()
    {
        if (isGrounded || rb.linearVelocity.y > 0f || moveValue.x != 0f) return;

        int floorMask = LayerMask.GetMask("Floor");
        RaycastHit2D hit = Physics2D.Raycast(rb.position, Vector2.down, landingHelpDistance, floorMask);
        if (!hit || hit.collider.isTrigger) return;

        float slopeAngle = Mathf.Atan2(hit.normal.y, hit.normal.x) * Mathf.Rad2Deg - 90f;
        rb.angularVelocity = 0f;
        rb.MoveRotation(Mathf.MoveTowardsAngle(rb.rotation, slopeAngle, landingHelpSpeed * Time.fixedDeltaTime));
    }

    // ---------- Colisiones ----------

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Floor"))
        {
            isGrounded = true;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Floor"))
        {
            isGrounded = false;
        }
    }
}
