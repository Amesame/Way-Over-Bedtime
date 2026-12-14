using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using System.Collections.Generic;
using WayOverBedtime.Audio;
using WayOverBedtime.Core;
using WayOverBedtime.Data;

/// <summary>
/// C4 audio boundary: the enemy soundtrack has its own source and continues
/// when the phone is hidden. Phone/minigame audio uses a separate source.
/// Resolves all game audio from a scalable SoundDatabase asset.
/// </summary>
public class AudioManagerScript : MonoBehaviour
{
    public static AudioManagerScript Instance { get; private set; }

    [Header("Sound Database")]
    [SerializeField] private SoundDatabase soundDatabase;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource ambientSource1;
    [SerializeField] private AudioSource ambientSource2;
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource shadowMusicSource;
    [SerializeField] private AudioSource phoneAudioSource;
    [SerializeField] private AudioSource sfxSource;

    // Legacy scene-serialized fallbacks preserved for backward compatibility when no database entry exists.
    [HideInInspector, FormerlySerializedAs("ambienceClip1"), SerializeField] private AudioClip legacyAmbienceClip1;
    [HideInInspector, FormerlySerializedAs("ambienceClip2"), SerializeField] private AudioClip legacyAmbienceClip2;
    [HideInInspector, FormerlySerializedAs("phoneToggleClip"), SerializeField] private AudioClip legacyPhoneToggleClip;
    [HideInInspector, FormerlySerializedAs("phonePowerToggleClip"), SerializeField] private AudioClip legacyPhonePowerToggleClip;
    [HideInInspector, FormerlySerializedAs("parentFootstepsClip"), SerializeField] private AudioClip legacyParentFootstepsClip;
    [HideInInspector, FormerlySerializedAs("parentRunningFootstepsClip"), SerializeField] private AudioClip legacyParentRunningFootstepsClip;
    [HideInInspector, FormerlySerializedAs("parentCheckClip"), SerializeField] private AudioClip legacyParentCheckClip;
    [HideInInspector, FormerlySerializedAs("parentBreatheClip"), SerializeField] private AudioClip legacyParentBreatheClip;
    [HideInInspector, FormerlySerializedAs("parentLeaveClip"), SerializeField] private AudioClip legacyParentLeaveClip;
    [HideInInspector, FormerlySerializedAs("breatheClip1"), SerializeField] private AudioClip legacyBreatheClip1;
    [HideInInspector, FormerlySerializedAs("breatheClip2"), SerializeField] private AudioClip legacyBreatheClip2;
    [HideInInspector, FormerlySerializedAs("jumpScareClip"), SerializeField] private AudioClip legacyJumpScareClip;
    [HideInInspector, SerializeField] private AudioClip legacyMotherJumpScareClip;
    [HideInInspector, SerializeField] private AudioClip legacyFatherJumpScareClip;
    [HideInInspector, SerializeField] private AudioClip legacyShadowJumpScareClip;
    [HideInInspector, SerializeField] private AudioClip legacyPandaJumpScareClip;
    [HideInInspector, SerializeField] private AudioClip legacyUiMusic;
    [HideInInspector, FormerlySerializedAs("normalMusic"), SerializeField] private AudioClip legacyNormalMusic;
    [HideInInspector, FormerlySerializedAs("motherMusic"), SerializeField] private AudioClip legacyMotherMusic;
    [HideInInspector, FormerlySerializedAs("fatherMusic"), SerializeField] private AudioClip legacyFatherMusic;
    [HideInInspector, FormerlySerializedAs("shadowMusic"), SerializeField] private AudioClip legacyShadowMusic;

    private PreferencesData mix = new PreferencesData();
    private float musicVolume = 1f;
    private float effectsVolume = 1f;
    // Two sound IDs may share a clip but still have independent player settings.
    private string currentMusicId;
    private float currentMusicEntryVolume = 1f;
    private float currentShadowEntryVolume = 1f;
    private float currentPhoneEntryVolume = 1f;
    private float ambient1EntryVolume = 1f;
    private float ambient2EntryVolume = 1f;
    private bool shadowMusicActive;
    private bool hasStarted;
    private readonly List<AudioSource> pausedSources = new List<AudioSource>();

