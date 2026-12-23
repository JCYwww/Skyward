using UnityEngine;
using UnityEngine.SceneManagement;

public class GameStartMenu : MonoBehaviour
{
    public static bool hasStarted = false;

    public GameObject gameCanvas;

    void Start()
    {
        hasStarted = false;
        Time.timeScale = 1f;
        if (gameCanvas != null)
        {
            gameCanvas.SetActive(true);
            VRMenuCanvas.Prepare(gameCanvas.GetComponent<Canvas>());
        }
        Debug.Log($"[Startup] scene={SceneManager.GetActiveScene().name}, menu={gameCanvas?.activeInHierarchy}");
    }

    public void StartGame()
    {
        hasStarted = true;
        SceneManager.LoadScene("CharacterSelect");
    }
}