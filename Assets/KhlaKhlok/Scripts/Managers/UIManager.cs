using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using KhlaKhlok.Data;
using KhlaKhlok.Core;

namespace KhlaKhlok.Managers
{
    /// <summary>
    /// Controls all UI panels across all three modes.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        // ── Top bar ────────────────────────────────────────────────────
        [Header("Top Bar")]
        [SerializeField] private Text coinText;
        [SerializeField] private Text levelText;
        [SerializeField] private Text tileCountText;
        [SerializeField] private Text modeBadgeText;
        [SerializeField] private Image modeBadgeBg;
        [SerializeField] private Color normalModeColor = new Color(0.11f, 0.23f, 0.11f);
        [SerializeField] private Color quickPlayColor = new Color(0.24f, 0.17f, 0f);
        [SerializeField] private Color classicModeColor = new Color(0.10f, 0.04f, 0.22f);

        // ── Bottom bar ─────────────────────────────────────────────────
        [Header("Bottom Bar")]
        [SerializeField] private Button hintButton;
        [SerializeField] private Button shuffleButton;
        [SerializeField] private Button undoButton;
        [SerializeField] private Text undoCountText;

        // ── Message ────────────────────────────────────────────────────
        [Header("Message")]
        [SerializeField] private Text messageText;
        [SerializeField] private float messageDuration = 2.5f;

        // ── Combo ──────────────────────────────────────────────────────
        [Header("Combo")]
        [SerializeField] private GameObject comboPanel;
        [SerializeField] private Text comboText;

        // ── Win panel ──────────────────────────────────────────────────
        [Header("Win Panel")]
        [SerializeField] private GameObject winPanel;
        [SerializeField] private Text winTitleText;
        [SerializeField] private Text winCoinsText;
        [SerializeField] private Button winNextButton;
        [SerializeField] private Button winRetryButton;

        // ── Lose panel ─────────────────────────────────────────────────
        [Header("Lose Panel")]
        [SerializeField] private GameObject losePanel;
        [SerializeField] private Text loseTitleText;
        [SerializeField] private Button loseRetryButton;
        [SerializeField] private Button loseContinueButton;
        [SerializeField] private int continueCost = 20;

        // ── Classic win panel ──────────────────────────────────────────
        [Header("Classic Win Panel")]
        [SerializeField] private GameObject classicWinPanel;
        [SerializeField] private Text classicSeedText;
        [SerializeField] private Button classicReplayButton;   // replay same seed
        [SerializeField] private Button classicNewButton;      // new random layout
        [SerializeField] private Button classicMenuButton;

        // ── Classic preview panel (before playing) ─────────────────────
        [Header("Classic Preview Panel")]
        [SerializeField] private GameObject classicPreviewPanel;
        [SerializeField] private Text previewLayoutName;
        [SerializeField] private Text previewTileCount;
        [SerializeField] private Text previewSeedText;
        [SerializeField] private Button previewRandomizeButton;
        [SerializeField] private Button previewPlayButton;
        [SerializeField] private Button previewBackButton;

        // ── Classic Score Display ─────────────────────────────────────────
        [Header("Classic Score Display")]
        [SerializeField] private GameObject classicScorePanel;
        [SerializeField] private Text classicBaseScoreText;
        [SerializeField] private Text classicCurrentScoreText;

        // ── Daily reward ───────────────────────────────────────────────
        [Header("Daily Reward")]
        [SerializeField] private GameObject dailyPanel;
        [SerializeField] private Text dailyAmountText;
        [SerializeField] private Button dailyClaimButton;

        private Coroutine msgCoroutine;
        private Coroutine comboCoroutine;

