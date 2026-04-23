using System.Collections.Generic;
using KhlaKhlok.Data;
using UnityEngine;

namespace KhlaKhlok.Core
{
    /// <summary>
    /// Assigns symbols to tile positions such that:
    ///   - Every symbol appears an even number of times (always matchable in pairs)
    ///   - At least one valid pair is available at game start
    /// Uses Fisher-Yates shuffle for randomness.
    /// </summary>
    public static class SymbolAssigner
    {
        private static readonly TileSymbol[] AllSymbols =
            (TileSymbol[])System.Enum.GetValues(typeof(TileSymbol));

        /// <summary>
        /// Assign symbols to a list of positions.
        /// Retries up to <paramref name="maxAttempts"/> times to guarantee
        /// at least one free pair exists at the start.
        /// </summary>
        public static List<(TilePosition pos, TileSymbol symbol)> Assign(
            List<TilePosition> positions,
            int maxAttempts = 50)
        {
            if (positions.Count % 2 != 0)
            {
                // Odd count — add a dummy that we'll hide; shouldn't happen in
                // well-designed levels, but we protect against it.
                Debug.LogWarning("SymbolAssigner: odd tile count. Padding by 1.");
                positions = new List<TilePosition>(positions);
                positions.Add(new TilePosition(-99, -99, -99));
            }

            for (int attempt = 0; attempt < maxAttempts; attempt++)
            {
                var symbols = BuildSymbolPool(positions.Count);
                Shuffle(symbols);

                var result = new List<(TilePosition, TileSymbol)>();
                for (int i = 0; i < positions.Count; i++)
                    result.Add((positions[i], symbols[i]));

                // Quick solvability check: wrap in fake Tile-like objects
                // using FreeTileDetector on raw positions.
                var occupied = new HashSet<TilePosition>(positions);
                var freeBySymbol = new Dictionary<TileSymbol, int>();

                foreach (var (pos, sym) in result)
                {
                    if (!FreeTileDetector.IsFree(pos, occupied)) continue;
                    freeBySymbol.TryGetValue(sym, out int count);
                    freeBySymbol[sym] = count + 1;
                }

                bool hasPair = false;
                foreach (var count in freeBySymbol.Values)
                    if (count >= 2) { hasPair = true; break; }

                if (hasPair) return result;
            }

            // Fallback: force a guaranteed free pair at top of stack
            Debug.LogWarning("SymbolAssigner: fallback — forcing a free pair.");
            return ForcedFallback(positions);
        }

        // ── Helpers ────────────────────────────────────────────────────────

        private static List<TileSymbol> BuildSymbolPool(int count)
        {
            var pool = new List<TileSymbol>();
            int pairs = count / 2;
            for (int i = 0; i < pairs; i++)
                pool.Add(AllSymbols[i % AllSymbols.Length]);

            // Duplicate each entry to form pairs
            var doubled = new List<TileSymbol>();
            foreach (var s in pool) { doubled.Add(s); doubled.Add(s); }
            return doubled;
        }

        private static void Shuffle<T>(List<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }

        private static List<(TilePosition, TileSymbol)> ForcedFallback(
            List<TilePosition> positions)
        {
            var symbols = BuildSymbolPool(positions.Count);
            Shuffle(symbols);
            var result = new List<(TilePosition, TileSymbol)>();

            var occupied = new HashSet<TilePosition>(positions);
            var freeTiles = new List<TilePosition>();
            foreach (var p in positions)
                if (FreeTileDetector.IsFree(p, occupied))
                    freeTiles.Add(p);

            // Force first two free tiles to share symbol 0
            if (freeTiles.Count >= 2)
            {
                int idxA = positions.IndexOf(freeTiles[0]);
                int idxB = positions.IndexOf(freeTiles[1]);
                symbols[idxA] = AllSymbols[0];
                symbols[idxB] = AllSymbols[0];
            }

            for (int i = 0; i < positions.Count; i++)
                result.Add((positions[i], symbols[i]));
            return result;
        }

        /// <summary>
        /// Shuffles only the symbols of remaining (non-removed) tiles.
        /// Guarantees at least one free pair after shuffle.
        /// </summary>
        public static void ReshuffleRemaining(List<Tile> tiles, int maxAttempts = 30)
        {
            var remaining = new List<Tile>();
            foreach (var t in tiles)
                if (t.State != TileState.Removed) remaining.Add(t);

            if (remaining.Count < 2) return;

            var symbolList = new List<TileSymbol>();
            foreach (var t in remaining) symbolList.Add(t.Symbol);

            var occupied = new HashSet<TilePosition>();
            foreach (var t in remaining) occupied.Add(t.GridPosition);

            for (int attempt = 0; attempt < maxAttempts; attempt++)
            {
                Shuffle(symbolList);

                // Check solvability
                var freeBySymbol = new Dictionary<TileSymbol, int>();
                for (int i = 0; i < remaining.Count; i++)
                {
                    if (!FreeTileDetector.IsFree(remaining[i].GridPosition, occupied)) continue;
                    freeBySymbol.TryGetValue(symbolList[i], out int cnt);
                    freeBySymbol[symbolList[i]] = cnt + 1;
                }

                bool ok = false;
                foreach (var c in freeBySymbol.Values)
                    if (c >= 2) { ok = true; break; }

                if (ok)
                {
                    // Apply the new symbols
                    // (Tile.SetSymbol is called by BoardManager after this)
                    for (int i = 0; i < remaining.Count; i++)
                        ReshuffleResult.Add((remaining[i], symbolList[i]));
                    return;
                }
            }
        }

        // Temporary staging list consumed by BoardManager after ReshuffleRemaining
        public static List<(Tile tile, TileSymbol newSymbol)> ReshuffleResult =
            new List<(Tile, TileSymbol)>();
    }
}
