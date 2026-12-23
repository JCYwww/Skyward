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
        VRMenuCanvas.PrepareWorldMenu(GetComponentInParent<Canvas>());
        Time.timeScale = 1f;

        string reason = PlayerPrefs.GetString(MissionManager.ResultReasonKey, "Starved");
        int stars = PlayerPrefs.GetInt(MissionManager.ResultStarsKey, 0);

        bool isPass = reason == "MissionComplete" || reason == "ReachGoal";

        if (backgroundObject != null) backgroundObject.SetActive(true);
        if (passObject != null) passObject.SetActive(isPass);
        if (fallObject != null) fallObject.SetActive(!isPass);

        ApplyStars(isPass ? stars : 0);
        CreateNavigationButton("Play Again", -140f, PlayAgain);
        CreateNavigationButton("Main Menu", 140f, BackToMainMenu);
    }

    private void CreateNavigationButton(string label, float x, UnityEngine.Events.UnityAction action)
    {
        var canvas = GetComponentInParent<Canvas>();
        if (canvas == null) canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null) return;
        var root = new GameObject(label, typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Button));
        var rect = (RectTransform)root.transform;
        rect.SetParent(canvas.transform, false);
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.08f);
        rect.sizeDelta = new Vector2(240f, 60f);
        rect.anchoredPosition = new Vector2(x, 0f);
        root.GetComponent<UnityEngine.UI.Button>().onClick.AddListener(action);
        var text = new GameObject("Label", typeof(RectTransform), typeof(TMPro.TextMeshProUGUI));
        var textRect = (RectTransform)text.transform;
        textRect.SetParent(rect, false);
        textRect.anchorMin = Vector2.zero; textRect.anchorMax = Vector2.one;
        textRect.offsetMin = textRect.offsetMax = Vector2.zero;
        var tmp = text.GetComponent<TMPro.TextMeshProUGUI>();
        tmp.text = label; tmp.fontSize = 26; tmp.color = Color.black;
        tmp.alignment = TMPro.TextAlignmentOptions.Center; tmp.raycastTarget = false;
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
        MissionManager.ClearResult();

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
