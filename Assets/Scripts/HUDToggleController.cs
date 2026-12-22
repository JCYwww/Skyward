using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HUDToggleController : MonoBehaviour
{
    [Header("觸發按鈕（鴿子頭像）")]
    [SerializeField] private Button avatarButton;

    [Header("要切換顯示／隱藏的 UI（排除三個數值條與頭像）")]
    [SerializeField] private GameObject[] uiRootsToToggle;

    [Header("初始狀態")]
    [SerializeField] private bool startVisible = true;

    private bool _isVisible;

    private void Awake()
    {
        if (avatarButton != null)
            avatarButton.onClick.AddListener(ToggleUI);

        SetUIVisible(startVisible);
    }

    private void OnDestroy()
    {
        if (avatarButton != null)
            avatarButton.onClick.RemoveListener(ToggleUI);
    }

    public void ToggleUI()
    {
        SetUIVisible(!_isVisible);
    }

    public void SetUIVisible(bool visible)
    {
        _isVisible = visible;

        if (uiRootsToToggle == null) return;

        foreach (var go in uiRootsToToggle)
        {
            if (go != null)
                go.SetActive(visible);
        }
    }
}
