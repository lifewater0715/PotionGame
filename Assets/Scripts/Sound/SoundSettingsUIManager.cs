using UnityEngine;
using UnityEngine.UI;

public class SoundSettingsUIManager : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Text bgmText;
    [SerializeField] private Text sfxText;
    [SerializeField] private Button muteButton;
    [SerializeField] private Button closeButton;

    private void Start()
    {
        if (VolumeSystem.Instance == null)
        {
            Debug.LogError("VolumeSystem not found!");
            return;
        }

        SyncWithVolumeSystem();

        bgmSlider.onValueChanged.AddListener(OnBGMChanged);
        sfxSlider.onValueChanged.AddListener(OnSFXChanged);

        if (muteButton != null)
            muteButton.onClick.AddListener(OnMuteClicked);

        if (closeButton != null)
            closeButton.onClick.AddListener(OnCloseClicked);

        UpdateMuteButtonText();
    }

    private void OnEnable()
    {
        SyncWithVolumeSystem();
    }

    private void SyncWithVolumeSystem()
    {
        if (VolumeSystem.Instance == null) return;

        float bgmVolume = VolumeSystem.Instance.GetBGMVolume();
        bgmSlider.value = bgmVolume;
        UpdateBGMText(bgmVolume);

        float sfxVolume = VolumeSystem.Instance.GetSFXVolume();
        sfxSlider.value = sfxVolume;
        UpdateSFXText(sfxVolume);

        Debug.Log("UI synced with VolumeSystem - BGM: " + bgmVolume + ", SFX: " + sfxVolume);
    }

    private void OnBGMChanged(float value)
    {
        if (VolumeSystem.Instance == null) return;

        VolumeSystem.Instance.SetBGMVolume(value);
        UpdateBGMText(value);
    }

    private void OnSFXChanged(float value)
    {
        if (VolumeSystem.Instance == null) return;

        VolumeSystem.Instance.SetSFXVolume(value);
        UpdateSFXText(value);
    }

    private void UpdateBGMText(float value)
    {
        if (bgmText != null)
        {
            int percent = Mathf.RoundToInt(value * 100);
            bgmText.text = "BGM: " + percent + "%";
        }
    }

    private void UpdateSFXText(float value)
    {
        if (sfxText != null)
        {
            int percent = Mathf.RoundToInt(value * 100);
            sfxText.text = "SFX: " + percent + "%";
        }
    }

    private void OnMuteClicked()
    {
        if (VolumeSystem.Instance == null) return;

        VolumeSystem.Instance.ToggleMute();
        UpdateMuteButtonText();
    }

    private void UpdateMuteButtonText()
    {
        if (muteButton == null) return;

        Text btnText = muteButton.GetComponentInChildren<Text>();
        if (btnText == null) return;

        if (VolumeSystem.Instance != null && VolumeSystem.Instance.IsMuted())
            btnText.text = "Unmute";
        else
            btnText.text = "Mute";
    }

    private void OnCloseClicked()
    {
        gameObject.SetActive(false);
    }
}