using UnityEngine;
using UnityEngine.SceneManagement;
using KhlaKhlok.Data;

namespace KhlaKhlok.Managers
{
    /// <summary>
    /// Orchestrates scene transitions for all three modes.
    ///
    /// Scene names (must match Build Settings):
    ///   Boot, MainMenu, LevelSelect, Game
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        private const string SCENE_BOOT = "Boot";
        private const string SCENE_MAINMENU = "MainMenu";
        private const string SCENE_LEVELSEL = "LevelSelect";
        private const string SCENE_GAME = "Game";

        // What mode to launch when Game scene loads
        private GameMode pendingMode;
        private int pendingClassicSeed;

        public GameMode ActiveMode { get; private set; } = GameMode.Normal;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }

        private void Start()
        {
            EnsureManager<CoinManager>("CoinManager");
            EnsureManager<LevelManager>("LevelManager");
            EnsureManager<AudioManager>("AudioManager");
            EnsureManager<ClassicModeManager>("ClassicModeManager");
            LoadMainMenu();
        }

        // ── Navigation ─────────────────────────────────────────────────

        public void LoadMainMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SCENE_MAINMENU);
            AudioManager.Instance?.PlayMusic(AudioManager.Instance.mainMenuMusic);
        }

        public void LoadLevelSelect()
        {
            SceneManager.LoadScene(SCENE_LEVELSEL);
        }

        /// <summary>Normal: pick level from level select, then call this.</summary>
        public void StartLevel(int levelIndex)
        {
            LevelManager.Instance.SetCurrentLevel(levelIndex);
            pendingMode = GameMode.Normal;
            ActiveMode = GameMode.Normal;
            LoadGameScene();
        }

        /// <summary>⚡ Quick Play: skip level select, jump to current level.</summary>
        public void StartQuickPlay()
        {
            pendingMode = GameMode.QuickPlay;
            ActiveMode = GameMode.QuickPlay;
            LoadGameScene();
        }

        /// <summary>🎲 Classic Mode: load with seed (from ClassicModeManager).</summary>
        public void StartClassic()
        {
            Debug.Log("[GameManager] StartClassic called");
            if (ClassicModeManager.Instance == null || !ClassicModeManager.Instance.IsUnlocked)
            {
                UIManager.Instance?.ShowMessage("Reach Level 10 to unlock Classic Mode!");
                return;
            }
            pendingMode = GameMode.Classic;
            pendingClassicSeed = ClassicModeManager.Instance.CurrentSeed;
            ActiveMode = GameMode.Classic;
            Debug.Log($"[GameManager] StartClassic - pendingMode={pendingMode}, CurrentSeed={pendingClassicSeed}");
            LoadGameScene(GameMode.Classic);
        }

        // Internal: used by LevelManager.StartQuickPlay too
        public void LoadGameScene(GameMode mode = GameMode.Normal)
        {
            pendingMode = mode;
            ActiveMode = mode;
            SceneManager.sceneLoaded += OnGameSceneLoaded;
            SceneManager.LoadScene(SCENE_GAME);
            AudioManager.Instance?.PlayMusic(AudioManager.Instance.gameplayMusic);
        }

        private void OnGameSceneLoaded(Scene scene, LoadSceneMode _)
        {
            SceneManager.sceneLoaded -= OnGameSceneLoaded;
            Debug.Log($"[GameManager] OnGameSceneLoaded - pendingMode={pendingMode}");

            switch (pendingMode)
            {
                case GameMode.Normal:
                    var level = LevelManager.Instance?.GetCurrentLevel();
                    if (level != null) Core.BoardManager.Instance?.LoadLevel(level);
                    break;

                case GameMode.QuickPlay:
                    Core.BoardManager.Instance?.LoadQuickPlay();
                    break;

                case GameMode.Classic:
                    var cm = ClassicModeManager.Instance;
                    Debug.Log($"[GameManager] Classic mode - cm={cm}, CurrentLayout={cm?.CurrentLayout}, CurrentSeed={cm?.CurrentSeed}");
                    if (cm?.CurrentLayout != null)
                        Core.BoardManager.Instance?.LoadClassic(cm.CurrentLayout, cm.CurrentSeed);
                    break;
            }
        }

        // ── Pause ──────────────────────────────────────────────────────
        public void Pause() => Time.timeScale = 0f;
        public void Resume() => Time.timeScale = 1f;

        private void OnApplicationPause(bool p) { if (p) PlayerPrefs.Save(); }
        private void OnApplicationQuit() { PlayerPrefs.Save(); }

        private void EnsureManager<T>(string name) where T : Component
        {
            if (FindFirstObjectByType<T>() != null) return;
            var go = new GameObject(name);
            go.AddComponent<T>();
            DontDestroyOnLoad(go);
        }
    }
}