    public SoundDatabase Database => ResolveDatabase();

    public AudioClip ambienceClip1 { get => GetClip(SoundIds.Ambience1, legacyAmbienceClip1); set => legacyAmbienceClip1 = value; }
    public AudioClip ambienceClip2 { get => GetClip(SoundIds.Ambience2, legacyAmbienceClip2); set => legacyAmbienceClip2 = value; }
    public AudioClip phoneToggleClip { get => GetClip(SoundIds.PhoneToggle, legacyPhoneToggleClip); set => legacyPhoneToggleClip = value; }
    public AudioClip phonePowerToggleClip { get => GetClip(SoundIds.PhonePowerToggle, legacyPhonePowerToggleClip); set => legacyPhonePowerToggleClip = value; }
    public AudioClip parentFootstepsClip { get => GetClip(SoundIds.ParentFootsteps, legacyParentFootstepsClip); set => legacyParentFootstepsClip = value; }
    public AudioClip parentRunningFootstepsClip { get => GetClip(SoundIds.ParentRunningFootsteps, legacyParentRunningFootstepsClip); set => legacyParentRunningFootstepsClip = value; }
    public AudioClip parentCheckClip { get => GetClip(SoundIds.ParentCheck, legacyParentCheckClip); set => legacyParentCheckClip = value; }
    public AudioClip parentBreatheClip { get => GetClip(SoundIds.ParentBreathe, legacyParentBreatheClip); set => legacyParentBreatheClip = value; }
    public AudioClip parentLeaveClip { get => GetClip(SoundIds.ParentLeave, legacyParentLeaveClip); set => legacyParentLeaveClip = value; }
    public AudioClip breatheClip1 { get => GetClip(SoundIds.Breathe1, legacyBreatheClip1); set => legacyBreatheClip1 = value; }
    public AudioClip breatheClip2 { get => GetClip(SoundIds.Breathe2, legacyBreatheClip2); set => legacyBreatheClip2 = value; }
    public AudioClip jumpScareClip { get => GetClip(SoundIds.JumpScare, legacyJumpScareClip); set => legacyJumpScareClip = value; }
    public AudioClip motherJumpScareClip { get => GetClip(SoundIds.MotherJumpScare, legacyMotherJumpScareClip != null ? legacyMotherJumpScareClip : jumpScareClip); set => legacyMotherJumpScareClip = value; }
    public AudioClip fatherJumpScareClip { get => GetClip(SoundIds.FatherJumpScare, legacyFatherJumpScareClip != null ? legacyFatherJumpScareClip : jumpScareClip); set => legacyFatherJumpScareClip = value; }
    public AudioClip shadowJumpScareClip { get => GetClip(SoundIds.ShadowJumpScare, legacyShadowJumpScareClip != null ? legacyShadowJumpScareClip : jumpScareClip); set => legacyShadowJumpScareClip = value; }
    public AudioClip pandaJumpScareClip { get => GetClip(SoundIds.PandaJumpScare, legacyPandaJumpScareClip != null ? legacyPandaJumpScareClip : jumpScareClip); set => legacyPandaJumpScareClip = value; }
    public AudioClip uiMusic { get => GetClip(SoundIds.UiMusic, legacyUiMusic); set => legacyUiMusic = value; }
    public AudioClip normalMusic { get => GetClip(SoundIds.NormalMusic, legacyNormalMusic); set => legacyNormalMusic = value; }
    public AudioClip motherMusic { get => GetClip(SoundIds.MotherMusic, legacyMotherMusic); set => legacyMotherMusic = value; }
    public AudioClip fatherMusic { get => GetClip(SoundIds.FatherMusic, legacyFatherMusic); set => legacyFatherMusic = value; }
    public AudioClip shadowMusic { get => GetClip(SoundIds.ShadowMusic, legacyShadowMusic); set => legacyShadowMusic = value; }

    public static string MusicIdFor(ThreatKind kind) => kind == ThreatKind.Mother ? SoundIds.MotherMusic : kind == ThreatKind.Father ? SoundIds.FatherMusic : SoundIds.ShadowMusic;
    public AudioClip MusicFor(ThreatKind kind) => kind == ThreatKind.Mother ? motherMusic : kind == ThreatKind.Father ? fatherMusic : shadowMusic;

