using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BirdSpeciesLoader : MonoBehaviour
{
    [Header("順序需與選角畫面 birds[] 一致（0=Pigeon, 1=Sparrow）")]
    [SerializeField] private BirdSpeciesData[] allSpeciesData;

    [Header("關聯元件（不填會自動抓）")]
    [SerializeField] private SurvivalManager survivalManager;

    private void Awake()
    {
        if (allSpeciesData == null || allSpeciesData.Length == 0) return;

        int selectedIndex = PlayerPrefs.GetInt("SelectedBird", 0);
        if (selectedIndex < 0 || selectedIndex > 1 || selectedIndex >= allSpeciesData.Length) selectedIndex = 0;
        BirdSpeciesData data = allSpeciesData[selectedIndex];
        if (data == null) return;

        if (survivalManager == null)
            survivalManager = GetComponent<SurvivalManager>();

        var ground = GetComponent<GroundMovementController>();
        if (ground != null) ground.ApplySpeciesTuning(data);

        var flight = GetComponent<FlightController>();
        if (flight != null) flight.ApplySpeciesTuning(data);

        if (survivalManager != null)
        {
            survivalManager.ApplySpeciesData(data, true);
        }

        Debug.Log($"[鳥種套用] 已載入：{data.displayName} (index={selectedIndex})");
    }
}