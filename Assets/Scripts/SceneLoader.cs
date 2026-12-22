
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    // 開始畫面
    public void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    // 角色選擇
    public void LoadCharacterSelect()
    {
        SceneManager.LoadScene("CharacterSelect");
    }

    // 試玩飛行
    public void LoadFlightTutorial()
    {
        SceneManager.LoadScene("FlightTutorial");
    }

    // 正式遊玩
    public void LoadGameplay()
    {
        SceneManager.LoadScene("Gameplay");
    }

    // 遊戲結算
    public void LoadResult()
    {
        SceneManager.LoadScene("Result");
    }

    // 離開遊戲
    public void QuitGame()
    {
        Application.Quit();
    }
}
