using UnityEngine;
using UnityEngine.SceneManagement;

namespace KhlaKhlok.Managers
{
    /// <summary>
    /// Top-level orchestrator.
    /// Handles scene transitions, pause, and app lifecycle events.
    /// Place on a DontDestroyOnLoad GameObject in the Boot scene.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        // ── Scene names (match your Build Settings) ────────────────────────
        private const string SCENE_MAINMENU  = "MainMenu";
        private const string SCENE_LEVELSEL  = "LevelSelect";
        private const string SCENE_GAME      = "Game";

        public bool IsPaused { get; private set; }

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
            // Ensure sub-managers exist
            EnsureManager<CoinManager>("CoinManager");
            EnsureManager<LevelManager>("LevelManager");
            EnsureManager<AudioManager>("AudioManager");

            LoadMainMenu();
        }

        // ── Scene navigation ───────────────────────────────────────────────
        public void LoadMainMenu()
        {
            Time.timeScale = 1f;
            IsPaused = false;
            SceneManager.LoadScene(SCENE_MAINMENU);
            AudioManager.Instance?.PlayMusic(AudioManager.Instance.mainMenuMusic);
        }

        public void LoadLevelSelect()
        {
            SceneManager.LoadScene(SCENE_LEVELSEL);
        }

        public void StartLevel(int levelIndex)
        {
            LevelManager.Instance.SetCurrentLevel(levelIndex);
            SceneManager.sceneLoaded += OnGameSceneLoaded;
            SceneManager.LoadScene(SCENE_GAME);
            AudioManager.Instance?.PlayMusic(AudioManager.Instance.gameplayMusic);
        }

        private void OnGameSceneLoaded(UnityEngine.SceneManagement.Scene scene,
                                        LoadSceneMode mode)
        {
            SceneManager.sceneLoaded -= OnGameSceneLoaded;
            var level = LevelManager.Instance.GetCurrentLevel();
            if (level != null)
                Core.BoardManager.Instance?.LoadLevel(level);
        }

        // ── Pause ──────────────────────────────────────────────────────────
        public void Pause()
        {
            IsPaused = true;
            Time.timeScale = 0f;
        }

        public void Resume()
        {
            IsPaused = false;
            Time.timeScale = 1f;
        }

        // ── App lifecycle ──────────────────────────────────────────────────
        private void OnApplicationPause(bool pausing)
        {
            if (pausing) PlayerPrefs.Save();
        }

        private void OnApplicationQuit()
        {
            PlayerPrefs.Save();
        }

        // ── Helpers ────────────────────────────────────────────────────────
        private void EnsureManager<T>(string goName) where T : Component
        {
            if (FindFirstObjectByType<T>() == null)
            {
                var go = new GameObject(goName);
                go.AddComponent<T>();
                DontDestroyOnLoad(go);
            }
        }
    }
}
