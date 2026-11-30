using System.Collections.Generic;
using UnityEngine;
using TMPro;

// Pantalla final: enseña los puntos totales, pide el nombre si está entre los 3 mejores
// y enseña la tabla con los 3 mejores jugadores.
public class WinScreen : MonoBehaviour
{
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text highScoresText;
    // Panel con la casilla del nombre y el botón de guardar
    [SerializeField] private GameObject nameEntry;
    [SerializeField] private TMP_InputField nameInput;

    bool saved;

    void Start()
    {
        finalScoreText.text = "Puntos totales: " + GameSession.Score;

        bool isHighScore = HighScores.IsHighScore(GameSession.Score);
        nameEntry.SetActive(isHighScore);

        if (isHighScore)
        {
            nameInput.text = "";
            nameInput.Select();
            nameInput.ActivateInputField();
        }

        ShowHighScores();
    }

    // Lo llama el botón "Guardar" (y la tecla Enter en la casilla del nombre)
    public void SaveName()
    {
        if (saved) return;
        saved = true;

        string playerName = nameInput.text.Trim();
        if (playerName.Length == 0) playerName = "Jugador";
        if (playerName.Length > 12) playerName = playerName.Substring(0, 12);

        HighScores.Add(playerName, GameSession.Score);
        nameEntry.SetActive(false);
        ShowHighScores();
    }

    private void ShowHighScores()
    {
        List<HighScores.Entry> entries = HighScores.Load();
        string text = "MEJORES PUNTUACIONES\n";

        for (int i = 0; i < HighScores.MaxEntries; i++)
        {
            if (i < entries.Count)
                text += "\n" + (i + 1) + ". " + entries[i].name + "   " + entries[i].score;
            else
                text += "\n" + (i + 1) + ". ---";
        }
        highScoresText.text = text;
    }
}
