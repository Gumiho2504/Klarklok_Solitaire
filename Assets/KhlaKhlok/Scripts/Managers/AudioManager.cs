using UnityEngine;

namespace KhlaKhlok.Managers
{
    /// <summary>
    /// Plays SFX and background music.
    /// Two AudioSources: one for SFX (one-shot), one for looping BGM.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        private const string PREFS_SFX   = "KhlaKhlok_SFX";
        private const string PREFS_MUSIC  = "KhlaKhlok_Music";

        [Header("Audio Sources")]
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioSource musicSource;

        [Header("SFX Clips")]
        public AudioClip tileClick;
        public AudioClip matchSuccess;
        public AudioClip comboSuccess;
        public AudioClip winFanfare;
        public AudioClip loseSound;
        public AudioClip buttonClick;
        public AudioClip coinEarned;
        public AudioClip shuffleSound;

        [Header("Music")]
        public AudioClip mainMenuMusic;
        public AudioClip gameplayMusic;

        public bool SfxEnabled   { get; private set; }
        public bool MusicEnabled { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            SfxEnabled   = PlayerPrefs.GetInt(PREFS_SFX,   1) == 1;
            MusicEnabled = PlayerPrefs.GetInt(PREFS_MUSIC,  1) == 1;

            ApplyMusicEnabled();
        }

        // ── Public API ─────────────────────────────────────────────────────
        public void PlaySfx(AudioClip clip)
        {
            if (!SfxEnabled || clip == null) return;
            sfxSource.PlayOneShot(clip);
        }

        public void PlayMusic(AudioClip clip)
        {
            if (clip == null) return;
            musicSource.clip = clip;
            musicSource.loop = true;
            if (MusicEnabled) musicSource.Play();
        }

        public void StopMusic() => musicSource.Stop();

        public void ToggleSfx()
        {
            SfxEnabled = !SfxEnabled;
            PlayerPrefs.SetInt(PREFS_SFX, SfxEnabled ? 1 : 0);
            PlayerPrefs.Save();
        }

        public void ToggleMusic()
        {
            MusicEnabled = !MusicEnabled;
            PlayerPrefs.SetInt(PREFS_MUSIC, MusicEnabled ? 1 : 0);
            PlayerPrefs.Save();
            ApplyMusicEnabled();
        }

        // Convenience shortcuts
        public void PlayTileClick()    => PlaySfx(tileClick);
        public void PlayMatch()        => PlaySfx(matchSuccess);
        public void PlayCombo()        => PlaySfx(comboSuccess);
        public void PlayWin()          => PlaySfx(winFanfare);
        public void PlayLose()         => PlaySfx(loseSound);
        public void PlayButton()       => PlaySfx(buttonClick);
        public void PlayCoinEarned()   => PlaySfx(coinEarned);
        public void PlayShuffle()      => PlaySfx(shuffleSound);

        private void ApplyMusicEnabled()
        {
            if (MusicEnabled && musicSource.clip != null && !musicSource.isPlaying)
                musicSource.Play();
            else if (!MusicEnabled)
                musicSource.Pause();
        }
    }
}
