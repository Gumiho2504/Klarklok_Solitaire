using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using KhlaKhlok.Data;
using KhlaKhlok.Managers;

namespace KhlaKhlok.Core
{
    /// <summary>
    /// Central game controller.
    /// Handles all three modes: Normal, QuickPlay, Classic.
    /// Singleton — lives in the Game scene.
    /// </summary>
    public class BoardManager : MonoBehaviour
    {
        public static BoardManager Instance { get; private set; }

        // ── Inspector ──────────────────────────────────────────────────
        [Header("Prefab & Visuals")]
        [SerializeField] private GameObject tilePrefab;
        [SerializeField] private RectTransform boardRoot;
        [SerializeField] private TileVisualsSO tileVisuals;

        [Header("Board Spacing")]
        [SerializeField] private float tileWidth = 60f;
        [SerializeField] private float tileHeight = 75f;
        [SerializeField] private float layerOffset = 4f;

        [Header("Power-up Costs")]
        [SerializeField] private int hintCost = 10;
        [SerializeField] private int shuffleCost = 15;
        [SerializeField] private int undoCost = 5;
        [SerializeField] private int maxUndos = 5;

        [Header("Combo")]
        [SerializeField] private int comboBaseReward = 10;
        [SerializeField] private int comboBonusAt = 3;
        [SerializeField] private int comboBonus = 5;

        // ── Runtime state ──────────────────────────────────────────────
        private List<Tile> allTiles = new();
        private Tile selected;
        private Stack<(Tile a, Tile b)> undoStack = new();
        private List<Tile> hintTiles = new();
        private int combo;
        private bool isAnimating;
        private int classicScore;

        public GameMode CurrentMode { get; private set; } = GameMode.Normal;
        public int ClassicSeed { get; private set; }
        private List<TilePosition> classicLayout;

        // ── Lifecycle ──────────────────────────────────────────────────
        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        // ══════════════════════════════════════════════════════════════
        // PUBLIC LOAD METHODS
        // ══════════════════════════════════════════════════════════════

        /// <summary>Normal mode — load a designed level.</summary>
        public void LoadLevel(LevelDataSO level)
        {
            CurrentMode = GameMode.Normal;
            ClearBoard();
            SpawnTiles(level.tilePositions, false);
            RefreshFreeStates();
            UIManager.Instance?.OnLevelLoaded(level, GameMode.Normal);
        }

        /// <summary>Quick Play — load current level directly, skip level select.</summary>
        public void LoadQuickPlay()
        {
            CurrentMode = GameMode.QuickPlay;
            var level = LevelManager.Instance?.GetCurrentLevel();
            if (level == null) { Debug.LogError("[BoardManager] No current level for Quick Play"); return; }
            ClearBoard();
            SpawnTiles(level.tilePositions, false);
            RefreshFreeStates();
            UIManager.Instance?.OnLevelLoaded(level, GameMode.QuickPlay);
        }

        /// <summary>Classic mode — random layout with a given seed.</summary>
        public void LoadClassic(List<TilePosition> layout, int seed)
        {
            CurrentMode = GameMode.Classic;
            ClassicSeed = seed;
            classicLayout = layout;
            classicScore = 0;
            ClearBoard();
            SpawnTilesSeeded(layout, seed);
            RefreshFreeStates();
            UIManager.Instance?.OnClassicLoaded(seed);
        }

        // ══════════════════════════════════════════════════════════════
        // TILE INTERACTION
        // ══════════════════════════════════════════════════════════════

        public void OnTileClicked(Tile clicked)
        {
            if (isAnimating) return;
            ClearHint();

            if (selected == clicked)
            {
                selected.SetState(TileState.Free);
                selected = null;
                return;
            }

            if (selected == null)
            {
                selected = clicked;
                clicked.SetState(TileState.Selected);
                clicked.PlaySelectAnimation();
                return;
            }

            if (selected.Symbol == clicked.Symbol)
                StartCoroutine(ProcessMatch(selected, clicked));
            else
            {
                selected.SetState(TileState.Free);
                selected = clicked;
                clicked.SetState(TileState.Selected);
                clicked.PlaySelectAnimation();
                combo = 0;
            }
        }

        // ══════════════════════════════════════════════════════════════
        // POWER-UPS
        // ══════════════════════════════════════════════════════════════

        public void UseHint()
        {
            if (!CoinManager.Instance.TrySpend(hintCost)) return;
            ClearHint();
            var (a, b) = FreeTileDetector.FindMatchingPair(allTiles);
            if (a == null) { UIManager.Instance?.ShowMessage("No matches available!"); return; }
            hintTiles.Add(a); hintTiles.Add(b);
            a.PlayHintAnimation(); b.PlayHintAnimation();
            UIManager.Instance?.ShowMessage("Hint: matching pair highlighted");
        }

        public void UseShuffle()
        {
            if (!CoinManager.Instance.TrySpend(shuffleCost)) return;
            ClearHint();
            selected?.SetState(TileState.Free);
            selected = null; combo = 0;

            SymbolAssigner.ReshuffleBuffer.Clear();
            SymbolAssigner.ReshuffleRemaining(allTiles);
            foreach (var (tile, sym) in SymbolAssigner.ReshuffleBuffer)
                tile.SetSymbol(sym);
            SymbolAssigner.ReshuffleBuffer.Clear();

            RefreshFreeStates();
            UIManager.Instance?.ShowMessage("Tiles shuffled!");
            AudioManager.Instance?.PlayShuffle();
        }

