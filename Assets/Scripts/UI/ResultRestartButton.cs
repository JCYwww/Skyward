using UnityEngine;
using UnityEngine.SceneManagement;

public class ResultRestartButton : MonoBehaviour
{
    public void RestartGame()
    {
        Time.timeScale = 1f;
        MissionManager.ClearResult();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
