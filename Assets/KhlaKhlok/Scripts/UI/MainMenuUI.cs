using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

namespace KhlaKhlok.UI
{
    /// <summary>
    /// Main menu — three play buttons + settings.
    /// Quick Play and Classic Mode have lock/unlock visual states.
    /// </summary>
    public class MainMenuUI : MonoBehaviour
    {
        [Header("Buttons")]
        [SerializeField] private Button playButton;
        [SerializeField] private Button quickPlayButton;
        [SerializeField] private Button classicButton;
        [SerializeField] private Button levelSelectButton;
        [SerializeField] private Button settingsButton;

        [Header("Quick Play")]
        [SerializeField] private GameObject quickPlayLoadingPanel;
        [SerializeField] private Image quickPlayProgressBar;
        [SerializeField] private Text quickPlayLevelText;
        [SerializeField] private float loadingDuration = 1.4f;

        [Header("Classic Button State")]
        [SerializeField] private GameObject classicLockedOverlay;
        [SerializeField] private Text classicUnlockHintText;
        [SerializeField] private GameObject classicNewBadge;
        [SerializeField] private int classicUnlockLevel = 10;

        [Header("Settings Panel")]
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private Button sfxToggle;
        [SerializeField] private Button musicToggle;
        [SerializeField] private Text sfxLabel;
        [SerializeField] private Text musicLabel;
        [SerializeField] private Button settingsClose;

        [Header("Classic Preview")]


        private Coroutine loadingCoroutine;

        private void Start()
        {
            // ── PLAY → level select
            playButton?.onClick.AddListener(() =>
            {
                Managers.AudioManager.Instance?.PlayButton();
                Managers.GameManager.Instance?.LoadLevelSelect();
            });

            // ── ⚡ QUICK PLAY → loading animation → game
            quickPlayButton?.onClick.AddListener(() =>
            {
                Managers.AudioManager.Instance?.PlayButton();
                StartQuickPlayFlow();
            });

            // ── 🎲 CLASSIC MODE
            classicButton?.onClick.AddListener(() =>
            {

                Managers.AudioManager.Instance?.PlayButton();
                if (!IsClassicUnlocked())
                {
                    Managers.UIManager.Instance?.ShowMessage(
                        $"Reach Level {classicUnlockLevel} to unlock!");
                    ShakeButton(classicButton);
                    return;
                }
                Managers.ClassicModeManager.Instance?.Randomise();
                Managers.GameManager.Instance?.StartClassic();
            });

            // ── LEVEL SELECT
            levelSelectButton?.onClick.AddListener(() =>
            {
                Managers.AudioManager.Instance?.PlayButton();
                Managers.GameManager.Instance?.LoadLevelSelect();
            });

            // ── SETTINGS
            settingsButton?.onClick.AddListener(() =>
            {
                Managers.AudioManager.Instance?.PlayButton();
                settingsPanel?.SetActive(true);
                RefreshSettingsLabels();
            });

            sfxToggle?.onClick.AddListener(() =>
            {
                Managers.AudioManager.Instance?.ToggleSfx();
                RefreshSettingsLabels();
            });
            musicToggle?.onClick.AddListener(() =>
            {
                Managers.AudioManager.Instance?.ToggleMusic();
                RefreshSettingsLabels();
            });
            settingsClose?.onClick.AddListener(() => settingsPanel?.SetActive(false));

            // Set initial states
            RefreshClassicButton();
        }

        private void OnEnable() => RefreshClassicButton();

        // ── Quick Play flow ────────────────────────────────────────────
        private void StartQuickPlayFlow()
        {
            // Show loading panel with level info
            quickPlayLoadingPanel?.SetActive(true);
            int levelNum = (Managers.LevelManager.Instance?.CurrentLevelIndex ?? 0) + 1;
            quickPlayLevelText.text = $"Resuming Level {levelNum}...";

            if (loadingCoroutine != null) StopCoroutine(loadingCoroutine);
            loadingCoroutine = StartCoroutine(QuickPlayLoad());
        }

        private IEnumerator QuickPlayLoad()
        {
            float t = 0;
            while (t < loadingDuration)
            {
                t += Time.deltaTime;
                if (quickPlayProgressBar != null)
                    quickPlayProgressBar.fillAmount = t / loadingDuration;
                yield return null;
            }

            quickPlayLoadingPanel?.SetActive(false);
            Managers.GameManager.Instance?.StartQuickPlay();
        }

        // ── Classic button ─────────────────────────────────────────────
        private bool IsClassicUnlocked()
        {
            int maxUnlocked = Managers.LevelManager.Instance?.MaxUnlockedIndex ?? 0;
            return maxUnlocked >= classicUnlockLevel - 1;
        }

        private void RefreshClassicButton()
        {
            bool unlocked = IsClassicUnlocked();
            classicLockedOverlay?.SetActive(!unlocked);
            classicNewBadge?.SetActive(unlocked);

            if (classicUnlockHintText != null)
                classicUnlockHintText.text = $"Reach Level {classicUnlockLevel}";
        }

        private void RefreshSettingsLabels()
        {
            var am = Managers.AudioManager.Instance;
            if (am == null) return;
            sfxLabel.text = am.SfxEnabled ? "SFX: ON" : "SFX: OFF";
            musicLabel.text = am.MusicEnabled ? "Music: ON" : "Music: OFF";
        }

        // ── Shake animation (when tapping locked button) ───────────────
        private void ShakeButton(Button btn)
        {
            if (btn == null) return;
            StartCoroutine(ShakeAnim(btn.transform));
        }

        private IEnumerator ShakeAnim(Transform t)
        {
            Vector3 origin = t.localPosition;
            float dur = 0.4f, elapsed = 0f, freq = 30f, amp = 6f;
            while (elapsed < dur)
            {
                float x = Mathf.Sin(elapsed * freq * Mathf.PI * 2f) * amp * (1f - elapsed / dur);
                t.localPosition = origin + Vector3.right * x;
                elapsed += Time.deltaTime;
                yield return null;
            }
            t.localPosition = origin;
        }
    }
}