        // ── Lifecycle ──────────────────────────────────────────────────
        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void Start()
        {
            // Bottom bar
            hintButton?.onClick.AddListener(BoardManager.Instance.UseHint);
            shuffleButton?.onClick.AddListener(BoardManager.Instance.UseShuffle);
            undoButton?.onClick.AddListener(BoardManager.Instance.UseUndo);

            // Win panel
            winNextButton?.onClick.AddListener(OnWinNext);
            winRetryButton?.onClick.AddListener(OnRetry);

            // Lose panel
            loseRetryButton?.onClick.AddListener(OnRetry);
            loseContinueButton?.onClick.AddListener(OnContinue);

            // Classic win
            classicReplayButton?.onClick.AddListener(OnClassicReplay);
            classicNewButton?.onClick.AddListener(OnClassicNew);
            classicMenuButton?.onClick.AddListener(() => GameManager.Instance?.LoadMainMenu());

            // Classic preview
            previewRandomizeButton?.onClick.AddListener(() => ClassicModeManager.Instance?.Randomise());
            previewPlayButton?.onClick.AddListener(() => { HideClassicPreview(); ClassicModeManager.Instance?.PlayCurrent(); });
            previewBackButton?.onClick.AddListener(HideClassicPreview);

            // Daily
            dailyClaimButton?.onClick.AddListener(() => dailyPanel?.SetActive(false));

            // Subscribe
            CoinManager.Instance.OnCoinsChanged += UpdateCoins;
            UpdateCoins(CoinManager.Instance.Coins);

            // Daily reward
            if (CoinManager.Instance.TryClaimDaily())
            {
                dailyPanel?.SetActive(true);
                dailyAmountText.text = $"+30 Coins";
            }
        }

        private void OnDestroy()
        {
            if (CoinManager.Instance != null)
                CoinManager.Instance.OnCoinsChanged -= UpdateCoins;
        }

        // ── Called by BoardManager ─────────────────────────────────────

        public void OnLevelLoaded(LevelDataSO level, GameMode mode)
        {
            HideAllPanels();
            levelText.text = $"Level {level.levelNumber}";
            SetModeBadge(mode);
            ShowMessage("Select two matching tiles");
        }

        public void OnClassicLoaded(int seed)
        {
            HideAllPanels();
            levelText.text = $"Seed #{seed}";
            SetModeBadge(GameMode.Classic);
            ShowMessage("🎲 Classic mode — random layout!");
            
            if (ClassicModeManager.Instance != null)
            {
                int bestScore = ClassicModeManager.Instance.BestScore;
                if (classicBaseScoreText != null)
                    classicBaseScoreText.text = $"Best: {bestScore}";
                if (classicCurrentScoreText != null)
                    classicCurrentScoreText.text = "Score: 0";
                if (classicScorePanel != null)
                    classicScorePanel.SetActive(true);
            }
        }
        
        public void UpdateClassicScore(int currentScore)
        {
            if (classicCurrentScoreText != null)
                classicCurrentScoreText.text = $"Score: {currentScore}";
        }
        
        public void HideClassicScore()
        {
            if (classicScorePanel != null)
                classicScorePanel.SetActive(false);
        }

        public void OnMatch(int combo, int coins)
        {
            UpdateCoins(CoinManager.Instance.Coins);
            if (combo >= 2) ShowCombo(combo, coins);
        }

        public void OnUndoChanged(int current, int max)
        {
            undoCountText.text = $"{max - current}";
        }

        public void UpdateTileCount(int count)
        {
            tileCountText.text = $"Tiles: {count}";
        }

        public void ShowWinScreen(int bonusCoins)
        {
            winPanel?.SetActive(true);
            winTitleText.text = "អ្នកឈ្នះ!";
            winCoinsText.text = $"+{bonusCoins} កាក់";
        }

        public void ShowClassicWin()
        {
            classicWinPanel?.SetActive(true);
            classicSeedText.text = $"Seed: #{ClassicModeManager.Instance?.CurrentSeed}";
        }

        public void ShowLoseScreen()
        {
            losePanel?.SetActive(true);
            loseTitleText.text = "lose!";
        }

        public void ShowMessage(string msg)
        {
            if (msgCoroutine != null) StopCoroutine(msgCoroutine);
            messageText.text = msg;
            msgCoroutine = StartCoroutine(ClearMessage(messageDuration));
        }

