using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ResultUIController : MonoBehaviour
{
    [Header("結算面板")]
    [SerializeField] private GameObject backgroundObject;
    [SerializeField] private GameObject passObject;
    [SerializeField] private GameObject fallObject;

    [Header("星星顯示（由左到右）")]
    [SerializeField] private GameObject[] starObjects;

    [Header("按鈕跳轉場景名稱")]
    [SerializeField] private string gameplaySceneName = "Gameplay";
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private void Start()
    {
        Time.timeScale = 1f;

        string reason = PlayerPrefs.GetString(MissionManager.ResultReasonKey, "Starved");
        int stars = PlayerPrefs.GetInt(MissionManager.ResultStarsKey, 0);

        bool isPass = reason == "MissionComplete" || reason == "ReachGoal";

        if (backgroundObject != null) backgroundObject.SetActive(true);
        if (passObject != null) passObject.SetActive(isPass);
        if (fallObject != null) fallObject.SetActive(!isPass);

        ApplyStars(isPass ? stars : 0);
    }

    private void ApplyStars(int starCount)
    {
        if (starObjects == null) return;

        for (int i = 0; i < starObjects.Length; i++)
        {
            if (starObjects[i] != null)
                starObjects[i].SetActive(i < starCount);
        }
    }

    public void PlayAgain()
    {
        Time.timeScale = 1f;
        PlayerPrefs.DeleteKey(MissionManager.ResultReasonKey);
        PlayerPrefs.DeleteKey(MissionManager.ResultStarsKey);
        PlayerPrefs.Save();

        if (!string.IsNullOrEmpty(gameplaySceneName))
            SceneManager.LoadScene(gameplaySceneName);
    }

    public void BackToMainMenu()
    {
        Time.timeScale = 1f;
        if (!string.IsNullOrEmpty(mainMenuSceneName))
            SceneManager.LoadScene(mainMenuSceneName);
    }
}