    public static string JumpScareIdFor(DefeatCause cause)
    {
        switch (cause)
        {
            case DefeatCause.Mother: return SoundIds.MotherJumpScare;
            case DefeatCause.Father: return SoundIds.FatherJumpScare;
            case DefeatCause.Shadow: return SoundIds.ShadowJumpScare;
            case DefeatCause.Obstacle: return SoundIds.PandaJumpScare;
            default: return SoundIds.JumpScare;
        }
    }

    public static string JumpScareIdFor(ThreatKind kind)
    {
        switch (kind)
        {
            case ThreatKind.Mother: return SoundIds.MotherJumpScare;
            case ThreatKind.Father: return SoundIds.FatherJumpScare;
            case ThreatKind.Shadow: return SoundIds.ShadowJumpScare;
            default: return SoundIds.JumpScare;
        }
    }

    public AudioClip JumpScareFor(DefeatCause cause)
    {
        switch (cause)
        {
            case DefeatCause.Mother: return motherJumpScareClip;
            case DefeatCause.Father: return fatherJumpScareClip;
            case DefeatCause.Shadow: return shadowJumpScareClip;
            case DefeatCause.Obstacle: return pandaJumpScareClip;
            default: return jumpScareClip;
        }
    }

    public AudioSource MusicSource => musicSource;
    public AudioSource ShadowSource => shadowMusicSource;
    public AudioSource MinigameSource => phoneAudioSource;
    public AudioSource EnemySource => shadowMusicActive && shadowMusicSource != null ? shadowMusicSource : musicSource;
    public AudioSource PhoneSource => phoneAudioSource;
    public event System.Action<AudioClip> SfxPlayed;

    public void SetDatabase(SoundDatabase database)
    {
        soundDatabase = database;
    }

    private SoundDatabase ResolveDatabase()
    {
        if (soundDatabase == null)
        {
            soundDatabase = SoundDatabase.LoadDefault();
        }

        return soundDatabase;
    }

    public SoundEntry GetSound(string soundId)
    {
        SoundDatabase db = ResolveDatabase();
        return db != null ? db.GetEntry(soundId) : null;
    }

    public AudioClip GetClip(string soundId)
    {
        SoundEntry entry = GetSound(soundId);
        return entry != null ? entry.clip : null;
    }

    private AudioClip GetClip(string soundId, AudioClip fallback)
    {
        AudioClip fromDb = GetClip(soundId);
        return fromDb != null ? fromDb : fallback;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        if (transform.parent != null)
        {
            transform.SetParent(null);
        }
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += HandleSceneLoaded;
        ResolveDatabase();

        ambientSource1 = EnsureAudioSource(ambientSource1, "AmbientSource1", true);
        ambientSource2 = EnsureAudioSource(ambientSource2, "AmbientSource2", true);
        musicSource = EnsureAudioSource(musicSource, "MusicSource", true);
        shadowMusicSource = EnsureAudioSource(shadowMusicSource, "ShadowMusicSource", true);
        phoneAudioSource = EnsureAudioSource(phoneAudioSource, "MinigameMusicSource", true);
        sfxSource = EnsureAudioSource(sfxSource, "SfxSource", false);
    }

    private AudioSource EnsureAudioSource(AudioSource existing, string childName, bool loop)
    {
        AudioSource source = existing;
        if (source == null)
        {
            Transform child = transform.Find(childName);
            if (child != null)
            {
                source = child.GetComponent<AudioSource>() ?? child.gameObject.AddComponent<AudioSource>();
            }
            else
            {
                GameObject go = new GameObject(childName);
                go.transform.SetParent(transform, false);
                source = go.AddComponent<AudioSource>();
            }
        }

        source.playOnAwake = false;
        source.loop = loop;
        return source;
    }

    private void Start()
    {
        hasStarted = true;
        if (NightController.Instance != null)
        {
            BeginNightSceneAudio();
        }
        else if (!string.Equals(SceneManager.GetActiveScene().name, "DeathScene", System.StringComparison.OrdinalIgnoreCase))
        {
            BeginUiSceneAudio();
        }
    }

