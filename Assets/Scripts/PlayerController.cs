using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Controla al jugador: girar en el aire, ir más rápido (tecla W o turbo), saltar, pausa
// y dar puntos por cada vuelta completa en el aire.
// También tiene ayudas para niños pequeños: se endereza solo antes de aterrizar,
// el salto perdona si pulsas un poco antes o después, tropezar en vez de chocar,
// y reaparecer un poco antes del sitio donde se chocó.
public class PlayerController : MonoBehaviour
{
    [Header("Velocidad")]
    // Velocidad normal de la nieve (los Surface Effector del suelo)
    [SerializeField] private float baseSpeed = 15f;
    // Velocidad mientras se pulsa W o con el turbo
    [SerializeField] private float boostMultiplier = 30f;

    [Header("Salto y giro")]
    [SerializeField] private float jumpForce = 8f;
    [SerializeField] private float spinTorque = 2f;
    // Velocidad máxima de giro, en grados por segundo
    [SerializeField] private float maxSpinSpeed = 500f;

    [Header("Vueltas")]
    [SerializeField] private int pointsPerFlip = 100;
    // Un poco menos de 360 para que sea más fácil
    [SerializeField] private float degreesPerFlip = 340f;

    [Header("Ayudas para niños")]
    // Por debajo de esta altura el personaje se endereza solo
    [SerializeField] private float landingHelpDistance = 3.5f;
    // Velocidad a la que se endereza, en grados por segundo
    [SerializeField] private float landingHelpSpeed = 400f;
    // Si pulsa saltar un poco antes de tocar el suelo, también salta
    [SerializeField] private float jumpBufferTime = 0.2f;
    // Si pulsa saltar justo después de dejar el suelo, también salta
    [SerializeField] private float coyoteTime = 0.15f;
    // Parte de la velocidad que conserva al tropezar con una roca o una bola
    [SerializeField] private float stumbleSlowdown = 0.4f;
    // Reaparece donde estaba hace estos segundos
    [SerializeField] private float respawnSecondsBack = 1.5f;
    // Segundos sin poder chocar después de reaparecer
    [SerializeField] private float invulnerableTime = 2f;

    [Header("Referencias")]
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private GameObject pauseMenuPanel;
    [SerializeField] private AudioClip jumpSound;

    public bool IsInvulnerable => Time.time < invulnerableUntil;
    public bool IsGrounded => isGrounded;

    Rigidbody2D rb;
    AudioSource audioSource;
    CrashDetector crashDetector;
    // Todos los suelos (icebergs, plataformas, rampas) que empujan al jugador
    SurfaceEffector2D[] surfaceEffectors;
    // El personaje elegido en la pantalla de personajes
    GameObject character;

    InputAction moveAction;
    InputAction jumpAction;
    Vector2 moveValue;

    bool isGrounded;
    bool isPaused;
    float totalRotation;
    float previousRotation;
    float turboTimeLeft;
    float lastGroundedTime = -10f;
    float jumpPressedTime = -10f;
    float invulnerableUntil;

    // Sitios seguros por donde iba deslizando (para reaparecer allí)
    readonly List<Vector2> safePositions = new List<Vector2>();
    readonly List<float> safeTimes = new List<float>();
    float nextSafeRecordTime;

    void Start()
    {
        Time.timeScale = 1f;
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
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            TogglePause();
        }

        // Después de chocar no se puede mover ni ganar puntos
        if (isPaused || (crashDetector != null && crashDetector.HasCrashed)) return;

        moveValue = moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;

