using System.Collections.Generic;
using UnityEngine;

namespace KhlaKhlok.Managers
{
    /// <summary>
    /// Tracks level progression and unlock state.
    /// Levels unlock sequentially: complete level N → unlock level N+1.
    /// </summary>
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance { get; private set; }

        private const string PREFS_UNLOCKED = "KhlaKhlok_MaxUnlocked";

        [Header("Level Catalogue")]
        [SerializeField] private List<Data.LevelDataSO> allLevels;

        public int CurrentLevelIndex { get; private set; } = 0;
        public int MaxUnlockedIndex  { get; private set; } = 0;
        public int TotalLevels       => allLevels.Count;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            MaxUnlockedIndex = PlayerPrefs.GetInt(PREFS_UNLOCKED, 0);
        }

        // ── Public API ─────────────────────────────────────────────────────
        public Data.LevelDataSO GetLevel(int index)
        {
            if (index < 0 || index >= allLevels.Count)
            {
                Debug.LogError($"LevelManager: index {index} out of range");
                return null;
            }
            return allLevels[index];
        }

        public Data.LevelDataSO GetCurrentLevel() => GetLevel(CurrentLevelIndex);

        public bool IsUnlocked(int index) => index <= MaxUnlockedIndex;

        /// <summary>Call when the player completes the current level.</summary>
        public void CompleteCurrentLevel()
        {
            if (CurrentLevelIndex >= MaxUnlockedIndex)
            {
                MaxUnlockedIndex = CurrentLevelIndex + 1;
                PlayerPrefs.SetInt(PREFS_UNLOCKED, MaxUnlockedIndex);
                PlayerPrefs.Save();
            }
        }

        public void SetCurrentLevel(int index)
        {
            if (index < 0 || index >= allLevels.Count) return;
            CurrentLevelIndex = index;
        }

        public bool HasNextLevel() => CurrentLevelIndex + 1 < allLevels.Count;

        public void GoToNextLevel()
        {
            if (HasNextLevel()) CurrentLevelIndex++;
        }
    }
}
