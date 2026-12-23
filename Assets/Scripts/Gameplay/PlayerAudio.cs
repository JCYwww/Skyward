using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(BirdController), typeof(BirdEat))]
public class PlayerAudio : MonoBehaviour
{
    [Header("音效檔案")]
    [SerializeField] private AudioClip[] flapClips;
    [SerializeField] private AudioClip eatClip;
    [SerializeField] private AudioClip drinkClip;
    [SerializeField] private AudioClip hitBuildingClip;
    [SerializeField] private AudioClip landClip;
    [SerializeField] private AudioClip windClip;

    [Header("音量（0 靜音，1 原始音量；可在 Play Mode 調整）")]
    [SerializeField, Range(0f, 1f)] private float masterVolume = 1f;
    [SerializeField, Range(0f, 1f)] private float flapVolume = 0.7f;
    [SerializeField, Range(0f, 1f)] private float eatVolume = 0.8f;
    [SerializeField, Range(0f, 1f)] private float drinkVolume = 0.8f;
    [SerializeField, Range(0f, 1f)] private float hitBuildingVolume = 0.8f;
    [SerializeField, Range(0f, 1f)] private float landVolume = 0.7f;
    [SerializeField, Range(0f, 1f)] private float windVolume = 0.35f;

    private BirdController _bird;
    private BirdEat _eat;
    private AudioSource _effects, _wind;
    private bool _airborne;

    private void Awake()
    {
        _bird = GetComponent<BirdController>();
        _eat = GetComponent<BirdEat>();
        _effects = CreateSource(false);
        _wind = CreateSource(true);
        _wind.clip = windClip;
        ApplyVolumes();
    }

    private AudioSource CreateSource(bool loop)
    {
        var source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = loop;
        source.spatialBlend = 0f;
        return source;
    }

    private void OnEnable()
    {
        _bird.OnFlapped += PlayFlap;
        _bird.OnLanded += PlayLanding;
        _bird.OnAirborneChanged += SetAirborne;
        _eat.OnFoodEaten += PlayEat;
        _eat.OnWaterDrunk += PlayDrink;
        SetAirborne(_bird.enabled && _bird.IsAirborne);
    }

    private void OnDisable()
    {
        _bird.OnFlapped -= PlayFlap;
        _bird.OnLanded -= PlayLanding;
        _bird.OnAirborneChanged -= SetAirborne;
        _eat.OnFoodEaten -= PlayEat;
        _eat.OnWaterDrunk -= PlayDrink;
        _wind.Stop();
        _effects.Stop();
        _airborne = false;
    }

    private void Update()
    {
        ApplyVolumes();
        if (_airborne && (!_bird.enabled || !_bird.IsAirborne)) SetAirborne(false);
    }

    private void ApplyVolumes()
    {
        _effects.volume = masterVolume;
        _wind.volume = masterVolume * windVolume;
    }

    private void SetAirborne(bool airborne)
    {
        _airborne = airborne;
        if (airborne && windClip != null)
        {
            if (!_wind.isPlaying) _wind.Play();
        }
        else _wind.Stop();
    }

    private void PlayFlap()
    {
        if (flapClips == null || flapClips.Length == 0) return;
        Play(flapClips[Random.Range(0, flapClips.Length)], flapVolume);
    }

    private void PlayEat(Food food) => Play(eatClip, eatVolume);
    private void PlayDrink() => Play(drinkClip, drinkVolume);
    private void PlayLanding() => Play(landClip, landVolume);

    private void OnCollisionEnter(Collision collision)
    {
        // Collision sound is independent of the damage speed threshold, including light impacts.
        if (!isActiveAndEnabled) return;
        if (collision.collider.GetComponentInParent<BuildingDamage>() != null)
            Play(hitBuildingClip, hitBuildingVolume);
    }

    private void Play(AudioClip clip, float volume)
    {
        if (clip != null) _effects.PlayOneShot(clip, volume);
    }
}