        public void UseUndo()
        {
            if (undoStack.Count == 0) { UIManager.Instance?.ShowMessage("Nothing to undo"); return; }
            if (!CoinManager.Instance.TrySpend(undoCost)) return;

            var (a, b) = undoStack.Pop();
            RestoreTile(a); RestoreTile(b);
            selected = null; combo = Mathf.Max(0, combo - 1);
            RefreshFreeStates();
            UIManager.Instance?.OnUndoChanged(undoStack.Count, maxUndos);
        }

        // ══════════════════════════════════════════════════════════════
        // PRIVATE LOGIC
        // ══════════════════════════════════════════════════════════════

        private IEnumerator ProcessMatch(Tile a, Tile b)
        {
            isAnimating = true;
            selected = null;

            if (undoStack.Count >= maxUndos) undoStack.Clear();
            undoStack.Push((a, b));

            combo++;
            int reward = comboBaseReward + (combo >= comboBonusAt ? comboBonus : 0);
            CoinManager.Instance.Add(reward);
            UIManager.Instance?.OnMatch(combo, reward);

            if (CurrentMode == GameMode.Classic)
            {
                classicScore += combo;
                UIManager.Instance?.UpdateClassicScore(classicScore);
            }

            AudioManager.Instance?.PlayMatch();

            bool aDone = false, bDone = false;
            a.PlayMatchAnimation(() => { a.SetState(TileState.Removed); aDone = true; });
            b.PlayMatchAnimation(() => { b.SetState(TileState.Removed); bDone = true; });

            yield return new WaitUntil(() => aDone && bDone);

            RefreshFreeStates();
            CheckWinLose();
            isAnimating = false;
        }

        private void CheckWinLose()
        {
            int remaining = allTiles.FindAll(t => t.State != TileState.Removed).Count;

            if (remaining == 0)
            {
                int bonus = CoinManager.Instance.Add(GetCompleteReward());
                if (CurrentMode == GameMode.Classic)
                {
                    ClassicModeManager.Instance?.TrySetBest(classicScore);
                    UIManager.Instance?.ShowClassicWin();
                }
                else
                {
                    LevelManager.Instance?.CompleteCurrentLevel();
                    UIManager.Instance?.ShowWinScreen(GetCompleteReward());
                    AdManager.Instance?.TryShowInterstitial();
                }
                return;
            }

            if (!FreeTileDetector.HasAnyMatch(allTiles))
                UIManager.Instance?.ShowLoseScreen();
        }

        private int GetCompleteReward()
        {
            if (CurrentMode == GameMode.Classic) return 30;
            return LevelManager.Instance?.GetCurrentLevel()?.coinsOnComplete ?? 50;
        }

        private void RefreshFreeStates()
        {
            var occupied = FreeTileDetector.BuildOccupied(allTiles);
            foreach (var t in allTiles)
            {
                if (t.State == TileState.Removed) continue;
                if (t.State == TileState.Selected) continue;
                bool free = FreeTileDetector.IsFree(t.GridPosition, occupied);
                t.SetState(free ? TileState.Free : TileState.Blocked);
            }
            UIManager.Instance?.UpdateTileCount(
                allTiles.FindAll(t => t.State != TileState.Removed).Count);
        }

        private void SpawnTiles(List<TilePosition> positions, bool classicMode)
        {
            var assignments = SymbolAssigner.Assign(positions);
            foreach (var (pos, sym) in assignments)
                CreateTile(pos, sym, classicMode);
        }

        private void SpawnTilesSeeded(List<TilePosition> positions, int seed)
        {
            var assignments = SymbolAssigner.AssignSeeded(positions, seed);
            foreach (var (pos, sym) in assignments)
                CreateTile(pos, sym, true);
        }

        private void CreateTile(TilePosition pos, TileSymbol sym, bool classicMode)
        {
            var go = Instantiate(tilePrefab, boardRoot);
            var tile = go.GetComponent<Tile>();
            tile.Init(pos, sym, tileVisuals, classicMode);

            var rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = new Vector2(
                pos.x * tileWidth + pos.z * layerOffset,
               -(pos.y * tileHeight - pos.z * layerOffset));
            rt.SetSiblingIndex(pos.z * -1000 + pos.y * 100 + pos.x);

            allTiles.Add(tile);
        }

        private void RestoreTile(Tile t)
        {
            t.gameObject.SetActive(true);
            var cg = t.GetComponent<CanvasGroup>();
            if (cg != null) cg.alpha = 1f;
            t.transform.localScale = Vector3.one;
            t.SetState(TileState.Blocked);
        }

        private void ClearHint()
        {
            foreach (var t in hintTiles) t.StopHintAnimation();
            hintTiles.Clear();
        }

        private void ClearBoard()
        {
            foreach (var t in allTiles)
                if (t != null) Destroy(t.gameObject);
            allTiles.Clear();
            undoStack.Clear();
            hintTiles.Clear();
            selected = null;
            combo = 0;
            isAnimating = false;
        }

        // ── Public accessors ───────────────────────────────────────────
        public int RemainingTiles => allTiles.FindAll(t => t.State != TileState.Removed).Count;
        public bool HasMatch => FreeTileDetector.HasAnyMatch(allTiles);
    }
}