    private void BeginUiSceneAudio()
    {
        StopSessionLoops();
        ApplyPreferences();
        PlayUiMusic();
    }

    public void PlayUiMusic()
    {
        PlayMusic(SoundIds.UiMusic, legacyUiMusic);
    }

    private void BeginNightSceneAudio()
    {
        pausedSources.Clear();
        StopShadowMusic();
        StopPhoneAudio();

        PlayAmbience(SoundIds.Ambience1, 0, legacyAmbienceClip1);
        PlayAmbience(SoundIds.Ambience2, 1, legacyAmbienceClip2);

        ApplyPreferences();
        PlayMusic(SoundIds.NormalMusic, legacyNormalMusic);
        if (NightController.Instance != null) PauseSessionAudio();
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!hasStarted || mode != LoadSceneMode.Single)
        {
            return;
        }

        if (string.Equals(scene.name, "DeathScene", System.StringComparison.OrdinalIgnoreCase))
        {
            // Keep sfxSource playing so the jumpscare sound carries over into DeathScene.
            StopSessionLoops();
            return;
        }

        if (sfxSource != null)
        {
            sfxSource.Stop();
        }

        if (NightController.Instance != null)
        {
            BeginNightSceneAudio();
        }
        else
        {
            BeginUiSceneAudio();
        }
    }

    private void StopSessionLoops()
    {
        pausedSources.Clear();
        if (ambientSource1 != null) ambientSource1.Stop();
        if (ambientSource2 != null) ambientSource2.Stop();
        StopShadowMusic();
        if (musicSource != null) musicSource.Stop();
        StopPhoneAudio();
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
        if (shadowMusicSource != null) UpdateShadowVolume();
        if (ambientSource1 != null) ambientSource1.volume = volume * ambient1EntryVolume;
        if (ambientSource2 != null) ambientSource2.volume = volume * ambient2EntryVolume;
    }

    public void SetEffectsVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);
        effectsVolume = volume;
        if (sfxSource != null) sfxSource.volume = volume;
        if (phoneAudioSource != null) phoneAudioSource.volume = volume * mix.soundMix[(int)MixChannel.Phone] * currentPhoneEntryVolume;
    }

    private void UpdateCueVolume()
    {
        var clip = musicSource.clip;
        float gain = 1f;
        if (currentMusicId == SoundIds.MotherMusic) gain = mix.soundMix[(int)MixChannel.Mother];
        else if (currentMusicId == SoundIds.FatherMusic) gain = mix.soundMix[(int)MixChannel.Father];
        else if (clip != null && clip == motherMusic) gain = mix.soundMix[(int)MixChannel.Mother];
        else if (clip != null && clip == fatherMusic) gain = mix.soundMix[(int)MixChannel.Father];
        else if (clip != null && clip == shadowMusic) gain = mix.soundMix[(int)MixChannel.Shadow];
        musicSource.volume = musicVolume * gain * currentMusicEntryVolume;
    }

    private void UpdateShadowVolume()
    {
        if (shadowMusicSource == null)
        {
            return;
        }

        shadowMusicSource.volume = musicVolume * mix.soundMix[(int)MixChannel.Shadow] * currentShadowEntryVolume;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
        if (Instance == this)
        {
            Instance = null;
        }
    }

    // --- Scalable database playback API ------------------------------------

    public void Play(string soundId)
    {
        SoundEntry entry = GetSound(soundId);
        if (entry == null || entry.clip == null)
        {
            return;
        }

        switch (entry.category)
        {
            case SoundCategory.Sfx:
                PlaySFX(entry);
                break;
            case SoundCategory.Music:
                PlayMusic(entry);
                break;
            case SoundCategory.Ambience:
                PlayAmbience(soundId, 0);
                break;
            case SoundCategory.Phone:
                PlayPhoneAudio(entry);
                break;
        }
    }

    public void PlayAmbience(string soundId, int channel = 0)
    {
        PlayAmbience(soundId, channel, null);
    }

    private void PlayAmbience(string soundId, int channel, AudioClip fallback)
    {
        AudioSource target = channel == 0 ? ambientSource1 : ambientSource2;
        if (target == null)
        {
            return;
        }

        SoundEntry entry = GetSound(soundId);
        AudioClip clip = entry != null && entry.clip != null ? entry.clip : fallback;
        if (clip == null)
        {
            return;
        }

        float entryVol = entry != null ? Mathf.Clamp01(entry.volume) : 1f;
        if (channel == 0) ambient1EntryVolume = entryVol;
        else ambient2EntryVolume = entryVol;

        target.clip = clip;
        target.pitch = entry != null ? entry.ResolvePitch() : 1f;
        target.loop = entry != null ? entry.loop : true;
        target.volume = musicVolume * entryVol;
        target.Play();
    }

    // --- Enemy soundtrack: survives phone hide/eye close -------------------

    public void PlayEnemyMusic(ThreatKind kind)
    {
        if (kind == ThreatKind.Shadow)
        {
            PlayShadowMusic();
            return;
        }

        PlayMusic(MusicIdFor(kind), MusicFor(kind));
    }

    public void PlayMusic(string soundId)
    {
        if (string.Equals(soundId, SoundIds.ShadowMusic, System.StringComparison.OrdinalIgnoreCase))
        {
            PlayShadowMusic();
            return;
        }

        PlayMusic(soundId, null);
    }

    private void PlayMusic(string soundId, AudioClip fallback)
    {
        if (string.Equals(soundId, SoundIds.ShadowMusic, System.StringComparison.OrdinalIgnoreCase))
        {
            PlayShadowMusic(fallback);
            return;
        }

        SoundEntry entry = GetSound(soundId);
        if (entry != null && entry.clip != null)
        {
            PlayMusic(entry);
            return;
        }

        if (fallback != null)
        {
            PlayEnemyMusic(fallback);
        }
    }

    private void PlayMusic(SoundEntry entry)
    {
        if (entry == null || entry.clip == null)
        {
            return;
        }

        if (string.Equals(entry.id, SoundIds.ShadowMusic, System.StringComparison.OrdinalIgnoreCase))
        {
            PlayShadowMusic(entry);
            return;
        }

        if (musicSource == null)
        {
            return;
        }

        StopShadowMusic();
        currentMusicEntryVolume = Mathf.Clamp01(entry.volume);
        currentMusicId = entry.id;
        musicSource.clip = entry.clip;
        musicSource.pitch = entry.ResolvePitch();
        musicSource.loop = entry.loop;
        UpdateCueVolume();
        musicSource.Play();
    }

    public void PlayEnemyMusic(AudioClip clip)
    {
        if (clip == null)
        {
            return;
        }

        if (clip == shadowMusic && shadowMusicSource != null)
        {
            PlayShadowMusic(clip);
            return;
        }

        if (musicSource == null)
        {
            return;
        }

        StopShadowMusic();
        currentMusicEntryVolume = 1f;
        currentMusicId = null;
        musicSource.clip = clip;
        musicSource.pitch = 1f;
        UpdateCueVolume();
        musicSource.loop = true;
        musicSource.Play();
    }

    // --- Shadow soundtrack: dedicated AudioSource player -------------------

    public void PlayShadowMusic()
    {
        PlayShadowMusic(legacyShadowMusic);
    }

    private void PlayShadowMusic(AudioClip fallback)
    {
        SoundEntry entry = GetSound(SoundIds.ShadowMusic);
        if (entry != null && entry.clip != null)
        {
            PlayShadowMusic(entry);
            return;
        }

        if (fallback != null)
        {
            PlayShadowMusicClip(fallback);
        }
    }

    private void PlayShadowMusic(SoundEntry entry)
    {
        if (shadowMusicSource == null || entry == null || entry.clip == null)
        {
            return;
        }

        EnsureNormalMusicPlaying();

        shadowMusicActive = true;
        currentShadowEntryVolume = Mathf.Clamp01(entry.volume);
        shadowMusicSource.clip = entry.clip;
        shadowMusicSource.pitch = entry.ResolvePitch();
        shadowMusicSource.loop = entry.loop;
        UpdateShadowVolume();
        shadowMusicSource.Play();
    }

    public void PlayShadowMusicClip(AudioClip clip)
    {
        if (shadowMusicSource == null || clip == null)
        {
            return;
        }

        EnsureNormalMusicPlaying();

        shadowMusicActive = true;
        currentShadowEntryVolume = 1f;
        shadowMusicSource.clip = clip;
        shadowMusicSource.pitch = 1f;
        shadowMusicSource.loop = true;
        UpdateShadowVolume();
        shadowMusicSource.Play();
    }

    private void EnsureNormalMusicPlaying()
    {
        if (musicSource == null)
        {
            return;
        }

        AudioClip normal = normalMusic;
        if (normal == null)
        {
            return;
        }

        if (musicSource.isPlaying && musicSource.clip == normal)
        {
            return;
        }

        SoundEntry entry = GetSound(SoundIds.NormalMusic);
        currentMusicEntryVolume = entry != null ? Mathf.Clamp01(entry.volume) : 1f;
        currentMusicId = SoundIds.NormalMusic;
        musicSource.clip = entry != null && entry.clip != null ? entry.clip : normal;
        musicSource.pitch = entry != null ? entry.ResolvePitch() : 1f;
        musicSource.loop = entry != null ? entry.loop : true;
        UpdateCueVolume();
        musicSource.Play();
    }

    public void StopShadowMusic()
    {
        shadowMusicActive = false;
        if (shadowMusicSource != null)
        {
            shadowMusicSource.Stop();
        }
    }

    public void PauseShadowMusic()
    {
        if (shadowMusicSource != null)
        {
            shadowMusicSource.Pause();
        }
    }

    public void ResumeShadowMusic()
    {
        if (shadowMusicSource != null)
        {
            shadowMusicSource.UnPause();
        }
    }

    public void StopEnemyMusic()
    {
        bool wasShadowOnly = shadowMusicActive
            && musicSource != null
            && musicSource.isPlaying
            && musicSource.clip == normalMusic
            && NightController.Instance != null
            && !NightController.Instance.IsTerminal;

        StopShadowMusic();

        if (wasShadowOnly)
        {
            return;
        }

        if (musicSource != null)
        {
            musicSource.Stop();
            if (NightController.Instance != null && !NightController.Instance.IsTerminal && normalMusic != null)
            {
                PlayMusic(SoundIds.NormalMusic, legacyNormalMusic);
            }
        }
    }

    public void PauseEnemyMusic()
    {
        if (musicSource != null)
        {
            musicSource.Pause();
        }

        if (shadowMusicSource != null)
        {
            shadowMusicSource.Pause();
        }
    }

    public void ResumeEnemyMusic()
    {
        if (musicSource != null)
        {
            musicSource.UnPause();
        }

        if (shadowMusicActive && shadowMusicSource != null)
        {
            shadowMusicSource.UnPause();
        }
    }

    // --- Phone/minigame audio: follows phone state only --------------------

    public void PlayPhoneAudio(string soundId)
    {
        SoundEntry entry = GetSound(soundId);
        if (entry != null && entry.clip != null)
        {
            PlayPhoneAudio(entry);
            return;
        }

        if (soundId == SoundIds.PhonePowerToggle && legacyPhonePowerToggleClip != null)
        {
            PlayPhoneAudio(legacyPhonePowerToggleClip);
        }
    }

    private void PlayPhoneAudio(SoundEntry entry)
    {
        if (phoneAudioSource == null || entry == null || entry.clip == null)
        {
            return;
        }

        currentPhoneEntryVolume = Mathf.Clamp01(entry.volume);
        phoneAudioSource.clip = entry.clip;
        phoneAudioSource.pitch = entry.ResolvePitch();
        phoneAudioSource.loop = entry.loop;
        phoneAudioSource.volume = effectsVolume * mix.soundMix[(int)MixChannel.Phone] * currentPhoneEntryVolume;
        phoneAudioSource.Play();
    }

    public void PlayPhoneAudio(AudioClip clip)
    {
        if (phoneAudioSource == null || clip == null)
        {
            return;
        }

        currentPhoneEntryVolume = 1f;
        phoneAudioSource.clip = clip;
        phoneAudioSource.pitch = 1f;
        phoneAudioSource.loop = true;
        phoneAudioSource.volume = effectsVolume * mix.soundMix[(int)MixChannel.Phone];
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
        foreach (var source in new[] { ambientSource1, ambientSource2, musicSource, shadowMusicSource, sfxSource, phoneAudioSource })
            if (source != null && source.isPlaying && !pausedSources.Contains(source)) { pausedSources.Add(source); source.Pause(); }
    }

    public void ResumeSessionAudio()
    {
        foreach (var source in pausedSources)
            if (source != null && (source != phoneAudioSource || (PlayerScript.Instance != null && PlayerScript.Instance.IsPhoneOn()))) source.UnPause();
        pausedSources.Clear();
    }

    // --- One-shot effects and defeat ---------------------------------------

    public void PlaySFX(string soundId)
    {
        SoundEntry entry = GetSound(soundId);
        if (entry != null && entry.clip != null)
        {
            PlaySFX(entry);
            return;
        }

        AudioClip fallback = GetLegacySfxFallback(soundId);
        if (fallback != null)
        {
            PlaySFX(fallback);
        }
    }

    private void PlaySFX(SoundEntry entry)
    {
        if (sfxSource == null || entry == null || entry.clip == null)
        {
            return;
        }

        sfxSource.pitch = entry.ResolvePitch();
        sfxSource.PlayOneShot(entry.clip, Mathf.Clamp01(entry.volume));
        SfxPlayed?.Invoke(entry.clip);
    }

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
        JumpScare(DefeatCause.None);
    }

    public void JumpScare(ThreatKind kind)
    {
        DefeatCause cause = kind == ThreatKind.Mother
            ? DefeatCause.Mother
            : kind == ThreatKind.Father ? DefeatCause.Father : DefeatCause.Shadow;
        JumpScare(cause);
    }

    public void JumpScare(DefeatCause cause)
    {
        if (ambientSource1 != null)
        {
            ambientSource1.Stop();
        }

        if (ambientSource2 != null)
        {
            ambientSource2.Stop();
        }

        StopShadowMusic();
        if (musicSource != null)
        {
            musicSource.Stop();
        }
        StopPhoneAudio();

        if (sfxSource == null)
        {
            return;
        }

        string soundId = JumpScareIdFor(cause);
        SoundEntry entry = GetSound(soundId);
        if ((entry == null || entry.clip == null) && soundId != SoundIds.JumpScare)
        {
            entry = GetSound(SoundIds.JumpScare);
        }

        if (entry != null && entry.clip != null)
        {
            sfxSource.pitch = entry.ResolvePitch();
            sfxSource.PlayOneShot(entry.clip, Mathf.Clamp01(entry.volume));
            SfxPlayed?.Invoke(entry.clip);
        }
        else
        {
            AudioClip fallback = JumpScareFor(cause);
            if (fallback != null)
            {
                sfxSource.pitch = 1f;
                sfxSource.PlayOneShot(fallback);
                SfxPlayed?.Invoke(fallback);
            }
        }
    }

    private AudioClip GetLegacySfxFallback(string soundId)
    {
        switch (soundId)
        {
            case SoundIds.PhoneToggle: return legacyPhoneToggleClip;
            case SoundIds.ParentFootsteps: return legacyParentFootstepsClip;
            case SoundIds.ParentRunningFootsteps: return legacyParentRunningFootstepsClip;
            case SoundIds.ParentCheck: return legacyParentCheckClip;
            case SoundIds.ParentBreathe: return legacyParentBreatheClip;
            case SoundIds.ParentLeave: return legacyParentLeaveClip;
            case SoundIds.Breathe1: return legacyBreatheClip1;
            case SoundIds.Breathe2: return legacyBreatheClip2;
            case SoundIds.JumpScare: return legacyJumpScareClip;
            case SoundIds.MotherJumpScare: return legacyMotherJumpScareClip != null ? legacyMotherJumpScareClip : legacyJumpScareClip;
            case SoundIds.FatherJumpScare: return legacyFatherJumpScareClip != null ? legacyFatherJumpScareClip : legacyJumpScareClip;
            case SoundIds.ShadowJumpScare: return legacyShadowJumpScareClip != null ? legacyShadowJumpScareClip : legacyJumpScareClip;
            case SoundIds.PandaJumpScare: return legacyPandaJumpScareClip != null ? legacyPandaJumpScareClip : legacyJumpScareClip;
            default: return null;
        }
    }
}
