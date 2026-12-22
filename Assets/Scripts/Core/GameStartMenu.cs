using UnityEngine;
using UnityEngine.SceneManagement;

public class GameStartMenu : MonoBehaviour
{
    public static bool hasStarted = false;

    public GameObject gameCanvas;

    void Start()
    {
        gameCanvas.SetActive(!hasStarted);
    }

    public void StartGame()
    {
        hasStarted = true;
        SceneManager.LoadScene("CharacterSelect");
    }
}