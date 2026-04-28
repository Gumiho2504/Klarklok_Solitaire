using System.Collections.Generic;
using KhlaKhlok.Data;
using UnityEngine;

namespace KhlaKhlok.Core
{
    /// <summary>
    /// Assigns symbols to tile positions.
    /// Guarantees at least one free matching pair at game start.
    /// Supports seeded randomness for Classic Mode replay.
    /// </summary>
    public static class SymbolAssigner
    {
        private static readonly TileSymbol[] All =
            (TileSymbol[])System.Enum.GetValues(typeof(TileSymbol));

        // ── Normal assign (unseeded) ───────────────────────────────────
        public static List<(TilePosition pos, TileSymbol sym)> Assign(
            List<TilePosition> positions, int maxAttempts = 50)
        {
            return AssignInternal(positions, -1, maxAttempts);
        }

        // ── Seeded assign (Classic Mode) ───────────────────────────────
        public static List<(TilePosition pos, TileSymbol sym)> AssignSeeded(
            List<TilePosition> positions, int seed, int maxAttempts = 50)
        {
            return AssignInternal(positions, seed, maxAttempts);
        }

        private static List<(TilePosition, TileSymbol)> AssignInternal(
            List<TilePosition> positions, int seed, int maxAttempts)
        {
            if (positions.Count % 2 != 0)
            {
                Debug.LogWarning("[SymbolAssigner] Odd tile count — padding.");
                positions = new List<TilePosition>(positions);
                positions.Add(new TilePosition(-99, -99, -99));
            }

            System.Random rng = seed >= 0 ? new System.Random(seed) : new System.Random();

            for (int attempt = 0; attempt < maxAttempts; attempt++)
            {
                var syms = BuildPool(positions.Count);
                Shuffle(syms, rng);

                var result = new List<(TilePosition, TileSymbol)>();
                for (int i = 0; i < positions.Count; i++)
                    result.Add((positions[i], syms[i]));

                if (HasFreePair(positions, syms))
                    return result;
            }

            Debug.LogWarning("[SymbolAssigner] Fallback used.");
            return Fallback(positions, seed >= 0 ? new System.Random(seed) : new System.Random());
        }

        // ── Reshuffle remaining tiles ──────────────────────────────────
        public static void ReshuffleRemaining(List<Tile> tiles, int maxAttempts = 30)
        {
            var remaining = tiles.FindAll(t => t.State != TileState.Removed);
            if (remaining.Count < 2) return;

            var syms = new List<TileSymbol>();
            foreach (var t in remaining) syms.Add(t.Symbol);

            var occupied = new HashSet<TilePosition>();
            foreach (var t in remaining) occupied.Add(t.GridPosition);

            var rng = new System.Random();

            for (int attempt = 0; attempt < maxAttempts; attempt++)
            {
                Shuffle(syms, rng);

                var freeBySymbol = new Dictionary<TileSymbol, int>();
                for (int i = 0; i < remaining.Count; i++)
                {
                    if (!FreeTileDetector.IsFree(remaining[i].GridPosition, occupied)) continue;
                    freeBySymbol.TryGetValue(syms[i], out int c);
                    freeBySymbol[syms[i]] = c + 1;
                }

                bool ok = false;
                foreach (var c in freeBySymbol.Values)
                    if (c >= 2) { ok = true; break; }

                if (ok)
                {
                    for (int i = 0; i < remaining.Count; i++)
                        ReshuffleBuffer.Add((remaining[i], syms[i]));
                    return;
                }
            }

            // Force a pair
            for (int i = 0; i < remaining.Count; i++)
                ReshuffleBuffer.Add((remaining[i], syms[i]));
            if (remaining.Count >= 2)
            {
                var buf = ReshuffleBuffer;
                var first = buf[0]; var second = buf[1];
                buf[0] = (first.tile, first.tile.Symbol);
                buf[1] = (second.tile, first.tile.Symbol);
            }
        }

        // Consumed by BoardManager after ReshuffleRemaining
        public static List<(Tile tile, TileSymbol sym)> ReshuffleBuffer =
            new List<(Tile, TileSymbol)>();

        // ── Helpers ────────────────────────────────────────────────────
        private static List<TileSymbol> BuildPool(int count)
        {
            var pool = new List<TileSymbol>();
            int pairs = count / 2;
            for (int i = 0; i < pairs; i++)
            {
                var s = All[i % All.Length];
                pool.Add(s); pool.Add(s);
            }
            return pool;
        }

        private static void Shuffle<T>(List<T> list, System.Random rng)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }

        private static bool HasFreePair(List<TilePosition> positions, List<TileSymbol> syms)
        {
            var occupied = new HashSet<TilePosition>(positions);
            var freeBySymbol = new Dictionary<TileSymbol, int>();

            for (int i = 0; i < positions.Count; i++)
            {
                if (!FreeTileDetector.IsFree(positions[i], occupied)) continue;
                freeBySymbol.TryGetValue(syms[i], out int c);
                freeBySymbol[syms[i]] = c + 1;
            }

            foreach (var c in freeBySymbol.Values)
                if (c >= 2) return true;
            return false;
        }

        private static List<(TilePosition, TileSymbol)> Fallback(
            List<TilePosition> positions, System.Random rng)
        {
            var syms = BuildPool(positions.Count);
            Shuffle(syms, rng);

            var occupied = new HashSet<TilePosition>(positions);
            var free = new List<int>();
            for (int i = 0; i < positions.Count; i++)
                if (FreeTileDetector.IsFree(positions[i], occupied))
                    free.Add(i);

            if (free.Count >= 2)
            {
                syms[free[0]] = All[0];
                syms[free[1]] = All[0];
            }

            var result = new List<(TilePosition, TileSymbol)>();
            for (int i = 0; i < positions.Count; i++)
                result.Add((positions[i], syms[i]));
            return result;
        }
    }
}
