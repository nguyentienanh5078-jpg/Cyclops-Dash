using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Audio;

public enum SoundType
{
    Click,
    Dash,
    DotPickup,
    CoinPickup,
    StarPickup,
    PowerUp,
    LevelComplete,
    LevelFailed,
    PurchaseSuccess,
    ErrorNotification,
    DartShoot,
    SpikeExtend,
    Fish,
    WallImpact
}

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;

    private const string MASTER_VOLUME = "MasterVolume";
    private const string MUSIC_VOLUME = "MusicVolume";
    private const string SFX_VOLUME = "SFXVolume";

    [Header("Background Music")]
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip gameplayMusic;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip clickSound;
    [SerializeField] private AudioClip dashSound;
    [SerializeField] private AudioClip dotPickupSound;
    [SerializeField] private AudioClip coinPickupSound;
    [SerializeField] private AudioClip starPickupSound;
    [SerializeField] private AudioClip powerUpSound;
    [SerializeField] private AudioClip levelCompleteSound;
    [SerializeField] private AudioClip levelFailedSound;
    [SerializeField] private AudioClip dartShootSound;
    [SerializeField] private AudioClip spikeExtendSound;
    [SerializeField] private AudioClip fishSound;
    [SerializeField] private AudioClip wallImpactSound;
    [SerializeField] private AudioClip purchaseSuccessSound;
    [SerializeField] private AudioClip errorNotificationSound;
    [SerializeField, Range(0f, 1f)]
    private float fishVolume = 0.4f;

    private const string MUSIC_VOLUME_KEY = "MusicVolume";
    private const string SFX_VOLUME_KEY = "SFXVolume";
    private const string MASTER_MUTE_KEY = "MasterMute";
    private bool masterMuted;
    private float musicVolume = 1f;
    private float sfxVolume = 1f;

    // ================= SINGLETON =================

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        LoadSettings();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        PlayMusicForScene(SceneManager.GetActiveScene().name);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Instance = null;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayMusicForScene(scene.name);
    }

    // ================= MUSIC =================

    private void PlayMusicForScene(string sceneName)
    {
        if (musicSource == null) return;

        AudioClip targetMusic;

        if (sceneName == "Gameplay")
        {
            targetMusic = gameplayMusic;
        }
        else
        {
            targetMusic = menuMusic;
        }

        if (musicSource.clip == targetMusic && musicSource.isPlaying)
            return;

        musicSource.Stop();
        musicSource.clip = targetMusic;
        musicSource.loop = true;

        if (targetMusic != null)
            musicSource.Play();
    }

    // ================= SFX =================

    public void PlaySFX(SoundType sound)
    {
        if (masterMuted || sfxSource == null)
            return;
        AudioClip clip = GetSound(sound);

        if (clip != null)
        {
            float volume = sound == SoundType.Fish ? fishVolume : 1f;
            sfxSource.PlayOneShot(clip, volume);
        }
    }

    private AudioClip GetSound(SoundType sound)
    {
        switch (sound)
        {
            case SoundType.Click:
                return clickSound;

            case SoundType.Dash:
                return dashSound;

            case SoundType.DotPickup:
                return dotPickupSound;

            case SoundType.CoinPickup:
                return coinPickupSound;

            case SoundType.StarPickup:
                return starPickupSound;

            case SoundType.PowerUp:
                return powerUpSound;

            case SoundType.LevelComplete:
                return levelCompleteSound;

            case SoundType.LevelFailed:
                return levelFailedSound;

            case SoundType.DartShoot:
                return dartShootSound;

            case SoundType.SpikeExtend:
                return spikeExtendSound;

            case SoundType.Fish:
                return fishSound;

            case SoundType.WallImpact:
                return wallImpactSound;

            case SoundType.PurchaseSuccess:
                return purchaseSuccessSound;

            case SoundType.ErrorNotification:
                return errorNotificationSound;

            default:
                return null;
        }
    }

    // ================= VOLUME =================

    public void SetMusicVolume(float value)
    {
        musicVolume = Mathf.Clamp01(value);
        ApplySettings();
        SaveSettings();
    }
    public void SetSFXVolume(float value)
    {
        sfxVolume = Mathf.Clamp01(value);
        ApplySettings();
        SaveSettings();
    }
    public void SetMasterMute(bool isMuted)
    {
        masterMuted = isMuted;
        ApplySettings();
        SaveSettings();
    }
    private float ConvertToDecibel(float volume)
    {
        if (volume <= 0.0001f)
            return -80f;

        return Mathf.Log10(volume) * 20f;
    }
    private void ApplySettings()
    {
        if (audioMixer == null)
        {
            Debug.LogWarning("Audio Mixer chưa được gán vào AudioManager!");
            return;
        }
        audioMixer.SetFloat(
            MUSIC_VOLUME,
            ConvertToDecibel(musicVolume)
        );
        audioMixer.SetFloat(
            SFX_VOLUME,
            ConvertToDecibel(sfxVolume)
        );
        audioMixer.SetFloat(
            MASTER_VOLUME,
            masterMuted ? -80f : 0f
        );
    }

    // ================= SAVE / LOAD =================

    private void SaveSettings()
    {
        PlayerPrefs.SetFloat(MUSIC_VOLUME_KEY, musicVolume);
        PlayerPrefs.SetFloat(SFX_VOLUME_KEY, sfxVolume);
        PlayerPrefs.SetInt(MASTER_MUTE_KEY, masterMuted ? 1 : 0);

        PlayerPrefs.Save();
    }
    private void LoadSettings()
    {
        musicVolume = PlayerPrefs.GetFloat(MUSIC_VOLUME_KEY, 1f);
        sfxVolume = PlayerPrefs.GetFloat(SFX_VOLUME_KEY, 1f);
        masterMuted = PlayerPrefs.GetInt(MASTER_MUTE_KEY, 0) == 1;

        ApplySettings();
    }
    // Tắt nhạc nền
    public void StopMusic()
    {
        if (musicSource != null)
        {
            musicSource.Stop();
        }
    }

    // Phát lại nhạc Gameplay từ đầu
    public void RestartGameplayMusic()
    {
        if (musicSource == null || gameplayMusic == null)
            return;
        musicSource.Stop();
        musicSource.clip = gameplayMusic;
        musicSource.loop = true;
        musicSource.Play();
    }
    // ================= SETTINGS UI =================
    public float MusicVolume => musicVolume;
    public float SFXVolume => sfxVolume;
    public bool IsMasterMuted => masterMuted;
}

