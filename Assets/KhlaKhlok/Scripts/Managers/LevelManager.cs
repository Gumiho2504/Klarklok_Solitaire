using System.Collections.Generic;
using UnityEngine;
using KhlaKhlok.Data;

namespace KhlaKhlok.Managers
{
    /// <summary>
    /// Tracks progression and provides Quick Play with the current level.
    /// </summary>
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance { get; private set; }

        private const string KEY_UNLOCKED = "KhlaKhlok_MaxUnlocked";
        private const string KEY_CURRENT = "KhlaKhlok_CurrentLevel";

        [Header("Levels")]
        [SerializeField] private List<LevelDataSO> allLevels;

        public int CurrentLevelIndex { get; private set; }
        public int MaxUnlockedIndex { get; private set; }
        public int TotalLevels => allLevels?.Count ?? 0;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            MaxUnlockedIndex = PlayerPrefs.GetInt(KEY_UNLOCKED, 0);
            CurrentLevelIndex = PlayerPrefs.GetInt(KEY_CURRENT, 0);
        }

        public LevelDataSO GetLevel(int index)
        {
            if (allLevels == null || index < 0 || index >= allLevels.Count) return null;
            return allLevels[index];
        }

        public LevelDataSO GetCurrentLevel() => GetLevel(CurrentLevelIndex);

        public bool IsUnlocked(int index) => index <= MaxUnlockedIndex;
        public bool HasNext => CurrentLevelIndex + 1 < TotalLevels;

        public void SetCurrentLevel(int index)
        {
            if (index < 0 || (allLevels != null && index >= allLevels.Count)) return;
            CurrentLevelIndex = index;
            PlayerPrefs.SetInt(KEY_CURRENT, CurrentLevelIndex);
            PlayerPrefs.Save();
        }

        public void CompleteCurrentLevel()
        {
            if (CurrentLevelIndex >= MaxUnlockedIndex)
            {
                MaxUnlockedIndex = CurrentLevelIndex + 1;
                PlayerPrefs.SetInt(KEY_UNLOCKED, MaxUnlockedIndex);
                PlayerPrefs.Save();
            }
        }

        public void GoToNext()
        {
            if (HasNext) SetCurrentLevel(CurrentLevelIndex + 1);
        }

        // Called by Quick Play button — just loads immediately
        public void StartQuickPlay()
        {
            GameManager.Instance?.LoadGameScene(GameMode.QuickPlay);
        }
    }
}
