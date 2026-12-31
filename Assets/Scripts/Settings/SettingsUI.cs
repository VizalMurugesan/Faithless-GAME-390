using UnityEngine;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour
{
    [Header("Volume Sliders")]
    [SerializeField] private Slider masterVolumeSlider;

    [SerializeField] private Slider musicVolumeSlider;

    [SerializeField] private Slider sfxVolumeSlider;

    [Header("Brightness")]
    [SerializeField] private Slider brightnessSlider;

    [Header("Display")]
    [SerializeField] private Toggle fullscreenToggle;
    [SerializeField] private Toggle windowedToggle;

    private bool isUpdatingToggles = false;

    private void OnEnable()
    {
        SyncUIToSettings();
        AddListeners();
    }

    private void OnDisable()
    {
        RemoveListeners();
    }

    private void SyncUIToSettings()
    {
        if (SettingsManager.Instance == null)
        {
            Debug.LogWarning("[SettingsUI] SettingsManager not found! Cannot sync UI.");
            return;
        }

        RemoveListeners();

        if (masterVolumeSlider != null)
            masterVolumeSlider.value = SettingsManager.Instance.GetMasterVolume();

        if (musicVolumeSlider != null)
            musicVolumeSlider.value = SettingsManager.Instance.GetMusicVolume();

        if (sfxVolumeSlider != null)
            sfxVolumeSlider.value = SettingsManager.Instance.GetSFXVolume();

        if (brightnessSlider != null)
            brightnessSlider.value = SettingsManager.Instance.GetBrightness();

        bool isFS = SettingsManager.Instance.GetFullscreen();
        isUpdatingToggles = true;
        if (fullscreenToggle != null)
            fullscreenToggle.isOn = isFS;
        if (windowedToggle != null)
            windowedToggle.isOn = !isFS;
        isUpdatingToggles = false;
    }

    private void AddListeners()
    {
        if (masterVolumeSlider != null)
            masterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeChanged);

        if (musicVolumeSlider != null)
            musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);

        if (sfxVolumeSlider != null)
            sfxVolumeSlider.onValueChanged.AddListener(OnSFXVolumeChanged);

        if (brightnessSlider != null)
            brightnessSlider.onValueChanged.AddListener(OnBrightnessChanged);

        if (fullscreenToggle != null)
            fullscreenToggle.onValueChanged.AddListener(OnFullscreenToggleChanged);

        if (windowedToggle != null)
            windowedToggle.onValueChanged.AddListener(OnWindowedToggleChanged);
    }

    private void RemoveListeners()
    {
        if (masterVolumeSlider != null)
            masterVolumeSlider.onValueChanged.RemoveListener(OnMasterVolumeChanged);

        if (musicVolumeSlider != null)
            musicVolumeSlider.onValueChanged.RemoveListener(OnMusicVolumeChanged);

        if (sfxVolumeSlider != null)
            sfxVolumeSlider.onValueChanged.RemoveListener(OnSFXVolumeChanged);

        if (brightnessSlider != null)
            brightnessSlider.onValueChanged.RemoveListener(OnBrightnessChanged);

        if (fullscreenToggle != null)
            fullscreenToggle.onValueChanged.RemoveListener(OnFullscreenToggleChanged);

        if (windowedToggle != null)
            windowedToggle.onValueChanged.RemoveListener(OnWindowedToggleChanged);
    }


    private void OnMasterVolumeChanged(float value)
    {
        if (SettingsManager.Instance != null)
            SettingsManager.Instance.SetMasterVolume(value);
    }

    private void OnMusicVolumeChanged(float value)
    {
        if (SettingsManager.Instance != null)
            SettingsManager.Instance.SetMusicVolume(value);
    }

    private void OnSFXVolumeChanged(float value)
    {
        if (SettingsManager.Instance != null)
            SettingsManager.Instance.SetSFXVolume(value);
    }

    private void OnBrightnessChanged(float value)
    {
        if (SettingsManager.Instance != null)
            SettingsManager.Instance.SetBrightness(value);
    }

    private void OnFullscreenToggleChanged(bool value)
    {
        if (isUpdatingToggles) return;
        isUpdatingToggles = true;

        if (value)
        {
            if (windowedToggle != null) windowedToggle.isOn = false;
            if (SettingsManager.Instance != null)
                SettingsManager.Instance.SetFullscreen(true);
        }
        else
        {
            if (windowedToggle != null) windowedToggle.isOn = true;
            if (SettingsManager.Instance != null)
                SettingsManager.Instance.SetFullscreen(false);
        }

        isUpdatingToggles = false;
    }

    private void OnWindowedToggleChanged(bool value)
    {
        if (isUpdatingToggles) return;
        isUpdatingToggles = true;

        if (value)
        {
            if (fullscreenToggle != null) fullscreenToggle.isOn = false;
            if (SettingsManager.Instance != null)
                SettingsManager.Instance.SetFullscreen(false);
        }
        else
        {
            if (fullscreenToggle != null) fullscreenToggle.isOn = true;
            if (SettingsManager.Instance != null)
                SettingsManager.Instance.SetFullscreen(true);
        }

        isUpdatingToggles = false;
    }

    public void ResetToDefaults()
    {
        if (SettingsManager.Instance != null)
        {
            SettingsManager.Instance.ResetToDefaults();
            SyncUIToSettings();
            AddListeners();
        }
    }
}
