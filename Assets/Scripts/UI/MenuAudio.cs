using UnityEngine;
using UnityEngine.SceneManagement;

// Keep button sounds alive when their click immediately loads another scene.
public class MenuAudio : MonoBehaviour
{
    private static MenuAudio _instance;
    private MenuAudioSettings _settings;
    private AudioSource _buttons, _result;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatic() => _instance = null;

    private static MenuAudio Instance
    {
        get
        {
            if (_instance == null) new GameObject("Menu Audio").AddComponent<MenuAudio>();
            return _instance;
        }
    }

    private void Awake()
    {
        if (_instance != null && _instance != this) { Destroy(gameObject); return; }
        _instance = this;
        DontDestroyOnLoad(gameObject);
        _settings = Resources.Load<MenuAudioSettings>("MenuAudioSettings");
        _buttons = CreateSource();
        _result = CreateSource();
        SceneManager.sceneLoaded += HandleSceneLoaded;
        if (_settings == null) Debug.LogError("Missing Resources/MenuAudioSettings.asset", this);
    }

    private AudioSource CreateSource()
    {
        var source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 0f;
        return source;
    }

    private void Update()
    {
        if (_settings == null) return;
        _buttons.volume = _settings.masterVolume;
        _result.volume = _settings.masterVolume * (_passed ? _settings.victoryVolume : _settings.gameoverVolume);
    }

    private bool _passed;
    public static void PlaySelection() => Instance.PlayButton(true);
    public static void PlayConfirm() => Instance.PlayButton(false);

    private void PlayButton(bool selection)
    {
        if (_settings == null) return;
        var clip = selection ? _settings.selectionClip : _settings.confirmClip;
        _buttons.volume = _settings.masterVolume;
        if (clip != null) _buttons.PlayOneShot(clip, selection ? _settings.selectionVolume : _settings.confirmVolume);
    }

    public static void PlayResult(bool passed)
    {
        var audio = Instance;
        if (audio._settings == null) return;
        audio._passed = passed;
        audio._result.Stop();
        audio._result.clip = passed ? audio._settings.victoryClip : audio._settings.gameoverClip;
        audio.Update();
        if (audio._result.clip != null) audio._result.Play();
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode) => _result.Stop();

    private void OnDestroy()
    {
        if (_instance != this) return;
        SceneManager.sceneLoaded -= HandleSceneLoaded;
        _instance = null;
    }
}
