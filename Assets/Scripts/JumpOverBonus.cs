using UnityEngine;

// Da puntos extra cuando el jugador salta por encima de este obstáculo (roca o bola de nieve)
// sin tocarlo. Si lo toca, el obstáculo se rompe y ya no da puntos.
public class JumpOverBonus : MonoBehaviour
{
    [SerializeField] private int points = 5;

    PlayerController player;
    float lastPlayerX;
    bool given;

    void Start()
    {
        player = FindAnyObjectByType<PlayerController>();
        if (player != null) lastPlayerX = player.transform.position.x;
    }

    void Update()
    {
        if (given || player == null) return;

        float playerX = player.transform.position.x;
        float myX = transform.position.x;

        // El jugador acaba de pasar por encima (de izquierda a derecha) y está en el aire
        bool passedOver = lastPlayerX < myX && playerX >= myX;
        if (passedOver && !player.IsGrounded && !player.IsInvulnerable)
        {
            given = true;
            GameSession.AddPoints(points);

            ScoreManager hud = FindAnyObjectByType<ScoreManager>();
            if (hud != null) hud.ShowMessage("¡Salto! +" + points, 0.8f);
            Narrator.Say("bien");
        }

        lastPlayerX = playerX;
    }
}
