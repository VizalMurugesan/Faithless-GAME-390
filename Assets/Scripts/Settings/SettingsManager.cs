using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance { get; private set; }

    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;

    private const float DEFAULT_MASTER_VOLUME = 1f;
    private const float DEFAULT_MUSIC_VOLUME = 0.8f;
    private const float DEFAULT_SFX_VOLUME = 1f;
    private const float DEFAULT_BRIGHTNESS = 0.5f;
    private const bool DEFAULT_FULLSCREEN = true;

    private const string KEY_MASTER_VOLUME = "Settings_MasterVolume";
    private const string KEY_MUSIC_VOLUME = "Settings_MusicVolume";
    private const string KEY_SFX_VOLUME = "Settings_SFXVolume";
    private const string KEY_BRIGHTNESS = "Settings_Brightness";
    private const string KEY_FULLSCREEN = "Settings_Fullscreen";

    private const string MIXER_MASTER = "MasterVolume";
    private const string MIXER_MUSIC = "MusicVolume";
    private const string MIXER_SFX = "SFXVolume";

    private float masterVolume;
    private float musicVolume;
    private float sfxVolume;
    private float brightness;
    private bool isFullscreen;

    private Volume brightnessVolume;
    private ColorAdjustments colorAdjustments;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        SetupBrightnessVolume();
        LoadSettings();
        ApplyAllSettings();

        Debug.Log("[SettingsManager] Initialized and persisting across scenes.");
    }

    private void SetupBrightnessVolume()
    {
        brightnessVolume = gameObject.AddComponent<Volume>();
        brightnessVolume.isGlobal = true;
        brightnessVolume.priority = 100;

        VolumeProfile profile = ScriptableObject.CreateInstance<VolumeProfile>();

        colorAdjustments = profile.Add<ColorAdjustments>();
        colorAdjustments.postExposure.overrideState = true;
        colorAdjustments.postExposure.value = 0f;

        brightnessVolume.profile = profile;
    }

    private void LoadSettings()
    {
        masterVolume = PlayerPrefs.GetFloat(KEY_MASTER_VOLUME, DEFAULT_MASTER_VOLUME);
        musicVolume = PlayerPrefs.GetFloat(KEY_MUSIC_VOLUME, DEFAULT_MUSIC_VOLUME);
        sfxVolume = PlayerPrefs.GetFloat(KEY_SFX_VOLUME, DEFAULT_SFX_VOLUME);
        brightness = PlayerPrefs.GetFloat(KEY_BRIGHTNESS, DEFAULT_BRIGHTNESS);
        isFullscreen = PlayerPrefs.GetInt(KEY_FULLSCREEN, DEFAULT_FULLSCREEN ? 1 : 0) == 1;

        Debug.Log($"[SettingsManager] Loaded settings: Master: {masterVolume}, Music: {musicVolume}, " +
                  $"SFX: {sfxVolume}, Brightness: {brightness}, Fullscreen: {isFullscreen}");
    }

    private void SaveSettings()
    {
        PlayerPrefs.SetFloat(KEY_MASTER_VOLUME, masterVolume);
        PlayerPrefs.SetFloat(KEY_MUSIC_VOLUME, musicVolume);
        PlayerPrefs.SetFloat(KEY_SFX_VOLUME, sfxVolume);
        PlayerPrefs.SetFloat(KEY_BRIGHTNESS, brightness);
        PlayerPrefs.SetInt(KEY_FULLSCREEN, isFullscreen ? 1 : 0);
        PlayerPrefs.Save();
    }

    private void ApplyAllSettings()
    {
        ApplyMasterVolume();
        ApplyMusicVolume();
        ApplySFXVolume();
        ApplyBrightness();
        ApplyFullscreen();
    }

    private float LinearToDecibel(float linear)
    {
        return linear > 0.0001f ? Mathf.Log10(linear) * 20f : -80f;
    }

    private void ApplyMasterVolume()
    {
        if (audioMixer != null)
            audioMixer.SetFloat(MIXER_MASTER, LinearToDecibel(masterVolume));
    }

    private void ApplyMusicVolume()
    {
        if (audioMixer != null)
            audioMixer.SetFloat(MIXER_MUSIC, LinearToDecibel(musicVolume));
    }

    private void ApplySFXVolume()
    {
        if (audioMixer != null)
            audioMixer.SetFloat(MIXER_SFX, LinearToDecibel(sfxVolume));
    }


    private void ApplyBrightness()
    {
        if (colorAdjustments != null)
        {
            float postExposure = (brightness - 0.5f) * 4f;
            colorAdjustments.postExposure.value = postExposure;
        }
    }

    private void ApplyFullscreen()
    {
        if (isFullscreen)
        {
            Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
            Debug.Log($"[SettingsManager] Display mode: Fullscreen ({Screen.currentResolution.width}x{Screen.currentResolution.height})");
        }
        else
        {
            Screen.fullScreenMode = FullScreenMode.Windowed;
            Debug.Log($"[SettingsManager] Display mode: Windowed ({Screen.width}x{Screen.height})");
        }
    }

    public void SetMasterVolume(float value)
    {
        masterVolume = Mathf.Clamp01(value);
        ApplyMasterVolume();
        SaveSettings();
    }

    public void SetMusicVolume(float value)
    {
        musicVolume = Mathf.Clamp01(value);
        ApplyMusicVolume();
        SaveSettings();
    }

    public void SetSFXVolume(float value)
    {
        sfxVolume = Mathf.Clamp01(value);
        ApplySFXVolume();
        SaveSettings();
    }

    public void SetBrightness(float value)
    {
        brightness = Mathf.Clamp01(value);
        ApplyBrightness();
        SaveSettings();
    }

    public void SetFullscreen(bool fullscreen)
    {
        isFullscreen = fullscreen;
        ApplyFullscreen();
        SaveSettings();
    }

    public float GetMasterVolume() => masterVolume;
    public float GetMusicVolume() => musicVolume;
    public float GetSFXVolume() => sfxVolume;
    public float GetBrightness() => brightness;
    public bool GetFullscreen() => isFullscreen;

    public void ResetToDefaults()
    {
        masterVolume = DEFAULT_MASTER_VOLUME;
        musicVolume = DEFAULT_MUSIC_VOLUME;
        sfxVolume = DEFAULT_SFX_VOLUME;
        brightness = DEFAULT_BRIGHTNESS;
        isFullscreen = DEFAULT_FULLSCREEN;

        ApplyAllSettings();
        SaveSettings();

        Debug.Log("[SettingsManager] All settings reset to defaults.");
    }
}

