using UnityEngine;

namespace KhlaKhlok.Managers
{
    /// <summary>
    /// Manages the player's coin balance.
    /// Persists via PlayerPrefs.
    /// Singleton — placed on a persistent GameObject.
    /// </summary>
    public class CoinManager : MonoBehaviour
    {
        public static CoinManager Instance { get; private set; }

        private const string PREFS_KEY = "KhlaKhlok_Coins";
        private const int    START_COINS = 100;

        public int Coins { get; private set; }

        // ── Events ─────────────────────────────────────────────────────────
        public event System.Action<int> OnCoinsChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Load();
        }

        // ── Public API ─────────────────────────────────────────────────────
        /// <summary>Adds coins and fires the changed event. Returns amount added.</summary>
        public int Add(int amount)
        {
            Coins += amount;
            Save();
            OnCoinsChanged?.Invoke(Coins);
            return amount;
        }

        /// <summary>
        /// Attempts to spend <paramref name="amount"/> coins.
        /// Returns false (and shows a message) if insufficient funds.
        /// </summary>
        public bool TrySpend(int amount)
        {
            if (Coins < amount)
            {
                UIManager.Instance?.ShowMessage("Not enough coins!");
                return false;
            }
            Coins -= amount;
            Save();
            OnCoinsChanged?.Invoke(Coins);
            return true;
        }

        // ── Daily reward ───────────────────────────────────────────────────
        private const string PREFS_LAST_DAILY = "KhlaKhlok_LastDaily";
        private const int    DAILY_AMOUNT     = 30;

        /// <summary>Call on app launch. Grants daily coins once per calendar day.</summary>
        public bool TryClaimDailyReward()
        {
            string today    = System.DateTime.UtcNow.ToString("yyyy-MM-dd");
            string lastDate = PlayerPrefs.GetString(PREFS_LAST_DAILY, "");

            if (lastDate == today) return false;

            PlayerPrefs.SetString(PREFS_LAST_DAILY, today);
            PlayerPrefs.Save();
            Add(DAILY_AMOUNT);
            return true;
        }

        // ── Persistence ────────────────────────────────────────────────────
        private void Save()
        {
            PlayerPrefs.SetInt(PREFS_KEY, Coins);
            PlayerPrefs.Save();
        }

        private void Load()
        {
            Coins = PlayerPrefs.GetInt(PREFS_KEY, START_COINS);
        }

        // ── Debug ──────────────────────────────────────────────────────────
        [ContextMenu("Add 100 coins (debug)")]
        private void Debug_Add100() => Add(100);

        [ContextMenu("Reset coins (debug)")]
        private void Debug_Reset()
        {
            PlayerPrefs.DeleteKey(PREFS_KEY);
            Load();
            OnCoinsChanged?.Invoke(Coins);
        }
    }
}
