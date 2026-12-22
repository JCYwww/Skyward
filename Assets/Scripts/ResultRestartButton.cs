using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ResultRestartButton : MonoBehaviour
{
    [Header("要重設的系統（可留空自動找）")]
    [SerializeField] private MissionManager missionManager;
    [SerializeField] private SurvivalManager survivalManager;

    [Header("結算面板與要恢復的 HUD")]
    [SerializeField] private GameObject resultOverlayRoot;
    [SerializeField] private Behaviour[] behavioursToEnable;

    [Header("若要直接整場重載可勾選")]
    [SerializeField] private bool reloadCurrentScene = false;

    public void RestartGame()
    {
        // 1. 避免暫停狀態卡住
        Time.timeScale = 1f;

        // 2. 選項 A：整包重載目前場景（最乾淨，不會殘留食物/狀態）
        if (reloadCurrentScene)
        {
            Scene current = SceneManager.GetActiveScene();
            SceneManager.LoadScene(current.name);
            return;
        }

        // 3. 選項 B：Overlay 原地重玩（關掉結算、開回 HUD、重置數值）
        if (resultOverlayRoot != null)
            resultOverlayRoot.SetActive(false);

        if (behavioursToEnable != null)
        {
            foreach (var b in behavioursToEnable)
            {
                if (b != null) b.enabled = true;
            }
        }

        if (missionManager == null)
            missionManager = FindFirstObjectByType<MissionManager>();
        if (survivalManager == null)
            survivalManager = FindFirstObjectByType<SurvivalManager>();

        // 依你專案實際有的 Reset 方法呼叫（若沒有就先在對應腳本補上）
        // missionManager?.ResetMission();
        // survivalManager?.ResetSurvival();
    }
}
