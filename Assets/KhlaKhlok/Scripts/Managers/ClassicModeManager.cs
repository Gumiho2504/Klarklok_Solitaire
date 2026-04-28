using System.Collections.Generic;
using UnityEngine;
using KhlaKhlok.Data;
using KhlaKhlok.Core;

namespace KhlaKhlok.Managers
{
    /// <summary>
    /// Manages Classic Mode:
    ///   - Generates random layouts with a seed
    ///   - Unlocks at level 10
    ///   - Lets players re-roll layouts before playing
    ///   - Seed-based replay: same seed = same game every time
    /// </summary>
    public class ClassicModeManager : MonoBehaviour
    {
        public static ClassicModeManager Instance { get; private set; }

        public static System.Action<string, int, int> OnPreviewUpdated;

        [Header("Unlock")]
        [SerializeField] private int unlockAtLevel = 10;

        [Header("Available Layouts")]
        [Tooltip("Add LevelDataSO assets here whose tilePositions will be used as Classic layouts.")]
        [SerializeField] private List<LevelDataSO> classicLayouts;

        // Current preview state (shown on Classic preview screen before playing)
        public int                CurrentSeed   { get; private set; }
        public List<TilePosition> CurrentLayout { get; private set; }
        public string             CurrentName   { get; private set; }

        private const string PREFS_BEST = "KhlaKhlok_ClassicBest";
        public int BestScore => PlayerPrefs.GetInt(PREFS_BEST, 0);

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        // ── Unlock check ───────────────────────────────────────────────
        public bool IsUnlocked =>
            LevelManager.Instance != null &&
            LevelManager.Instance.MaxUnlockedIndex >= unlockAtLevel - 1;

        // ── Randomise ──────────────────────────────────────────────────
        /// <summary>
        /// Generate a new random layout + seed.
        /// Call this when player taps Randomize button.
        /// </summary>
        public void Randomise()
        {
            if (classicLayouts == null || classicLayouts.Count == 0)
            {
                // Fallback: use built-in layouts
                var builtIn = new List<List<TilePosition>>
                {
                    LevelDataSO.PyramidLayout(),
                    LevelDataSO.DiamondLayout(),
                    LevelDataSO.TurtleLayout(),
                    LevelDataSO.CrossLayout(),
                    LevelDataSO.StaircaseLayout(),
                    LevelDataSO.BoatLayout(),
                    LevelDataSO.FlowerLayout(),
                };
                var names = new[]{"Pyramid","Diamond","Turtle","Cross","Staircase","Boat","Flower"};
                int pick = Random.Range(0, builtIn.Count);
                CurrentLayout = builtIn[pick];
                CurrentName   = names[pick];
            }
            else
            {
                int pick = Random.Range(0, classicLayouts.Count);
                CurrentLayout = classicLayouts[pick].tilePositions;
                CurrentName   = classicLayouts[pick].levelName;
            }

            CurrentSeed = Random.Range(1000, 99999);
            OnPreviewUpdated?.Invoke(CurrentName, CurrentLayout.Count, CurrentSeed);
        }

        /// <summary>
        /// Replay a specific seed — used for "Play Again with same seed".
        /// </summary>
        public void LoadSeed(int seed)
        {
            CurrentSeed = seed;
            BoardManager.Instance?.LoadClassic(CurrentLayout, seed);
        }

        /// <summary>
        /// Start playing the current previewed layout.
        /// </summary>
        public void PlayCurrent()
        {
            if (CurrentLayout == null || CurrentLayout.Count == 0)
                Randomise();

            BoardManager.Instance?.LoadClassic(CurrentLayout, CurrentSeed);
        }

        /// <summary>
        /// Save classic best score (e.g. fewest moves to clear).
        /// </summary>
        public void TrySetBest(int score)
        {
            if (score > BestScore)
            {
                PlayerPrefs.SetInt(PREFS_BEST, score);
                PlayerPrefs.Save();
            }
        }
    }
}
