using System.Collections;
using System.Collections.Generic;
using KhlaKhlok.Data;
using KhlaKhlok.Managers;
using UnityEngine;


namespace KhlaKhlok.Core
{
    /// <summary>
    /// Central game controller.
    /// Manages the board state, turn logic, win/lose checks,
    /// hint/shuffle/undo systems, and coin economy.
    /// Singleton — placed on a persistent GameObject in the Game scene.
    /// </summary>
    public class BoardManager : MonoBehaviour
    {
        public static BoardManager Instance { get; private set; }

        // ── Inspector ──────────────────────────────────────────────────────
        [Header("References")]
        [SerializeField] private TileVisualsSO tileVisuals;
        [SerializeField] private GameObject tilePrefab;
        [SerializeField] private RectTransform boardRoot;


        [Header("Board Spacing")]
        [SerializeField] private float tileWidth = 60f;
        [SerializeField] private float tileHeight = 75f;
        [SerializeField] private float layerOffset = 4f;   // px shift per Z layer

        [Header("Systems")]
        [SerializeField] private int hintCost = 10;
        [SerializeField] private int shuffleCost = 15;
        [SerializeField] private int undoCost = 5;
        [SerializeField] private int maxUndos = 3;

        [Header("Combo")]
        [SerializeField] private int comboBaseReward = 10;
        [SerializeField] private int comboBonusAt = 3;   // combo count threshold
        [SerializeField] private int comboBonus = 5;

        // ── Runtime state ──────────────────────────────────────────────────
        private List<Tile> allTiles = new List<Tile>();
        private Tile selectedTile;
        private Stack<UndoRecord> undoStack = new Stack<UndoRecord>();
        private List<Tile> hintTiles = new List<Tile>();
        private int comboCount = 0;
        private bool isAnimating = false;

        private LevelDataSO currentLevel;

        // ── Undo record ────────────────────────────────────────────────────
        private class UndoRecord
        {
            public Tile tileA;
            public Tile tileB;
        }

        // ── Unity lifecycle ────────────────────────────────────────────────
        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        // ── Public API ─────────────────────────────────────────────────────
        public void LoadLevel(LevelDataSO level)
        {
            currentLevel = level;
            ClearBoard();
            SpawnTiles(level);
            RefreshFreeStates();
            UIManager.Instance?.OnLevelLoaded(level);
        }

        public void OnTileClicked(Tile clicked)
        {
            if (isAnimating) return;
            ClearHint();

            // Deselect if same tile tapped again
            if (selectedTile == clicked)
            {
                selectedTile.SetState(TileState.Free);
                selectedTile = null;
                return;
            }

            // First selection
            if (selectedTile == null)
            {
                selectedTile = clicked;
                clicked.SetState(TileState.Selected);
                clicked.PlaySelectAnimation();
                return;
            }

            // Second selection — check match
            if (selectedTile.Symbol == clicked.Symbol)
            {
                StartCoroutine(ProcessMatch(selectedTile, clicked));
            }
            else
            {
                // No match — swap selection to new tile
                selectedTile.SetState(TileState.Free);
                selectedTile = clicked;
                clicked.SetState(TileState.Selected);
                clicked.PlaySelectAnimation();
                comboCount = 0;
            }
        }

        // ── Hint ──────────────────────────────────────────────────────────
        public void UseHint()
        {
            if (!CoinManager.Instance.TrySpend(hintCost)) return;

            ClearHint();
            var (posA, posB) = FreeTileDetector.FindMatchingPair(allTiles);
            if (posA == null)
            {
                UIManager.Instance?.ShowMessage("No matches available!");
                return;
            }

            foreach (var t in allTiles)
            {
                if (t.GridPosition.Equals(posA) || t.GridPosition.Equals(posB))
                {
                    hintTiles.Add(t);
                    t.PlayHintAnimation();
                }
            }
        }

        private void ClearHint()
        {
            foreach (var t in hintTiles) t.StopHintAnimation();
            hintTiles.Clear();
        }

        // ── Shuffle ───────────────────────────────────────────────────────
        public void UseShuffle()
        {
            if (!CoinManager.Instance.TrySpend(shuffleCost)) return;

            ClearHint();
            selectedTile?.SetState(TileState.Free);
            selectedTile = null;
            comboCount = 0;

            SymbolAssigner.ReshuffleResult.Clear();
            SymbolAssigner.ReshuffleRemaining(allTiles);

            foreach (var (tile, newSym) in SymbolAssigner.ReshuffleResult)
                tile.Init(tile.GridPosition, newSym, tileVisuals);

            SymbolAssigner.ReshuffleResult.Clear();
            RefreshFreeStates();
            UIManager.Instance?.ShowMessage("Tiles shuffled!");
        }

