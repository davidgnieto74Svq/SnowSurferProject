using UnityEngine;

// Bola de nieve enemiga. Cuando el jugador se acerca, rueda hacia él por el suelo,
// crece mientras rueda y suelta nieve por detrás. Si toca al jugador, el jugador tropieza
// (no pierde vida) y la bola se rompe en nieve.
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class Enemy : MonoBehaviour
{
    [Header("Movimiento")]
    // Velocidad hacia el jugador
    [SerializeField] private float speed = 6f;
    // Empieza a moverse cuando el jugador está a esta distancia
    [SerializeField] private float activationDistance = 30f;
    // Elige la capa "Floor" en el Inspector
    [SerializeField] private LayerMask floorLayer;
    // El rayo que busca el suelo empieza esta altura por encima de la bola
    [SerializeField] private float rayStartHeight = 2f;
    // Largo extra del rayo por debajo de la bola
    [SerializeField] private float groundCheckDistance = 1.5f;
    // Solo si no rueda: lo rápido que se inclina con la cuesta
    [SerializeField] private float rotationSpeed = 10f;

    [Header("Bola de nieve")]
    // Gira al moverse (en vez de inclinarse con la cuesta)
    [SerializeField] private bool rollLikeBall = true;
    // Tamaño que gana por cada unidad que rueda
    [SerializeField] private float growthPerUnit = 0.03f;
    // Tamaño máximo (1,35 = un 35 % más grande), así se puede seguir saltando
    [SerializeField] private float maxSizeMultiplier = 1.35f;
    // Suelta nieve por detrás mientras rueda por el suelo
    [SerializeField] private bool snowSpray = true;

    Rigidbody2D rb;
    Collider2D ownCollider;
    Transform player;
    ContactFilter2D floorFilter;
    readonly RaycastHit2D[] rayHits = new RaycastHit2D[4];

    bool isActive;
    bool onFloor;
    Vector2 floorPoint;
    // Distancia del centro a la parte de abajo del collider
    float groundOffset;
    float startGroundOffset;
    // Gravedad hecha a mano, solo cuando no hay suelo debajo
    float verticalVelocity;
    Vector3 startScale;
    float distanceRolled;
    float rollAngle;
    ParticleSystem spray;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        ownCollider = GetComponent<Collider2D>();

        // Cinemático: la gravedad y la nieve no lo mueven, lo mueve este script
        rb.bodyType = RigidbodyType2D.Kinematic;

        if (rollLikeBall) SetupRollingBall();
        if (snowSpray) SetupSpray();

        floorFilter = new ContactFilter2D();
        floorFilter.SetLayerMask(floorLayer);

        groundOffset = transform.position.y - ownCollider.bounds.min.y;
        startGroundOffset = groundOffset;
        startScale = transform.localScale;

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null) player = playerObject.transform;
    }

    void FixedUpdate()
    {
        // Espera a que el jugador esté cerca, así la bola no se va antes de verla
        if (!isActive && player != null &&
            Vector2.Distance(player.position, rb.position) <= activationDistance)
        {
            isActive = true;
        }

        MoveAlongFloor(isActive ? speed : 0f);
        if (isActive) Grow();
        UpdateSpray();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.rigidbody == null) return;

        PlayerController playerController = collision.rigidbody.GetComponent<PlayerController>();
        if (playerController == null || playerController.IsInvulnerable) return;

        playerController.Stumble();
        SnowSpray.Burst(transform.position, 60, 2f, Color.white);
        Destroy(gameObject);
    }

    void OnDestroy()
    {
        if (spray != null) Destroy(spray.gameObject);
    }

    // ---------- Preparación ----------

    private void SetupRollingBall()
    {
        // Misma escala en X e Y, así la bola es redonda al girar
        float size = (transform.localScale.x + transform.localScale.y) * 0.5f;
        transform.localScale = new Vector3(size, size, transform.localScale.z);

        // Una caja girando tendría esquinas invisibles: se usa un collider redondo
        BoxCollider2D box = ownCollider as BoxCollider2D;
        if (box == null) return;

        CircleCollider2D circle = gameObject.AddComponent<CircleCollider2D>();
        SpriteRenderer sprite = GetComponent<SpriteRenderer>();

        // Radio un poco más pequeño que el dibujo, así rozar el borde no es injusto
        circle.radius = sprite != null && sprite.sprite != null
            ? sprite.sprite.bounds.extents.x * 0.92f
            : Mathf.Max(box.size.x, box.size.y) * 0.5f;
        circle.offset = box.offset;

        box.enabled = false;
        ownCollider = circle;
        Physics2D.SyncTransforms();
    }

    private void SetupSpray()
    {
        spray = SnowSpray.Create(name + " Spray", 1.3f, 70f);
        // Cono hacia la derecha (detrás de la bola, que rueda hacia la izquierda) y un poco hacia arriba
        spray.transform.rotation = Quaternion.Euler(-35f, 90f, 0f);
    }

    // ---------- Movimiento ----------

    // Mantiene la bola sobre el suelo y la mueve por la cuesta hacia la izquierda (hacia el jugador).
    // Con moveSpeed = 0 se queda quieta en el suelo.
    private void MoveAlongFloor(float moveSpeed)
    {
        Vector2 rayOrigin = rb.position + Vector2.up * rayStartHeight;
        float rayLength = rayStartHeight + groundOffset + groundCheckDistance;
        RaycastHit2D hit = FindFloor(rayOrigin, rayLength);

        onFloor = hit;
        if (!hit)
        {
            // En el aire: un cuerpo cinemático no tiene gravedad, así que se pone a mano
            verticalVelocity += Physics2D.gravity.y * Time.fixedDeltaTime;
            Vector2 velocity = new Vector2(-moveSpeed, verticalVelocity);
            rb.MovePosition(rb.position + velocity * Time.fixedDeltaTime);
            return;
        }

        verticalVelocity = 0f;
        floorPoint = hit.point;

        // Dirección paralela al suelo, hacia la izquierda
        Vector2 tangent = new Vector2(-hit.normal.y, hit.normal.x);

        // Coloca la bola sobre el suelo moviéndola solo en vertical. Al dividir entre normal.y
        // la distancia a la cuesta queda igual a groundOffset (si no, resbalaría cuesta abajo).
        float heightAboveHit = groundOffset / Mathf.Max(hit.normal.y, 0.1f);
        Vector2 surfacePosition = new Vector2(rb.position.x, hit.point.y + heightAboveHit);
        rb.MovePosition(surfacePosition + tangent * (moveSpeed * Time.fixedDeltaTime));

        if (rollLikeBall)
        {
            // Rodar hacia la izquierda = girar al contrario de las agujas del reloj.
            // Ángulo girado = distancia / radio.
            float radius = Mathf.Max(groundOffset, 0.1f);
            rollAngle += moveSpeed * Time.fixedDeltaTime / radius * Mathf.Rad2Deg;
            rb.MoveRotation(rollAngle);
        }
        else
        {
            float targetAngle = Mathf.Atan2(hit.normal.y, hit.normal.x) * Mathf.Rad2Deg - 90f;
            rb.MoveRotation(Mathf.LerpAngle(rb.rotation, targetAngle, rotationSpeed * Time.fixedDeltaTime));
        }
    }

    // Devuelve el suelo más cercano debajo que NO sea el propio collider de la bola
    private RaycastHit2D FindFloor(Vector2 origin, float length)
    {
        int count = Physics2D.Raycast(origin, Vector2.down, floorFilter, rayHits, length);
        for (int i = 0; i < count; i++)
        {
            if (rayHits[i].collider != ownCollider) return rayHits[i];
        }
        return default;
    }

    // ---------- Efectos de la bola ----------

    // Como una bola de nieve de verdad: cuanto más rueda, más grande se hace
    private void Grow()
    {
        distanceRolled += speed * Time.fixedDeltaTime;
        float size = Mathf.Min(1f + distanceRolled * growthPerUnit, maxSizeMultiplier);
        transform.localScale = startScale * size;

        // Bola más grande: su centro está más alto
        groundOffset = startGroundOffset * size;
    }

    // La nieve sigue la parte de abajo de la bola y solo sale mientras rueda por el suelo
    private void UpdateSpray()
    {
        if (spray == null) return;

        if (isActive && onFloor)
        {
            spray.transform.position = new Vector3(floorPoint.x + groundOffset * 0.4f, floorPoint.y + 0.15f, 0f);
            if (!spray.isPlaying) spray.Play();
        }
        else if (spray.isPlaying)
        {
            spray.Stop();
        }
    }

    // Dibuja el rayo que busca el suelo en la vista Scene (ayuda a ajustar rayStartHeight y groundCheckDistance)
    void OnDrawGizmosSelected()
    {
        float extents = groundOffset > 0f ? groundOffset : transform.position.y - GetComponent<Collider2D>().bounds.min.y;
        Vector3 origin = transform.position + Vector3.up * rayStartHeight;
        Gizmos.color = Color.red;
        Gizmos.DrawLine(origin, origin + Vector3.down * (rayStartHeight + extents + groundCheckDistance));
    }
}