        Spin();
        UpdateSpeed();
        CountFlips();
        Jump();
    }

    void FixedUpdate()
    {
        if (crashDetector != null && crashDetector.HasCrashed) return;

        HelpLanding();
        RecordSafePosition();
    }

    // ---------- Métodos públicos (los llaman otros scripts) ----------

    // Lo llama el power-up de turbo
    public void ActivateTurbo(float seconds)
    {
        turboTimeLeft = Mathf.Max(turboTimeLeft, seconds);
    }

    // Choca con una roca o una bola: pierde velocidad y da un saltito, pero no pierde vida
    public void Stumble()
    {
        if (IsInvulnerable) return;

        rb.linearVelocity *= stumbleSlowdown;
        rb.AddForce(Vector2.up * 3f, ForceMode2D.Impulse);
        invulnerableUntil = Time.time + 0.5f;

        scoreManager.ShowMessage("¡Ups!", 1f);
        Narrator.Say("ups");
    }

    // Vuelve a la nieve un poco antes del sitio donde se chocó
    public void Respawn()
    {
        Vector2 position = GetRespawnPosition();

        rb.position = position + Vector2.up * 0.5f;
        rb.rotation = 0f;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        transform.SetPositionAndRotation(rb.position, Quaternion.identity);

        totalRotation = 0f;
        previousRotation = 0f;
        turboTimeLeft = 0f;
        invulnerableUntil = Time.time + invulnerableTime;

        StartCoroutine(Blink(invulnerableTime));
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

        character = characters.GetChild(selected).gameObject;
        character.SetActive(true);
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

    // Suma lo que gira en el aire. Cada vuelta completa da puntos.
    private void CountFlips()
    {
        float currentRotation = transform.eulerAngles.z;

        if (isGrounded)
        {
            // Solo cuentan las vueltas en el aire
            totalRotation = 0f;
        }
        else
        {
            totalRotation += Mathf.DeltaAngle(previousRotation, currentRotation);
        }

        if (Mathf.Abs(totalRotation) >= degreesPerFlip)
        {
            totalRotation = 0f;
            scoreManager.AddPoints(pointsPerFlip);
            scoreManager.ShowMessage("¡Vuelta! +" + pointsPerFlip, 1f);
            Narrator.Say("vuelta");
        }

        previousRotation = currentRotation;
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

    private void TogglePause()
    {
        isPaused = !isPaused;
        pauseMenuPanel.SetActive(isPaused);
        Time.timeScale = isPaused ? 0f : 1f;
    }

    // ---------- Ayudas para niños ----------

    // Al caer cerca del suelo, la tabla se pone como la cuesta,
    // así es muy difícil aterrizar de cabeza
    private void HelpLanding()
    {
        if (isGrounded || rb.linearVelocity.y > 0f) return;

        int floorMask = LayerMask.GetMask("Floor");
        RaycastHit2D hit = Physics2D.Raycast(rb.position, Vector2.down, landingHelpDistance, floorMask);
        if (!hit || hit.collider.isTrigger) return;

        float slopeAngle = Mathf.Atan2(hit.normal.y, hit.normal.x) * Mathf.Rad2Deg - 90f;
        rb.angularVelocity = 0f;
        rb.MoveRotation(Mathf.MoveTowardsAngle(rb.rotation, slopeAngle, landingHelpSpeed * Time.fixedDeltaTime));
    }

    // Cada 0,25 s, si va deslizando por la nieve, guarda la posición
    private void RecordSafePosition()
    {
        if (!isGrounded || Time.time < nextSafeRecordTime) return;
        nextSafeRecordTime = Time.time + 0.25f;

        safePositions.Add(rb.position);
        safeTimes.Add(Time.time);

        // Solo guarda los últimos 10 segundos
        if (safePositions.Count > 40)
        {
            safePositions.RemoveAt(0);
            safeTimes.RemoveAt(0);
        }
    }

    private Vector2 GetRespawnPosition()
    {
        if (safePositions.Count == 0) return rb.position;

        // La posición más nueva que se guardó hace al menos respawnSecondsBack segundos
        for (int i = safePositions.Count - 1; i >= 0; i--)
        {
            if (Time.time - safeTimes[i] >= respawnSecondsBack) return safePositions[i];
        }
        return safePositions[0];
    }

    // El personaje parpadea mientras no se puede chocar
    private IEnumerator Blink(float seconds)
    {
        SpriteRenderer[] renderers = character.GetComponentsInChildren<SpriteRenderer>(true);
        float end = Time.time + seconds;
        bool visible = true;

        while (Time.time < end)
        {
            visible = !visible;
            foreach (SpriteRenderer r in renderers) r.enabled = visible;
            yield return new WaitForSeconds(0.1f);
        }

        foreach (SpriteRenderer r in renderers) r.enabled = true;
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
