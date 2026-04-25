using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnEnable()
    {
        GameEvents.OnCandiesCleared += OnCandiesCleared;
        GameEvents.OnSwapped += OnSwapped;
        GameEvents.OnSwapFailed += OnSwapFailed;
        GameEvents.OnSpecialActivated += OnSpecialActivated;
    }

    private void OnDisable()
    {
        GameEvents.OnCandiesCleared -= OnCandiesCleared;
        GameEvents.OnSwapped -= OnSwapped;
        GameEvents.OnSwapFailed -= OnSwapFailed;
        GameEvents.OnSpecialActivated -= OnSpecialActivated;
    }

    //  Music 

    [Header("Music")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioClip musicClip;
    [SerializeField][Range(0f, 1f)] private float musicVolume;

    private void Start()
    {
        musicSource.clip = musicClip;
        musicSource.loop = true;
        musicSource.volume = musicVolume;
        musicSource.Play();
    }

    //  SFX Pool 

    [Header("SFX Pool (5 AudioSource)")]
    [SerializeField] private AudioSource[] sfxPool;
    [SerializeField][Range(0f, 1f)] private float sfxVolume;
    private int _poolIndex;

    //  Sound Definitions 

    [Header("Sounds")]
    [SerializeField] private SoundData clearSound;
    [SerializeField] private SoundData swapSound;
    [SerializeField] private SoundData swapFailSound;
    [SerializeField] private SoundData specialSound;

    //  Event Handlers 

    private void OnCandiesCleared()
    {
        PlaySound(clearSound);
    }

    private void OnSwapped()
    {
        PlaySound(swapSound);
    }

    private void OnSwapFailed()
    {
        PlaySound(swapFailSound);
    }

    private void OnSpecialActivated()
    {
        PlaySound(specialSound);
    }

    //  Playback 

    private void PlaySound(SoundData sound)
    {
        if (sound.clip == null) return;

        AudioSource source = sfxPool[_poolIndex];
        _poolIndex = (_poolIndex + 1) % sfxPool.Length;

        source.Stop();
        source.clip = sound.clip;
        source.volume = sound.volume * sfxVolume;
        source.Play();
    }
}

[System.Serializable]
public class SoundData
{
    public AudioClip clip;
    [Range(0f, 2f)] public float volume = 1f;
}
