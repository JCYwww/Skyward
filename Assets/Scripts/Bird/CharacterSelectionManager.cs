using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class CharacterSelectionManager : MonoBehaviour
{
    [System.Serializable]
    public class BirdData
    {
        public string birdName;
        public Sprite birdImage;

        [TextArea(2, 4)]
        public string groundMovement;

        [TextArea(2, 4)]
        public string flightSpeed;

        [TextArea(2, 4)]
        public string flightControl;

        [TextArea(2, 4)]
        public string fieldOfView;

        [TextArea(2, 4)]
        public string survivalDifficulty;
    }

    [Header("Bird Data")]
    public BirdData[] birds;

    [Header("UI Display")]
    public Image displayImage;
    public TMP_Text displayName;

    public TMP_Text groundMovementText;
    public TMP_Text flightSpeedText;
    public TMP_Text flightControlText;
    public TMP_Text fieldOfViewText;
    public TMP_Text survivalDifficultyText;

    private int selectedBird = -1;

    void Start()
    {
        if (displayImage != null) VRMenuCanvas.Prepare(displayImage.GetComponentInParent<Canvas>());
        if (birds != null && birds.Length > 0)
        {
            SelectBird(0);
        }
    }

    public void SelectBird(int index)
    {
        if (birds == null || index < 0 || index >= birds.Length || index > 1)
            return;

        selectedBird = index;

        BirdData bird = birds[index];

        displayImage.sprite = bird.birdImage;
        displayName.text = bird.birdName;

        groundMovementText.text = bird.groundMovement;
        flightSpeedText.text = bird.flightSpeed;
        flightControlText.text = bird.flightControl;
        fieldOfViewText.text = bird.fieldOfView;
        survivalDifficultyText.text = bird.survivalDifficulty;
    }

    public void Next()
    {
        if (selectedBird < 0 || selectedBird > 1) return;

        PlayerPrefs.SetInt("SelectedBird", selectedBird);
        PlayerPrefs.SetString("SelectedBirdName", birds[selectedBird].birdName);
        PlayerPrefs.Save();

        GameStartMenu.hasStarted = true;

        SceneManager.LoadScene("Gameplay");
    }
}