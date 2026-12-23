using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HUDAvatarController : MonoBehaviour
{
    [Header("左上角頭像 Image（建議掛在不會被收合的按鈕節點上）")]
    [SerializeField] private Image avatarImage;

    [Header("順序需與選角一致（0 = 鴿子, 1 = 麻雀）")]
    [SerializeField] private Sprite[] birdAvatars;

    private void Awake()
    {
        if (avatarImage == null)
            avatarImage = GetComponent<Image>();

        RefreshAvatar();
    }

    private void OnEnable()
    {
        RefreshAvatar();
    }

    public void RefreshAvatar()
    {
        if (avatarImage == null || birdAvatars == null || birdAvatars.Length == 0)
            return;

        int selectedIndex = PlayerPrefs.GetInt("SelectedBird", 0);
        if (selectedIndex < 0 || selectedIndex > 1 || selectedIndex >= birdAvatars.Length) selectedIndex = 0;

        if (birdAvatars[selectedIndex] != null)
            avatarImage.sprite = birdAvatars[selectedIndex];
    }
}
