using System.Collections.Generic;
using KhlaKhlok.Data;

namespace KhlaKhlok.Core
{
    /// <summary>
    /// Pure logic — no Unity dependencies.
    /// Determines which tiles are free to select based on Mahjong rules:
    ///   1. No tile directly above (same x,y, z+1)
    ///   2. At least one horizontal side (left OR right) is clear
    /// </summary>
    public static class FreeTileDetector
    {
        /// <summary>
        /// Returns true if the tile at <paramref name="pos"/> is free,
        /// given the set of all remaining (non-removed) tile positions.
        /// </summary>
        public static bool IsFree(TilePosition pos, HashSet<TilePosition> occupied)
        {
            return !IsBlocked_Above(pos, occupied) &&
                   !IsBlocked_BothSides(pos, occupied);
        }

        // ── Rule 1: nothing on top ─────────────────────────────────────────
        private static bool IsBlocked_Above(TilePosition pos, HashSet<TilePosition> occupied)
        {
            // A tile blocks from above if it overlaps on x and y
            // and sits exactly one layer higher.
            // We check the same cell and the half-cell neighbours (+/-1 on x).
            for (int dx = -1; dx <= 1; dx++)
            {
                var above = new TilePosition(pos.x + dx, pos.y, pos.z + 1);
                if (occupied.Contains(above)) return true;

                var aboveY = new TilePosition(pos.x + dx, pos.y + 1, pos.z + 1);
                if (occupied.Contains(aboveY)) return true;

                var aboveYm = new TilePosition(pos.x + dx, pos.y - 1, pos.z + 1);
                if (occupied.Contains(aboveYm)) return true;
            }
            return false;
        }

        // ── Rule 2: at least one horizontal side open ──────────────────────
        private static bool IsBlocked_BothSides(TilePosition pos, HashSet<TilePosition> occupied)
        {
            bool leftBlocked  = occupied.Contains(new TilePosition(pos.x - 1, pos.y, pos.z));
            bool rightBlocked = occupied.Contains(new TilePosition(pos.x + 1, pos.y, pos.z));
            return leftBlocked && rightBlocked;
        }

        // ── Utility: get all free tiles from a list ────────────────────────
        public static List<TilePosition> GetFreeTiles(List<TilePosition> allTiles)
        {
            var set  = new HashSet<TilePosition>(allTiles);
            var free = new List<TilePosition>();
            foreach (var t in allTiles)
                if (IsFree(t, set)) free.Add(t);
            return free;
        }

        // ── Utility: find any matching pair among free tiles ───────────────
        public static (TilePosition a, TilePosition b) FindMatchingPair(
            List<Tile> tiles)
        {
            var occupied = new HashSet<TilePosition>();
            foreach (var t in tiles)
                if (t.State != Data.TileState.Removed)
                    occupied.Add(t.GridPosition);

            var freeBySymbol = new Dictionary<Data.TileSymbol, List<Tile>>();
            foreach (var t in tiles)
            {
                if (t.State == Data.TileState.Removed) continue;
                if (!IsFree(t.GridPosition, occupied)) continue;
                if (!freeBySymbol.ContainsKey(t.Symbol))
                    freeBySymbol[t.Symbol] = new List<Tile>();
                freeBySymbol[t.Symbol].Add(t);
            }

            foreach (var kvp in freeBySymbol)
                if (kvp.Value.Count >= 2)
                    return (kvp.Value[0].GridPosition, kvp.Value[1].GridPosition);

            return (null, null);
        }

        /// <summary>
        /// Returns true if at least one valid matching pair exists.
        /// </summary>
        public static bool HasAnyMatch(List<Tile> tiles)
        {
            var (a, _) = FindMatchingPair(tiles);
            return a != null;
        }
    }
}
