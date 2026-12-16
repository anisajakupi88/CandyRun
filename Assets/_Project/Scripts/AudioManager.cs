using UnityEngine;

// Plays all sounds: looping background music and short sound effects.
// Other scripts call AudioManager.Instance.PlayPickup(), PlayJump() and so on.
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources (on this object)")]
    [SerializeField] AudioSource musicSource;   // loops the music
    [SerializeField] AudioSource sfxSource;     // game sound effects
    [SerializeField] AudioSource uiSource;      // button clicks (keep working while paused)

    [Header("Clips")]
    [SerializeField] AudioClip music;
    [SerializeField] AudioClip pickup;
    [SerializeField] AudioClip bonus;
    [SerializeField] AudioClip jump;
    [SerializeField] AudioClip crash;
    [SerializeField] AudioClip pop;
    [SerializeField] AudioClip click;

    [Header("Variation")]
    [SerializeField] Vector2 pitchRange = new Vector2(0.92f, 1.08f);   // small random pitch change

    bool muted;

    void Awake()
    {
        Instance = this;
        musicSource.clip = music;
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        uiSource.ignoreListenerPause = true;   // clicks still play while the game is paused
    }

    public void PlayMusic() { if (music != null && !musicSource.isPlaying) musicSource.Play(); }
    public void StopMusic() => musicSource.Stop();

    public void PlayPickup() => PlaySfx(pickup);
    public void PlayBonus()  => PlaySfx(bonus != null ? bonus : pickup);
    public void PlayJump()   => PlaySfx(jump);
    public void PlayCrash()  => PlaySfx(crash);
    public void PlayPop()    => PlaySfx(pop);
    public void PlayClick()  { if (click != null) uiSource.PlayOneShot(click); }

    // Optional "Sound On/Off" button.
    public void ToggleMute()
    {
        muted = !muted;
        AudioListener.volume = muted ? 0f : 1f;   // master volume for everything
    }

    void PlaySfx(AudioClip clip)
    {
        if (clip == null) return;
        // A slightly different pitch each time keeps repeated sounds from feeling robotic.
        sfxSource.pitch = Random.Range(pitchRange.x, pitchRange.y);
        sfxSource.PlayOneShot(clip);
    }
}
