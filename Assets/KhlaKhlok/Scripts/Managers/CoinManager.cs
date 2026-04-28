using UnityEngine;

namespace KhlaKhlok.Managers
{
    public class CoinManager : MonoBehaviour
    {
        public static CoinManager Instance { get; private set; }

        private const string KEY_COINS = "KhlaKhlok_Coins";
        private const string KEY_DAILY = "KhlaKhlok_LastDaily";
        private const int START_COINS = 100;
        private const int DAILY_REWARD = 30;

        public int Coins { get; private set; }
        public event System.Action<int> OnCoinsChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Coins = PlayerPrefs.GetInt(KEY_COINS, START_COINS);
        }

        public int Add(int amount)
        {
            Coins += amount;
            Save();
            OnCoinsChanged?.Invoke(Coins);
            return amount;
        }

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

        public bool TryClaimDaily()
        {
            string today = System.DateTime.UtcNow.ToString("yyyy-MM-dd");
            if (PlayerPrefs.GetString(KEY_DAILY, "") == today) return false;
            PlayerPrefs.SetString(KEY_DAILY, today);
            PlayerPrefs.Save();
            Add(DAILY_REWARD);
            return true;
        }

        private void Save()
        {
            PlayerPrefs.SetInt(KEY_COINS, Coins);
            PlayerPrefs.Save();
        }

        private void OnApplicationPause(bool p) { if (p) Save(); }
        private void OnApplicationQuit() { Save(); }

        [ContextMenu("Add 100 (debug)")] void D1() => Add(100);
        [ContextMenu("Reset (debug)")] void D2() { PlayerPrefs.DeleteKey(KEY_COINS); Coins = START_COINS; OnCoinsChanged?.Invoke(Coins); }
    }
}
