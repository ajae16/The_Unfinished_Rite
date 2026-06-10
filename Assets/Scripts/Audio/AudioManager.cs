using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour {
    public static AudioManager Instance { get; private set; }

    [Header("Music")]
    [SerializeField] private float musicVolume = 1f;
    public float MusicVolume => musicVolume;
    public float BGMVolume => musicVolume;
    [SerializeField] private float musicFadeTime = 0.5f;

    [Header("SFX")]
    [SerializeField] private float sfxVolume = 1f;
    public float SFXVolume => sfxVolume;
    [SerializeField] private int sfxPoolSize = 6;

    private const string PrefMasterVolume = "MasterVolume";
    private const string PrefBGMVolume = "BGMVolume";
    private const string PrefSFXVolume = "SFXVolume";

    private float masterVolume = 1f;
    private float savedMusicVolume = 1f;
    private float savedSFXVolume = 1f;

    private AudioSource musicSource;
    private List<AudioSource> sfxSources;
    private int sfxIndex = 0;

    void Awake() {
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadVolumes();

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.spatialBlend = 0f;
        musicSource.playOnAwake = false;

        sfxSources = new List<AudioSource>();
        for (int i = 0; i < sfxPoolSize; i++) {
            AudioSource src = gameObject.AddComponent<AudioSource>();
            src.loop = false;
            src.spatialBlend = 0f;
            src.playOnAwake = false;
            src.volume = sfxVolume;
            sfxSources.Add(src);
        }
    }

    private void LoadVolumes() {
        masterVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(PrefMasterVolume, 1f));
        savedMusicVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(PrefBGMVolume, 1f));
        savedSFXVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(PrefSFXVolume, 1f));
        musicVolume = savedMusicVolume;
        sfxVolume = savedSFXVolume;
    }

    public void SaveVolumes() {
        savedMusicVolume = musicVolume;
        savedSFXVolume = sfxVolume;
        PlayerPrefs.SetFloat(PrefMasterVolume, masterVolume);
        PlayerPrefs.SetFloat(PrefBGMVolume, savedMusicVolume);
        PlayerPrefs.SetFloat(PrefSFXVolume, savedSFXVolume);
        PlayerPrefs.Save();
    }

    public void SetMasterVolume(float value) {
        masterVolume = Mathf.Clamp01(value);
        RefreshVolumes();
        SaveVolumes();
    }

    public void SetBGMVolume(float value) {
        musicVolume = Mathf.Clamp01(value);
        RefreshVolumes();
        SaveVolumes();
    }

    public void SetSFXVolume(float value) {
        sfxVolume = Mathf.Clamp01(value);
        RefreshVolumes();
        SaveVolumes();
    }

    public void RefreshVolumes() {
        ApplyVolumes();
    }

    private void ApplyVolumes() {
        if (musicSource != null && musicSource.clip != null) {
            float target = Mathf.Clamp01(musicVolume * masterVolume);
            musicSource.volume = Mathf.Clamp01(target);
        }
        foreach (AudioSource src in sfxSources) {
            if (src != null && src.clip != null) {
                float target = Mathf.Clamp01(sfxVolume * masterVolume);
                src.volume = Mathf.Clamp01(target);
            }
        }
    }

    public void PlayMusic(AudioClip clip, float volume = 1f, bool fade = false, float fadeTime = 0.5f) {
        if (clip == null) return;
        float targetVolume = Mathf.Clamp01(volume) * musicVolume;
        if (fade) {
            StopAllCoroutines();
            StartCoroutine(FadeMusicRoutine(clip, targetVolume, fadeTime));
        } else {
            musicSource.clip = clip;
            musicSource.volume = targetVolume;
            musicSource.Play();
        }
    }

    public void PlaySFX(AudioClip clip, float volume = 1f) {
        if (clip == null) return;
        AudioSource src = GetNextSFXSource();
        if (src == null) return;
        src.clip = clip;
        src.volume = Mathf.Clamp01(volume) * sfxVolume;
        src.Play();
        StartCoroutine(RecycleSFXWhenDone(src));
    }

    public void StopMusic() {
        musicSource.Stop();
    }

    public void StopAllSFX() {
        foreach (AudioSource src in sfxSources) {
            src.Stop();
        }
    }

    private AudioSource GetNextSFXSource() {
        for (int i = 0; i < sfxSources.Count; i++) {
            int idx = (sfxIndex + i) % sfxSources.Count;
            if (!sfxSources[idx].isPlaying) {
                sfxIndex = (idx + 1) % sfxSources.Count;
                return sfxSources[idx];
            }
        }
        return null;
    }

    private IEnumerator RecycleSFXWhenDone(AudioSource src) {
        yield return new WaitWhile(() => src.isPlaying);
        src.Stop();
        src.clip = null;
    }

    private IEnumerator FadeMusicRoutine(AudioClip clip, float targetVolume, float fadeTime) {
        float startVolume = musicSource.volume;
        float elapsed = 0f;
        while (elapsed < fadeTime) {
            elapsed += Time.unscaledDeltaTime;
            musicSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / fadeTime);
            yield return null;
        }
        musicSource.clip = clip;
        musicSource.volume = 0f;
        musicSource.Play();
        elapsed = 0f;
        while (elapsed < fadeTime) {
            elapsed += Time.unscaledDeltaTime;
            musicSource.volume = Mathf.Lerp(0f, targetVolume, elapsed / fadeTime);
            yield return null;
        }
        musicSource.volume = targetVolume;
    }
}
