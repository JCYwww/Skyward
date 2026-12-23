using TMPro;
using UnityEngine;

[DisallowMultipleComponent]
public class MissionPanelUI : MonoBehaviour
{
    [SerializeField] private MissionManager missionManager;
    [SerializeField] private TMP_Text foodTaskText;
    [SerializeField] private TMP_Text avoidBuildingsTaskText;
    [SerializeField] private TMP_Text reachGoalTaskText;

    private void OnEnable()
    {
        if (missionManager == null) missionManager = FindFirstObjectByType<MissionManager>();
        if (missionManager == null) return;
        missionManager.OnTaskStatusChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        if (missionManager != null) missionManager.OnTaskStatusChanged -= Refresh;
    }

    private void Refresh()
    {
        SetCompleted(foodTaskText, missionManager.IsFoodTaskCompleted);
        SetCompleted(avoidBuildingsTaskText, missionManager.IsAvoidBuildingsTaskCompleted);
        SetCompleted(reachGoalTaskText, missionManager.HasReachedGoal);
    }

    private static void SetCompleted(TMP_Text text, bool completed)
    {
        if (text == null) return;
        // Preserve all other font styles and the original text.
        text.fontStyle = completed ? text.fontStyle | FontStyles.Strikethrough
                                   : text.fontStyle & ~FontStyles.Strikethrough;
    }
}