        // Classic preview update (called by ClassicModeManager after Randomise)
        public void OnClassicPreviewUpdated(string layoutName, int tileCount, int seed)
        {
            previewLayoutName.text = layoutName;
            previewTileCount.text = $"{tileCount} tiles";
            previewSeedText.text = $"Seed #{seed}";
        }

        // ── Classic preview panel (shown before entering Classic game) ─
        public void ShowClassicPreview()
        {
            classicPreviewPanel?.SetActive(true);
            ClassicModeManager.Instance?.Randomise();
        }

        public void HideClassicPreview()
        {
            classicPreviewPanel?.SetActive(false);
        }

        // ── Button handlers ────────────────────────────────────────────
        private void OnWinNext()
        {
            winPanel?.SetActive(false);
            LevelManager.Instance?.GoToNext();
            var next = LevelManager.Instance?.GetCurrentLevel();
            if (next != null) BoardManager.Instance?.LoadLevel(next);
            AdManager.Instance?.TryShowInterstitial();
        }

        private void OnRetry()
        {
            winPanel?.SetActive(false);
            losePanel?.SetActive(false);
            var bm = BoardManager.Instance;
            if (bm == null) return;
            switch (GameManager.Instance.ActiveMode)
            {
                case GameMode.Normal:
                case GameMode.QuickPlay:
                    bm.LoadLevel(LevelManager.Instance.GetCurrentLevel()); break;
                case GameMode.Classic:
                    if (ClassicModeManager.Instance != null)
                        bm.LoadClassic(ClassicModeManager.Instance.CurrentLayout,
                                    ClassicModeManager.Instance.CurrentSeed);
                    break;
            }
        }

        private void OnContinue()
        {
            if (!CoinManager.Instance.TrySpend(continueCost)) return;
            losePanel?.SetActive(false);
            BoardManager.Instance?.UseShuffle();
        }

        private void OnClassicReplay()
        {
            classicWinPanel?.SetActive(false);
            ClassicModeManager.Instance?.LoadSeed(ClassicModeManager.Instance.CurrentSeed);
        }

        private void OnClassicNew()
        {
            classicWinPanel?.SetActive(false);
            ClassicModeManager.Instance?.Randomise();
            ClassicModeManager.Instance?.PlayCurrent();
        }

        // ── Helpers ────────────────────────────────────────────────────
        private void SetModeBadge(GameMode mode)
        {
            if (modeBadgeBg != null)
                modeBadgeBg.color = mode switch
                {
                    GameMode.QuickPlay => quickPlayColor,
                    GameMode.Classic => classicModeColor,
                    _ => normalModeColor
                };
            if (modeBadgeText != null)
                modeBadgeText.text = mode switch
                {
                    GameMode.QuickPlay => "⚡ QUICK PLAY",
                    GameMode.Classic => "🎲 CLASSIC",
                    _ => "NORMAL"
                };
        }

        private void UpdateCoins(int coins) => coinText.text = coins.ToString();

        private void HideAllPanels()
        {
            winPanel?.SetActive(false);
            losePanel?.SetActive(false);
            classicWinPanel?.SetActive(false);
            comboPanel?.SetActive(false);
        }

        private void ShowCombo(int combo, int coins)
        {
            if (comboCoroutine != null) StopCoroutine(comboCoroutine);
            comboPanel?.SetActive(true);
            comboText.text = combo >= 3 ? $"Combo x{combo}! +{coins}" : $"+{coins} coins";
            comboCoroutine = StartCoroutine(HideCombo(1.5f));
        }

        private IEnumerator ClearMessage(float delay)
        {
            yield return new WaitForSeconds(delay);
            messageText.text = "";
        }

        private IEnumerator HideCombo(float delay)
        {
            yield return new WaitForSeconds(delay);
            comboPanel?.SetActive(false);
        }
    }
}
