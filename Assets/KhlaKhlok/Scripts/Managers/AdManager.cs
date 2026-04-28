using UnityEngine;
using System;

namespace KhlaKhlok.Managers
{
    /// <summary>
    /// AdMob integration stub.
    /// Replace XXXXXXXX IDs and uncomment SDK calls after importing
    /// Google Mobile Ads SDK via Package Manager.
    /// </summary>
    public class AdManager : MonoBehaviour
    {
        public static AdManager Instance { get; private set; }

#if UNITY_ANDROID
        private const string APP_ID          = "ca-app-pub-XXXXXXXXXXXXXXXX~XXXXXXXXXX";
        private const string REWARDED_ID     = "ca-app-pub-XXXXXXXXXXXXXXXX/XXXXXXXXXX";
        private const string INTERSTITIAL_ID = "ca-app-pub-XXXXXXXXXXXXXXXX/XXXXXXXXXX";
#elif UNITY_IOS
        private const string APP_ID          = "ca-app-pub-XXXXXXXXXXXXXXXX~XXXXXXXXXX";
        private const string REWARDED_ID     = "ca-app-pub-XXXXXXXXXXXXXXXX/XXXXXXXXXX";
        private const string INTERSTITIAL_ID = "ca-app-pub-XXXXXXXXXXXXXXXX/XXXXXXXXXX";
#else
      //  private const string APP_ID = REWARDED_ID = INTERSTITIAL_ID = "test";
#endif

        private const int REWARD_COINS = 30;
        private const int AD_FREQUENCY = 3;   // show interstitial every N levels
        private int levelsSinceAd = 0;
        private Action pendingReward;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start() => InitSDK();

        private void InitSDK()
        {
            // TODO: uncomment after SDK import
            // MobileAds.Initialize(_ => { LoadRewarded(); LoadInterstitial(); });
            Debug.Log("[AdManager] Stub active. Import Google Mobile Ads SDK to activate.");
        }

        // ── Rewarded ───────────────────────────────────────────────────
        public void ShowRewardedForCoins(Action onSuccess = null)
        {
            pendingReward = () =>
            {
                CoinManager.Instance?.Add(REWARD_COINS);
                UIManager.Instance?.ShowMessage($"+{REWARD_COINS} coins from ad!");
                onSuccess?.Invoke();
            };
            ShowRewarded();
        }

        public void ShowRewardedForHint(Action onSuccess = null)
        {
            pendingReward = () =>
            {
                Core.BoardManager.Instance?.UseHint();
                onSuccess?.Invoke();
            };
            ShowRewarded();
        }

        private void ShowRewarded()
        {
#if UNITY_EDITOR
            Debug.Log("[AdManager] Simulating rewarded ad in editor.");
            pendingReward?.Invoke();
#else
            // TODO: rewardedAd.Show(reward => { pendingReward?.Invoke(); LoadRewarded(); });
            UIManager.Instance?.ShowMessage("Ad not ready.");
#endif
        }

        // ── Interstitial ───────────────────────────────────────────────
        public void TryShowInterstitial()
        {
            levelsSinceAd++;
            if (levelsSinceAd < AD_FREQUENCY) return;
            levelsSinceAd = 0;
            // TODO: interstitialAd.Show(); LoadInterstitial();
            Debug.Log("[AdManager] Would show interstitial here.");
        }

        private void LoadRewarded()
        {
            // TODO: RewardedAd.Load(REWARDED_ID, new AdRequest(), (ad, err) => { ... });
        }

        private void LoadInterstitial()
        {
            // TODO: InterstitialAd.Load(INTERSTITIAL_ID, new AdRequest(), (ad, err) => { ... });
        }
    }
}
