using UnityEngine;
using System.Collections.Generic;
using WayOverBedtime.Core;
using WayOverBedtime.Data;

/// <summary>
/// C4 audio boundary: the enemy soundtrack has its own source and continues
/// when the phone is hidden. Phone/minigame audio uses a separate source.
/// </summary>
public class AudioManagerScript : MonoBehaviour
{
    public static AudioManagerScript Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource ambientSource1;
    [SerializeField] private AudioSource ambientSource2;
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Audio Clips")]
    public AudioClip ambienceClip1;
    public AudioClip ambienceClip2;
    public AudioClip phoneToggleClip;
    public AudioClip phonePowerToggleClip;
    public AudioClip parentFootstepsClip;
    public AudioClip parentRunningFootstepsClip;
    public AudioClip parentCheckClip;
    public AudioClip parentBreatheClip;
    public AudioClip parentLeaveClip;
    public AudioClip breatheClip1;
    public AudioClip breatheClip2;
    public AudioClip jumpScareClip;

    private AudioSource phoneAudioSource;
    private PreferencesData mix = new PreferencesData();
    private float musicVolume = 1f;
    public AudioClip normalMusic;
    public AudioClip motherMusic;
    public AudioClip fatherMusic;
    public AudioClip shadowMusic;
    private readonly List<AudioSource> pausedSources = new List<AudioSource>();
    public AudioClip MusicFor(ThreatKind kind) => kind == ThreatKind.Mother ? motherMusic : kind == ThreatKind.Father ? fatherMusic : shadowMusic;

    public AudioSource EnemySource => musicSource;
    public AudioSource PhoneSource => phoneAudioSource;
    public event System.Action<AudioClip> SfxPlayed;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        phoneAudioSource = gameObject.AddComponent<AudioSource>();
        phoneAudioSource.playOnAwake = false;
        phoneAudioSource.loop = true;

        if (musicSource != null)
        {
            musicSource.playOnAwake = false;
            musicSource.loop = true;
        }

        if (sfxSource != null)
        {
            sfxSource.playOnAwake = false;
            sfxSource.loop = false;
        }
    }

    private void Start()
    {
        if (ambientSource1 != null && ambienceClip1 != null)
        {
            ambientSource1.clip = ambienceClip1;
            ambientSource1.Play();
        }

        if (ambientSource2 != null && ambienceClip2 != null)
        {
            ambientSource2.clip = ambienceClip2;
            ambientSource2.Play();
        }

        ApplyPreferences();
        if (normalMusic != null) PlayEnemyMusic(normalMusic);
        if (NightController.Instance != null) PauseSessionAudio();
    }

    public void ApplyPreferences()
    {
        LocalStore store = new LocalStore();
        store.LoadPreferences(out PreferencesData preferences);
        ApplyPreferences(preferences);
    }

    public void ApplyPreferences(PreferencesData preferences)
    {
        mix = preferences;
        SetMusicVolume(preferences.musicVolume);
        SetEffectsVolume(preferences.effectsVolume);
    }

    public void SetMusicVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);
        musicVolume = volume;
        if (musicSource != null) UpdateCueVolume();
        if (ambientSource1 != null) ambientSource1.volume = volume;
        if (ambientSource2 != null) ambientSource2.volume = volume;
    }

    public void SetEffectsVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);
        if (sfxSource != null) sfxSource.volume = volume;
        if (phoneAudioSource != null) phoneAudioSource.volume = volume * mix.soundMix[(int)MixChannel.Phone];
    }

    private void UpdateCueVolume()
    {
        var clip = musicSource.clip;
        float gain = 1f;
        if (clip != null && clip == motherMusic) gain = mix.soundMix[(int)MixChannel.Mother];
        else if (clip != null && clip == fatherMusic) gain = mix.soundMix[(int)MixChannel.Father];
        else if (clip != null && clip == shadowMusic) gain = mix.soundMix[(int)MixChannel.Shadow];
        musicSource.volume = musicVolume * gain;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    // --- Enemy soundtrack: survives phone hide/eye close -------------------

    public void PlayEnemyMusic(AudioClip clip)
    {
        if (musicSource == null || clip == null)
        {
            return;
        }

        musicSource.clip = clip;
        UpdateCueVolume();
        musicSource.loop = true;
        musicSource.Play();
    }

    public void StopEnemyMusic()
    {
        if (musicSource != null)
        {
            musicSource.Stop();
            if (NightController.Instance != null && !NightController.Instance.IsTerminal && normalMusic != null) PlayEnemyMusic(normalMusic);
        }
    }

    public void PauseEnemyMusic()
    {
        if (musicSource != null)
        {
            musicSource.Pause();
        }
    }

    public void ResumeEnemyMusic()
    {
        if (musicSource != null)
        {
            musicSource.UnPause();
        }
    }

    // --- Phone/minigame audio: follows phone state only --------------------

    public void PlayPhoneAudio(AudioClip clip)
    {
        if (phoneAudioSource == null || clip == null)
        {
            return;
        }

        phoneAudioSource.clip = clip;
        phoneAudioSource.loop = true;
        phoneAudioSource.Play();
    }

    public void PausePhoneAudio()
    {
        if (phoneAudioSource != null)
        {
            phoneAudioSource.Pause();
        }
    }

    public void ResumePhoneAudio()
    {
        if (phoneAudioSource != null)
        {
            phoneAudioSource.UnPause();
        }
    }

    public void StopPhoneAudio()
    {
        if (phoneAudioSource != null)
        {
            phoneAudioSource.Stop();
        }
    }

    public void PauseSessionAudio()
    {
        foreach (var source in new[] { ambientSource1, ambientSource2, musicSource, sfxSource, phoneAudioSource })
            if (source != null && source.isPlaying && !pausedSources.Contains(source)) { pausedSources.Add(source); source.Pause(); }
    }

    public void ResumeSessionAudio()
    {
        foreach (var source in pausedSources)
            if (source != null && (source != phoneAudioSource || (PlayerScript.Instance != null && PlayerScript.Instance.IsPhoneOn()))) source.UnPause();
        pausedSources.Clear();
    }

    // --- One-shot effects and defeat ---------------------------------------

    public void PlaySFX(AudioClip clip)
    {
        if (sfxSource == null || clip == null)
        {
            return;
        }

        sfxSource.pitch = clip != jumpScareClip ? Random.Range(0.9f, 1.1f) : 1f;
        sfxSource.PlayOneShot(clip);
        SfxPlayed?.Invoke(clip);
    }

    public void JumpScare()
    {
        if (ambientSource1 != null)
        {
            ambientSource1.Stop();
        }

        if (ambientSource2 != null)
        {
            ambientSource2.Stop();
        }

        StopEnemyMusic();
        StopPhoneAudio();

        if (sfxSource != null && jumpScareClip != null)
        {
            sfxSource.pitch = 1f;
            sfxSource.PlayOneShot(jumpScareClip);
        }
    }
}
