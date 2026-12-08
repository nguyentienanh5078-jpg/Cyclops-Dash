
using UnityEngine;
using UnityEngine.UI;

public class AudioSettingsUI : MonoBehaviour
{
    [Header("Music Settings")]
    [SerializeField] private Slider musicSlider;

    [Header("SFX Settings")]
    [SerializeField] private Slider sfxSlider;

    [Header("Master Settings")]
    [SerializeField] private Toggle masterMuteToggle;

    private AudioManager audioManager;

    private void Start()
    {
        audioManager = AudioManager.Instance;

        if (audioManager == null)
            return;

        musicSlider.SetValueWithoutNotify(audioManager.MusicVolume);
        sfxSlider.SetValueWithoutNotify(audioManager.SFXVolume);
        masterMuteToggle.SetIsOnWithoutNotify(audioManager.IsMasterMuted);

        musicSlider.onValueChanged.AddListener(audioManager.SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(audioManager.SetSFXVolume);
        masterMuteToggle.onValueChanged.AddListener(audioManager.SetMasterMute);
    }
    private void OnDestroy()
    {
        if (audioManager == null)
            return;
        musicSlider.onValueChanged.RemoveListener(audioManager.SetMusicVolume);
        sfxSlider.onValueChanged.RemoveListener(audioManager.SetSFXVolume);
        masterMuteToggle.onValueChanged.RemoveListener(audioManager.SetMasterMute);
    }
}
