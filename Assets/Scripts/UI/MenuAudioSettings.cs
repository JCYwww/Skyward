using UnityEngine;

[CreateAssetMenu(menuName = "Skyward VR/Menu Audio Settings")]
public class MenuAudioSettings : ScriptableObject
{
    public AudioClip selectionClip, confirmClip, victoryClip, gameoverClip;
    [Range(0f, 1f)] public float masterVolume = 1f;
    [Range(0f, 1f)] public float selectionVolume = 0.7f;
    [Range(0f, 1f)] public float confirmVolume = 0.7f;
    [Range(0f, 1f)] public float victoryVolume = 0.8f;
    [Range(0f, 1f)] public float gameoverVolume = 0.8f;
}
