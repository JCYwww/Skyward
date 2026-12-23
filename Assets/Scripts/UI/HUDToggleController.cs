using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class HUDToggleController : MonoBehaviour
{
    [Header("觸發按鈕（鴿子／麻雀頭像）")]
    [SerializeField] private Button avatarButton;

    [Header("鍵盤快捷鍵（電腦測試用）")]
    [SerializeField] private bool enableKeyboardToggle = true;
    [SerializeField] private KeyCode keyboardToggleKey = KeyCode.H; // 可改 Tab / M

    [Header("VR 手柄快捷鍵（Input System）")]
    [SerializeField] private InputActionProperty vrToggleAction;

    [Header("要切換顯示／隱藏的 UI（排除三個數值條與頭像）")]
    [SerializeField] private GameObject[] uiRootsToToggle;

    [Header("隱藏時順便停用的元件（選填，如 EatPromptUI）")]
    [SerializeField] private Behaviour[] behavioursToDisableWhenHidden;

    [Header("初始狀態")]
    [SerializeField] private bool startVisible = true;

    private bool _isVisible;

    private void Awake()
    {
        VRMenuCanvas.PrepareHUD(GetComponent<Canvas>());
        if (avatarButton != null)
            avatarButton.onClick.AddListener(ToggleUI);

        SetUIVisible(startVisible);
    }

    private void OnEnable()
    {
        if (vrToggleAction.action != null)
            vrToggleAction.action.Enable();
    }

    private void OnDisable()
    {
        if (vrToggleAction.reference == null && vrToggleAction.action != null)
            vrToggleAction.action.Disable();
    }

    private void OnDestroy()
    {
        if (avatarButton != null)
            avatarButton.onClick.RemoveListener(ToggleUI);
    }

    private void Update()
    {
        bool pressed = false;

#if ENABLE_LEGACY_INPUT_MANAGER
        if (enableKeyboardToggle && Input.GetKeyDown(keyboardToggleKey))
            pressed = true;
#endif

        if (vrToggleAction.action != null && vrToggleAction.action.WasPressedThisFrame())
            pressed = true;

        if (pressed)
            ToggleUI();
    }

    public void ToggleUI()
    {
        SetUIVisible(!_isVisible);
    }

    public void SetUIVisible(bool visible)
    {
        _isVisible = visible;

        if (uiRootsToToggle != null)
        {
            foreach (var go in uiRootsToToggle)
            {
                if (go != null)
                    go.SetActive(visible);
            }
        }

        if (behavioursToDisableWhenHidden != null)
        {
            foreach (var b in behavioursToDisableWhenHidden)
            {
                if (b != null)
                    b.enabled = visible;
            }
        }
    }
}
