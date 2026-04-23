using UnityEngine;
using System;

namespace KhlaKhlok.Managers
{
    /// <summary>
    /// AdMob integration layer.
    ///
    /// SETUP:
    ///   1. Import Google Mobile Ads SDK from the Unity Package Manager.
    ///   2. Replace the placeholder app ID and ad unit IDs below with
    ///      your real AdMob IDs from the AdMob dashboard.
    ///   3. Uncomment the using / namespace lines and the actual SDK calls.
    ///
    /// The rest of the game only calls the public methods here — it never
    /// touches the SDK directly, so swapping ad providers is easy.
    /// </summary>
    public class AdManager : MonoBehaviour
    {
        public static AdManager Instance { get; private set; }

        // ── Replace these with your real AdMob IDs ─────────────────────────
#if UNITY_ANDROID
        private const string APP_ID            = "ca-app-pub-XXXXXXXXXXXXXXXX~XXXXXXXXXX";
        private const string REWARDED_ID       = "ca-app-pub-XXXXXXXXXXXXXXXX/XXXXXXXXXX";
        private const string INTERSTITIAL_ID   = "ca-app-pub-XXXXXXXXXXXXXXXX/XXXXXXXXXX";
#elif UNITY_IOS
        private const string APP_ID            = "ca-app-pub-XXXXXXXXXXXXXXXX~XXXXXXXXXX";
        private const string REWARDED_ID       = "ca-app-pub-XXXXXXXXXXXXXXXX/XXXXXXXXXX";
        private const string INTERSTITIAL_ID   = "ca-app-pub-XXXXXXXXXXXXXXXX/XXXXXXXXXX";
#else
        private const string APP_ID            = "unexpected_platform";
        private const string REWARDED_ID       = "unexpected_platform";
        private const string INTERSTITIAL_ID   = "unexpected_platform";
#endif

        // ── Reward definitions ─────────────────────────────────────────────
        private const int REWARD_COINS = 30;
        private const int REWARD_HINT  = 1;  // free hint granted as coin equivalent

        private bool rewardedLoaded     = false;
        private bool interstitialLoaded = false;

        private Action onRewardEarned;

        // ── Lifecycle ──────────────────────────────────────────────────────
        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            InitializeSDK();
        }

        // ── SDK init ───────────────────────────────────────────────────────
        private void InitializeSDK()
        {
            // TODO: uncomment after importing Google Mobile Ads SDK
            // MobileAds.Initialize(initStatus =>
            // {
            //     Debug.Log("AdMob initialized");
            //     LoadRewarded();
            //     LoadInterstitial();
            // });

            Debug.Log("[AdManager] SDK stub — import Google Mobile Ads to activate.");
        }

        // ── Rewarded ads ───────────────────────────────────────────────────
        public void ShowRewardedForCoins(Action onSuccess = null)
        {
            onRewardEarned = () =>
            {
                CoinManager.Instance?.Add(REWARD_COINS);
                UIManager.Instance?.ShowMessage($"You earned {REWARD_COINS} coins!");
                onSuccess?.Invoke();
            };
            ShowRewarded();
        }

        public void ShowRewardedForHint(Action onSuccess = null)
        {
            onRewardEarned = () =>
            {
                Core.BoardManager.Instance?.UseHint();
                onSuccess?.Invoke();
            };
            ShowRewarded();
        }

        private void ShowRewarded()
        {
            if (!rewardedLoaded)
            {
                Debug.Log("[AdManager] Rewarded not loaded yet — simulating reward in editor.");
#if UNITY_EDITOR
                onRewardEarned?.Invoke();
#else
                UIManager.Instance?.ShowMessage("Ad not ready, try again.");
#endif
                return;
            }

            // TODO: rewardedAd.Show(reward => { onRewardEarned?.Invoke(); LoadRewarded(); });
        }

        private void LoadRewarded()
        {
            // TODO:
            // var request = new AdRequest();
            // RewardedAd.Load(REWARDED_ID, request, (ad, error) =>
            // {
            //     if (error != null) { Debug.LogError(error); return; }
            //     rewardedAd = ad;
            //     rewardedLoaded = true;
            // });
        }

        // ── Interstitial ads ───────────────────────────────────────────────
        /// <summary>
        /// Call after a level ends (win or lose).
        /// Automatically throttles: won't show more often than every N levels.
        /// </summary>
        public void TryShowInterstitial()
        {
            if (!ShouldShowInterstitial()) return;

            if (!interstitialLoaded)
            {
                Debug.Log("[AdManager] Interstitial not loaded.");
                return;
            }

            // TODO: interstitialAd.Show(); LoadInterstitial();
        }

        private int levelsSinceLastAd = 0;
        private const int AD_FREQUENCY = 3; // show every 3 levels

        private bool ShouldShowInterstitial()
        {
            levelsSinceLastAd++;
            if (levelsSinceLastAd < AD_FREQUENCY) return false;
            levelsSinceLastAd = 0;
            return true;
        }

        private void LoadInterstitial()
        {
            // TODO:
            // var request = new AdRequest();
            // InterstitialAd.Load(INTERSTITIAL_ID, request, (ad, error) =>
            // {
            //     if (error != null) { Debug.LogError(error); return; }
            //     interstitialAd = ad;
            //     interstitialLoaded = true;
            // });
        }
    }
}
