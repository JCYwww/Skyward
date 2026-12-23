using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ResultOverlayController : MonoBehaviour
{
    [Header("關聯")]
    [SerializeField] private MissionManager missionManager;

    [Header("Overlay 根節點與面板")]
    [SerializeField] private GameObject overlayRoot;     // 預設關閉
    [SerializeField] private GameObject gameplayHUD;
    [SerializeField] private GameObject backgroundObject;
    [SerializeField] private GameObject passObject;
    [SerializeField] private GameObject fallObject;
    [SerializeField] private GameObject[] starObjects;   // star_1, star_2, star_3

    [Header("結束時要停用的玩法物件（不要放 XR Origin / 本腳本）")]
    [SerializeField] private GameObject[] gameplayObjectsToDisable;
    [SerializeField] private Behaviour[] behavioursToDisable; // 例如 BirdController、EatPromptUI

    private void Awake()
    {
        if (missionManager == null)
            missionManager = FindFirstObjectByType<MissionManager>();

        if (overlayRoot != null)
            overlayRoot.SetActive(false);
    }

    private void OnEnable()
    {
        if (missionManager != null)
            missionManager.OnGameEnded += HandleGameEnded;
    }

    private void OnDisable()
    {
        if (missionManager != null)
            missionManager.OnGameEnded -= HandleGameEnded;
    }

    private void HandleGameEnded(string reason)
    {
        // 1. 停用玩法物件與互動元件
        foreach (var go in gameplayObjectsToDisable ?? System.Array.Empty<GameObject>())
            if (go != null) go.SetActive(false);

        foreach (var b in behavioursToDisable ?? System.Array.Empty<Behaviour>())
            if (b != null) b.enabled = false;

        // 2. 直接向 MissionManager 取當局星星數（找不到才 fallback 讀 PlayerPrefs）
        int stars = missionManager != null
            ? missionManager.GetPreviewStars(reason)
            : PlayerPrefs.GetInt(MissionManager.ResultStarsKey, 0);

        bool isPass = reason == "MissionComplete" || reason == "ReachGoal";

        if (backgroundObject != null) backgroundObject.SetActive(true);
        if (passObject != null) passObject.SetActive(isPass);
        if (fallObject != null) fallObject.SetActive(!isPass);

        int activeStars = isPass ? stars : 0;
        if (starObjects != null)
        {
            for (int i = 0; i < starObjects.Length; i++)
                if (starObjects[i] != null) starObjects[i].SetActive(i < activeStars);
        }

        // 3. 顯示 Overlay
        if (overlayRoot != null)
        {
            VRMenuCanvas.PrepareWorldMenu(overlayRoot.GetComponent<Canvas>());
            overlayRoot.SetActive(true);
            if (gameplayHUD != null && !overlayRoot.transform.IsChildOf(gameplayHUD.transform))
                gameplayHUD.SetActive(false);
        }

        Debug.Log($"[Overlay] reason={reason}, stars={activeStars}, root={overlayRoot?.name}, bg={backgroundObject?.activeSelf}, pass={passObject?.activeSelf}, fall={fallObject?.activeSelf}");
    }

    public void PlayAgain()
    {
        Time.timeScale = 1f;
        PlayerPrefs.DeleteKey(MissionManager.ResultReasonKey);
        PlayerPrefs.DeleteKey(MissionManager.ResultFoodCountKey);
        PlayerPrefs.DeleteKey(MissionManager.ResultTargetFoodKey);
        PlayerPrefs.DeleteKey(MissionManager.ResultStarsKey);
        PlayerPrefs.Save();

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void BackToMainMenu(string mainMenuSceneName = "MainMenu")
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}
