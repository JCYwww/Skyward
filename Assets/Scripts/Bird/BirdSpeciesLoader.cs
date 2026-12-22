using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BirdSpeciesLoader : MonoBehaviour
{
    [Header("順序需與選角畫面 birds[] 一致（0=Pigeon, 1=Sparrow）")]
    [SerializeField] private BirdSpeciesData[] allSpeciesData;

    [Header("關聯元件（不填會自動抓）")]
    [SerializeField] private SurvivalManager survivalManager;
    // 之後若要把速度/轉向也寫進 BirdSpeciesData，這裡也可以再接 FlightController / GroundMovementController

    private void Awake()
    {
        if (survivalManager == null)
            survivalManager = GetComponent<SurvivalManager>();

        int selectedIndex = PlayerPrefs.GetInt("SelectedBird", 0);
        if (allSpeciesData == null || allSpeciesData.Length == 0) return;

        selectedIndex = Mathf.Clamp(selectedIndex, 0, allSpeciesData.Length - 1);
        BirdSpeciesData data = allSpeciesData[selectedIndex];

        if (survivalManager != null && data != null)
        {
            survivalManager.ApplySpeciesData(data, true);
            Debug.Log($"[鳥種套用] 已載入：{data.displayName} (index={selectedIndex})");
        }
    }
}
