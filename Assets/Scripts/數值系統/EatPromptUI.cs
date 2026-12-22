using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using TMPro;

public class EatPromptUI : MonoBehaviour
{
    [Header("關聯")]
    [SerializeField] private BirdEat birdEat;
    [SerializeField] private GameObject promptPanel; // 提示框根物件（預設隱藏）
    [SerializeField] private TMP_Text promptText;

    [Header("文字設定")]
    [SerializeField] private string foodFormat = "Press [E] to eat {0} (+{1} Hunger)";
    [SerializeField] private string waterFormat = "Press [E] to drink (+{0} Hydration)";

    private void Awake()
    {
        if (birdEat == null)
            birdEat = FindFirstObjectByType<BirdEat>();

        SetVisible(false);
    }

    private void OnEnable()
    {
        if (birdEat == null) return;

        birdEat.OnTargetFoodChanged += HandleTargetFoodChanged;
        birdEat.OnTargetWaterChanged += HandleTargetWaterChanged;
        birdEat.OnCooldownEnded += RefreshPrompt;
        RefreshPrompt();
    }

    private void OnDisable()
    {
        if (birdEat == null) return;

        birdEat.OnTargetFoodChanged -= HandleTargetFoodChanged;
        birdEat.OnTargetWaterChanged -= HandleTargetWaterChanged;
        birdEat.OnCooldownEnded -= RefreshPrompt;
    }

    private void Update()
    {
        if (birdEat == null || promptPanel == null) return;

        if (!promptPanel.activeSelf && (birdEat.CanEatNow || birdEat.CanDrinkNow))
        {
            RefreshPrompt();
        }
    }

    private void HandleTargetFoodChanged(Food targetFood) => RefreshPrompt();
    private void HandleTargetWaterChanged(WaterSource targetWater) => RefreshPrompt();

    private void RefreshPrompt()
    {
        if (birdEat == null)
        {
            SetVisible(false);
            return;
        }

        // 1. 優先顯示食物提示（與 BirdEat.Update() 判斷順序一致）
        if (birdEat.CurrentTargetFood != null && birdEat.CanEatNow)
        {
            if (promptText != null)
            {
                promptText.text = SafeFormat(
                    foodFormat,
                    birdEat.CurrentTargetFood.FoodId,
                    birdEat.CurrentTargetFood.HungerRestore
                );
            }
            SetVisible(true);
            return;
        }

        // 2. 沒有食物時，顯示水池提示
        if (birdEat.CurrentTargetWater != null && birdEat.CanDrinkNow)
        {
            if (promptText != null)
            {
                promptText.text = SafeFormat(
                    waterFormat,
                    birdEat.CurrentTargetWater.HydrationRestore
                );
            }
            SetVisible(true);
            return;
        }

        SetVisible(false);
    }

    private static string SafeFormat(string template, params object[] args)
    {
        if (string.IsNullOrEmpty(template)) return string.Empty;
        try
        {
            return string.Format(template, args);
        }
        catch (FormatException)
        {
            return template;
        }
    }

    private void SetVisible(bool visible)
    {
        if (promptPanel != null)
            promptPanel.SetActive(visible);
    }
}