using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using KhlaKhlok.Data;

namespace KhlaKhlok.Managers
{
    /// <summary>
    /// Controls all UI: top bar, bottom bar, win/lose panels, messages.
    /// Attach to a persistent UIManager GameObject in the Game scene.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        // ── Top bar ────────────────────────────────────────────────────────
        [Header("Top Bar")]
        [SerializeField] private TextMeshProUGUI coinText;
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private TextMeshProUGUI tilesRemainingText;

        // ── Bottom bar ─────────────────────────────────────────────────────
        [Header("Bottom Bar")]
        [SerializeField] private Button hintButton;
        [SerializeField] private Button shuffleButton;
        [SerializeField] private Button undoButton;
        [SerializeField] private TextMeshProUGUI undoCountText;

        // ── Message bar ────────────────────────────────────────────────────
        [Header("Message")]
        [SerializeField] private TextMeshProUGUI messageText;
        [SerializeField] private float           messageDuration = 2f;

        // ── Combo display ──────────────────────────────────────────────────
        [Header("Combo")]
        [SerializeField] private GameObject       comboPanel;
        [SerializeField] private TextMeshProUGUI  comboText;
        [SerializeField] private Animator         comboAnimator;

        // ── Win screen ─────────────────────────────────────────────────────
        [Header("Win Screen")]
        [SerializeField] private GameObject      winPanel;
        [SerializeField] private TextMeshProUGUI winTitle;        // "អ្នកឈ្នះ!"
        [SerializeField] private TextMeshProUGUI winCoinsText;
        [SerializeField] private Button          winNextButton;
        [SerializeField] private Button          winRetryButton;

        // ── Lose screen ────────────────────────────────────────────────────
        [Header("Lose Screen")]
        [SerializeField] private GameObject      losePanel;
        [SerializeField] private TextMeshProUGUI loseTitle;       // "ចាញ់ហើយ"
        [SerializeField] private Button          loseRetryButton;
        [SerializeField] private Button          loseContinueButton; // spend coins to continue

        [Header("Continue Cost")]
        [SerializeField] private int continueCost = 20;

        // ── Daily reward ───────────────────────────────────────────────────
        [Header("Daily Reward")]
        [SerializeField] private GameObject      dailyPanel;
        [SerializeField] private TextMeshProUGUI dailyAmountText;
        [SerializeField] private Button          dailyClaimButton;

        // ── Internals ──────────────────────────────────────────────────────
        private Coroutine messageCoroutine;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void Start()
        {
            // Wire buttons
            hintButton?.onClick.AddListener(Core.BoardManager.Instance.UseHint);
            shuffleButton?.onClick.AddListener(Core.BoardManager.Instance.UseShuffle);
            undoButton?.onClick.AddListener(Core.BoardManager.Instance.UseUndo);

            winNextButton?.onClick.AddListener(OnWinNext);
            winRetryButton?.onClick.AddListener(OnRetry);
            loseRetryButton?.onClick.AddListener(OnRetry);
            loseContinueButton?.onClick.AddListener(OnContinue);
            dailyClaimButton?.onClick.AddListener(OnDailyClaim);

            // Subscribe to coin changes
            CoinManager.Instance.OnCoinsChanged += UpdateCoinDisplay;
            UpdateCoinDisplay(CoinManager.Instance.Coins);

            // Daily reward check
            if (CoinManager.Instance.TryClaimDailyReward())
                ShowDailyReward();
        }

        private void OnDestroy()
        {
            if (CoinManager.Instance != null)
                CoinManager.Instance.OnCoinsChanged -= UpdateCoinDisplay;
        }

        // ── Called by BoardManager ─────────────────────────────────────────
        public void OnLevelLoaded(LevelDataSO level)
        {
            winPanel?.SetActive(false);
            losePanel?.SetActive(false);

            levelText?.SetText($"Level {level.levelNumber}");
            ShowMessage("Select two matching tiles");
        }

        public void OnMatch(int combo, int coinsEarned)
        {
            UpdateCoinDisplay(CoinManager.Instance.Coins);

            if (combo >= 2)
            {
                comboPanel?.SetActive(true);
                comboText?.SetText(combo >= 3
                    ? $"Combo x{combo}!  +{coinsEarned}"
                    : $"+{coinsEarned} coins");
                comboAnimator?.SetTrigger("Show");
                StartCoroutine(HideComboAfterDelay(1.5f));
            }
        }

        public void OnUndoCountChanged(int current, int max)
        {
            undoCountText?.SetText($"{max - current}");
        }

        public void ShowWinScreen(int bonusCoins)
        {
            winPanel?.SetActive(true);
            winTitle?.SetText("You Win!");
            winCoinsText?.SetText($"+{bonusCoins} coins");
            LevelManager.Instance?.CompleteCurrentLevel();
        }

        public void ShowLoseScreen()
        {
            losePanel?.SetActive(true);
            loseTitle?.SetText("You Lose");
        }

        public void ShowMessage(string msg)
        {
            if (messageCoroutine != null) StopCoroutine(messageCoroutine);
            messageText?.SetText(msg);
            messageCoroutine = StartCoroutine(ClearMessageAfter(messageDuration));
        }

        public void UpdateTileCount(int count)
        {
            tilesRemainingText?.SetText($"Tiles: {count}");
        }

        // ── Button handlers ────────────────────────────────────────────────
        private void OnWinNext()
        {
            winPanel?.SetActive(false);
            LevelManager.Instance?.GoToNextLevel();
            var nextLevel = LevelManager.Instance?.GetCurrentLevel();
            if (nextLevel != null)
                Core.BoardManager.Instance.LoadLevel(nextLevel);
        }

        private void OnRetry()
        {
            winPanel?.SetActive(false);
            losePanel?.SetActive(false);
            Core.BoardManager.Instance.LoadLevel(
                LevelManager.Instance.GetCurrentLevel());
        }

        private void OnContinue()
        {
            if (!CoinManager.Instance.TrySpend(continueCost)) return;
            losePanel?.SetActive(false);
            Core.BoardManager.Instance.UseShuffle();
        }

        private void OnDailyClaim()
        {
            dailyPanel?.SetActive(false);
        }

        private void ShowDailyReward()
        {
            dailyPanel?.SetActive(true);
            dailyAmountText?.SetText("+30 កាក់");
        }

        // ── Helpers ────────────────────────────────────────────────────────
        private void UpdateCoinDisplay(int coins)
        {
            coinText?.SetText(coins.ToString());
        }

        private IEnumerator ClearMessageAfter(float delay)
        {
            yield return new WaitForSeconds(delay);
            messageText?.SetText("");
        }

        private IEnumerator HideComboAfterDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            comboPanel?.SetActive(false);
        }
    }
}
