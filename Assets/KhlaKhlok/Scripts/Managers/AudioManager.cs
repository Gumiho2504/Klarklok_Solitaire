using UnityEngine;

namespace KhlaKhlok.Managers
{
    [RequireComponent(typeof(AudioSource))]
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        private const string KEY_SFX = "KhlaKhlok_SFX";
        private const string KEY_MUSIC = "KhlaKhlok_Music";

        [Header("Sources")]
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioSource musicSource;

        [Header("SFX")]
        public AudioClip tileClick;
        public AudioClip matchSuccess;
        public AudioClip comboHit;
        public AudioClip winFanfare;
        public AudioClip loseSound;
        public AudioClip buttonClick;
        public AudioClip coinEarned;
        public AudioClip shuffleSound;
        public AudioClip classicUnlock;

        [Header("Music")]
        public AudioClip mainMenuMusic;
        public AudioClip gameplayMusic;
        public AudioClip classicMusic;

        public bool SfxEnabled { get; private set; }
        public bool MusicEnabled { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SfxEnabled = PlayerPrefs.GetInt(KEY_SFX, 1) == 1;
            MusicEnabled = PlayerPrefs.GetInt(KEY_MUSIC, 1) == 1;
        }

        public void PlaySfx(AudioClip clip) { if (SfxEnabled && clip) sfxSource.PlayOneShot(clip); }
        public void PlayMusic(AudioClip clip)
        {
            if (!clip) return;
            musicSource.clip = clip;
            musicSource.loop = true;
            if (MusicEnabled) musicSource.Play(); else musicSource.Stop();
        }

        // Shortcuts
        public void PlayTileClick() => PlaySfx(tileClick);
        public void PlayMatch() => PlaySfx(matchSuccess);
        public void PlayCombo() => PlaySfx(comboHit);
        public void PlayWin() => PlaySfx(winFanfare);
        public void PlayLose() => PlaySfx(loseSound);
        public void PlayButton() => PlaySfx(buttonClick);
        public void PlayCoin() => PlaySfx(coinEarned);
        public void PlayShuffle() => PlaySfx(shuffleSound);
        public void PlayClassicUnlock() => PlaySfx(classicUnlock);

        public void ToggleSfx()
        {
            SfxEnabled = !SfxEnabled;
            PlayerPrefs.SetInt(KEY_SFX, SfxEnabled ? 1 : 0);
            PlayerPrefs.Save();
        }

        public void ToggleMusic()
        {
            MusicEnabled = !MusicEnabled;
            PlayerPrefs.SetInt(KEY_MUSIC, MusicEnabled ? 1 : 0);
            PlayerPrefs.Save();
            if (MusicEnabled && musicSource.clip) musicSource.Play();
            else musicSource.Pause();
        }
    }
}
