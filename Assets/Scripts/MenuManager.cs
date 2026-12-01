using UnityEngine;
using UnityEngine.SceneManagement;

// Métodos para los botones de los menús (se asignan en el OnClick de cada botón).
public class MenuManager : MonoBehaviour
{
    // ---------- Juego ----------

    // Botón "Jugar" del menú: ir a elegir personaje (al elegirlo empieza la partida)
    public void PlayGame()
    {
        SceneManager.LoadScene("Characters");
    }

    // Tarjetas de personaje: guarda el elegido y empieza la partida (sencillo para niños pequeños)
    public void SelectCharacter(int characterIndex)
    {
        PlayerPrefs.SetInt("SelectedCharacter", characterIndex);
        StartGame();
    }

    public void StartGame()
    {
        // Partida nueva: 0 puntos y 3 vidas
        GameSession.StartNewGame();
        SceneManager.LoadScene("Level1");
    }

    public void ExitGame()
    {
        Application.Quit();
    }

    // ---------- Pantallas ----------

    public void GoToMenu()
    {
        SceneManager.LoadScene("Menu");
    }

    public void GoToCharacters()
    {
        SceneManager.LoadScene("Characters");
    }

    public void GoToHowToPlay()
    {
        SceneManager.LoadScene("HowToPlay");
    }

    public void GoToCredits()
    {
        SceneManager.LoadScene("Credit");
    }

    public void GoToOptions()
    {
        SceneManager.LoadScene("Options");
    }
}
