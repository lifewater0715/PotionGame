using UnityEngine;
using UnityEngine.UI;

public class VolumeSystem : MonoBehaviour
{
    public static VolumeSystem Instance { get; private set; }

    [Header("UI Elements")]
    public Slider bgmVolumeSlider;
    public Slider sfxVolumeSlider;
    public Text bgmVolumeText;
    public Text sfxVolumeText;
    public Button muteButton;

    [Header("Audio")]
    public AudioSource bgmAudio;
    public AudioSource[] sfxAudios;

    private float lastBGMVolume = 0.7f;
    private float lastSFXVolume = 0.7f;
    private bool isMuted = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        Debug.Log("VolumeSystem: Instance created");

        float savedBGMVolume = PlayerPrefs.GetFloat("BGMVolume", 1f);
        float savedSFXVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);

        lastBGMVolume = savedBGMVolume;
        lastSFXVolume = savedSFXVolume;

        if (bgmVolumeSlider != null)
        {
            bgmVolumeSlider.minValue = 0f;
            bgmVolumeSlider.maxValue = 1f;
            bgmVolumeSlider.value = savedBGMVolume;
            bgmVolumeSlider.onValueChanged.AddListener(OnBGMVolumeChanged);
        }

        if (sfxVolumeSlider != null)
        {
            sfxVolumeSlider.minValue = 0f;
            sfxVolumeSlider.maxValue = 1f;
            sfxVolumeSlider.value = savedSFXVolume;
            sfxVolumeSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
        }

        if (muteButton != null)
            muteButton.onClick.AddListener(ToggleMute);

        ApplyBGMVolume(savedBGMVolume);
        ApplySFXVolume(savedSFXVolume);
        UpdateBGMVolumeText(savedBGMVolume);
        UpdateSFXVolumeText(savedSFXVolume);
    }

    void OnBGMVolumeChanged(float volume)
    {
        if (!isMuted)
        {
            ApplyBGMVolume(volume);
            lastBGMVolume = volume;
            PlayerPrefs.SetFloat("BGMVolume", volume);
            UpdateBGMVolumeText(volume);
        }
    }

    void OnSFXVolumeChanged(float volume)
    {
        if (!isMuted)
        {
            ApplySFXVolume(volume);
            lastSFXVolume = volume;
            PlayerPrefs.SetFloat("SFXVolume", volume);
            UpdateSFXVolumeText(volume);
        }
    }

    void ApplyBGMVolume(float volume)
    {
        if (bgmAudio != null)
            bgmAudio.volume = volume;
    }

    void ApplySFXVolume(float volume)
    {
        foreach (AudioSource sfx in sfxAudios)
        {
            if (sfx != null)
                sfx.volume = volume;
        }
    }

    void UpdateBGMVolumeText(float volume)
    {
        if (bgmVolumeText != null)
        {
            int percent = Mathf.RoundToInt(volume * 100);
            bgmVolumeText.text = "BGM: " + percent + "%";
        }
    }

    void UpdateSFXVolumeText(float volume)
    {
        if (sfxVolumeText != null)
        {
            int percent = Mathf.RoundToInt(volume * 100);
            sfxVolumeText.text = "SFX: " + percent + "%";
        }
    }

    public void ToggleMute()
    {
        isMuted = !isMuted;

        if (isMuted)
        {
            ApplyBGMVolume(0f);
            ApplySFXVolume(0f);
            if (muteButton != null)
            {
                Text buttonText = muteButton.GetComponentInChildren<Text>();
                if (buttonText != null)
                    buttonText.text = "Unmute";
            }
        }
        else
        {
            ApplyBGMVolume(lastBGMVolume);
            ApplySFXVolume(lastSFXVolume);
            if (muteButton != null)
            {
                Text buttonText = muteButton.GetComponentInChildren<Text>();
                if (buttonText != null)
                    buttonText.text = "Mute";
            }
            UpdateBGMVolumeText(lastBGMVolume);
            UpdateSFXVolumeText(lastSFXVolume);
        }
    }

    public float GetBGMVolume()
    {
        return bgmAudio != null ? bgmAudio.volume : 0f;
    }

    public float GetSFXVolume()
    {
        return sfxAudios.Length > 0 && sfxAudios[0] != null ? sfxAudios[0].volume : 0f;
    }

    public void SetBGMVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);
        if (bgmVolumeSlider != null)
            bgmVolumeSlider.value = volume;
        else
            OnBGMVolumeChanged(volume);
    }

    public void SetSFXVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);
        if (sfxVolumeSlider != null)
            sfxVolumeSlider.value = volume;
        else
            OnSFXVolumeChanged(volume);
    }

    public bool IsMuted()
    {
        return isMuted;
    }
}