using UnityEngine;

public class GameSettings : MonoBehaviour {
    public static GameSettings Instance { get; private set; }

    public AudioManager AudioManager { get; set; }

    private const string PrefMasterVolume = "MasterVolume";
    private const string PrefBGMVolume = "BGMVolume";
    private const string PrefSFXVolume = "SFXVolume";

    private float masterVolume = 1f;
    private float bgmVolume = 1f;
    private float sfxVolume = 1f;

    void Awake() {
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start() {
        LoadSettings();
    }

    public void LoadSettings() {
        masterVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(PrefMasterVolume, 1f));
        bgmVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(PrefBGMVolume, 1f));
        sfxVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(PrefSFXVolume, 1f));
        ApplySettings(masterVolume, bgmVolume, sfxVolume, save: false);
    }

    public void ApplySettings(float master, float bgm, float sfx, bool save = true) {
        masterVolume = Mathf.Clamp01(master);
        bgmVolume = Mathf.Clamp01(bgm);
        sfxVolume = Mathf.Clamp01(sfx);

        if (AudioManager != null) {
            AudioManager.SetMasterVolume(masterVolume);
            AudioManager.SetBGMVolume(bgmVolume);
            AudioManager.SetSFXVolume(sfxVolume);
        }

        if (save) {
            SaveSettings();
        }
    }

    public void SaveSettings() {
        PlayerPrefs.SetFloat(PrefMasterVolume, masterVolume);
        PlayerPrefs.SetFloat(PrefBGMVolume, bgmVolume);
        PlayerPrefs.SetFloat(PrefSFXVolume, sfxVolume);
        PlayerPrefs.Save();
    }

    public void ResetToDefaults() {
        ApplySettings(1f, 1f, 1f);
    }
}
