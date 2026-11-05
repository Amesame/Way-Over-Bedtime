using UnityEngine;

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
    public AudioClip parentCheckClip;
    public AudioClip parentBreatheClip;
    public AudioClip parentLeaveClip;
    public AudioClip breatheClip1;
    public AudioClip breatheClip2;
    public AudioClip jumpScareClip;
    
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
        }
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ambientSource1.clip = ambienceClip1;
        ambientSource2.clip = ambienceClip2;
        ambientSource1.Play();
        ambientSource2.Play();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void PlayMusic(AudioClip clip)
    {
        if (clip == musicSource.clip && musicSource.isPlaying)
        {    
            musicSource.Play();
        } else {
            musicSource.clip = clip;
            musicSource.Play();
        }
    }

    public void PauseMusic()
    {
        musicSource.Pause();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip != jumpScareClip)
        {
            sfxSource.pitch = Random.Range(0.9f, 1.1f);
        } else {
            sfxSource.pitch = 1f;
        }
        sfxSource.PlayOneShot(clip);
    }

    public void JumpScare()
    {
        ambientSource1.Stop();
        ambientSource2.Stop();
        musicSource.Stop();
        sfxSource.PlayOneShot(jumpScareClip);
    }
}
