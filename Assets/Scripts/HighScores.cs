using System.Collections.Generic;
using UnityEngine;

// Guarda las 3 mejores puntuaciones (nombre y puntos) con PlayerPrefs,
// así se conservan aunque se cierre el juego.
public static class HighScores
{
    public const int MaxEntries = 3;

    public struct Entry
    {
        public string name;
        public int score;
    }

    public static List<Entry> Load()
    {
        List<Entry> entries = new List<Entry>();
        for (int i = 0; i < MaxEntries; i++)
        {
            if (!PlayerPrefs.HasKey("HighScoreName" + i)) break;

            entries.Add(new Entry
            {
                name = PlayerPrefs.GetString("HighScoreName" + i),
                score = PlayerPrefs.GetInt("HighScoreValue" + i)
            });
        }
        return entries;
    }

    // Devuelve true si la puntuación es suficiente para entrar en el top 3
    public static bool IsHighScore(int score)
    {
        if (score <= 0) return false;

        List<Entry> entries = Load();
        return entries.Count < MaxEntries || score > entries[entries.Count - 1].score;
    }

    public static void Add(string playerName, int score)
    {
        List<Entry> entries = Load();
        entries.Add(new Entry { name = playerName, score = score });

        // Ordena de mayor a menor
        entries.Sort((a, b) => b.score.CompareTo(a.score));

        for (int i = 0; i < MaxEntries && i < entries.Count; i++)
        {
            PlayerPrefs.SetString("HighScoreName" + i, entries[i].name);
            PlayerPrefs.SetInt("HighScoreValue" + i, entries[i].score);
        }
        PlayerPrefs.Save();
    }
}