        // ── Undo ──────────────────────────────────────────────────────────
        public void UseUndo()
        {
            if (undoStack.Count == 0)
            {
                UIManager.Instance?.ShowMessage("Nothing to undo");
                return;
            }
            if (!CoinManager.Instance.TrySpend(undoCost)) return;

            var record = undoStack.Pop();
            RestoreTile(record.tileA);
            RestoreTile(record.tileB);

            selectedTile = null;
            comboCount = Mathf.Max(0, comboCount - 1);
            RefreshFreeStates();
            UIManager.Instance?.OnUndoCountChanged(undoStack.Count, maxUndos);
        }

        private void RestoreTile(Tile t)
        {
            t.gameObject.SetActive(true);
            // Reset CanvasGroup alpha
            var cg = t.GetComponent<CanvasGroup>();
            if (cg != null) cg.alpha = 1f;
            t.transform.localScale = Vector3.one;
            t.SetState(TileState.Blocked); // will be corrected by RefreshFreeStates
        }

        // ── Match processing ──────────────────────────────────────────────
        private IEnumerator ProcessMatch(Tile a, Tile b)
        {
            isAnimating = true;
            selectedTile = null;

            undoStack.Push(new UndoRecord { tileA = a, tileB = b });
            if (undoStack.Count > maxUndos) undoStack.Clear(); // simple cap

            comboCount++;
            int reward = comboBaseReward + (comboCount >= comboBonusAt ? comboBonus : 0);
            CoinManager.Instance.Add(reward);

            UIManager.Instance?.OnMatch(comboCount, reward);

            bool aDone = false, bDone = false;
            a.PlayMatchAnimation(() => { a.SetState(TileState.Removed); aDone = true; });
            b.PlayMatchAnimation(() => { b.SetState(TileState.Removed); bDone = true; });

            yield return new WaitUntil(() => aDone && bDone);

            RefreshFreeStates();
            CheckWinLose();
            isAnimating = false;
        }

        // ── Win / Lose ─────────────────────────────────────────────────────
        private void CheckWinLose()
        {
            int remaining = 0;
            foreach (var t in allTiles)
                if (t.State != TileState.Removed) remaining++;

            if (remaining == 0)
            {
                int bonus = CoinManager.Instance.Add(currentLevel.coinsOnComplete);
                UIManager.Instance?.ShowWinScreen(currentLevel.coinsOnComplete);
                return;
            }

            if (!FreeTileDetector.HasAnyMatch(allTiles))
                UIManager.Instance?.ShowLoseScreen();
        }

        // ── Board setup ────────────────────────────────────────────────────
        private void SpawnTiles(LevelDataSO level)
        {
            var assignments = SymbolAssigner.Assign(level.tilePositions);

            foreach (var (pos, sym) in assignments)
            {
                var go = Instantiate(tilePrefab, boardRoot);
                var tile = go.GetComponent<Tile>();
                tile.Init(pos, sym, tileVisuals);
                PositionTile(go.GetComponent<RectTransform>(), pos);
                allTiles.Add(tile);
            }
        }

        private void PositionTile(RectTransform rt, TilePosition pos)
        {
            float px = pos.x * tileWidth + pos.z * layerOffset;
            float py = pos.y * tileHeight - pos.z * layerOffset;
            rt.anchoredPosition = new Vector2(px, -py);

            // Higher Z = higher in hierarchy = renders on top
            rt.SetSiblingIndex(pos.z * 1000 + pos.y * 100 + pos.x);
        }

        private void RefreshFreeStates()
        {
            var occupied = new HashSet<TilePosition>();
            foreach (var t in allTiles)
                if (t.State != TileState.Removed) occupied.Add(t.GridPosition);

            foreach (var t in allTiles)
            {
                if (t.State == TileState.Removed) continue;
                bool free = FreeTileDetector.IsFree(t.GridPosition, occupied);
                if (t.State != TileState.Selected)
                    t.SetState(free ? TileState.Free : TileState.Blocked);
            }
        }

        private void ClearBoard()
        {
            foreach (var t in allTiles)
                if (t != null) Destroy(t.gameObject);
            allTiles.Clear();
            undoStack.Clear();
            hintTiles.Clear();
            selectedTile = null;
            comboCount = 0;
        }
    }
}
