using System.Collections.Generic;
using KhlaKhlok.Data;

namespace KhlaKhlok.Core
{
    /// <summary>
    /// Pure logic — no Unity dependencies.
    /// A tile is FREE when:
    ///   1. Nothing sits on top of it (z+1 layer, overlapping x/y)
    ///   2. At least one horizontal side (left OR right) is open
    /// </summary>
    public static class FreeTileDetector
    {
        public static bool IsFree(TilePosition pos, HashSet<TilePosition> occupied)
        {
            return !IsBlockedAbove(pos, occupied) &&
                   !IsBlockedBothSides(pos, occupied);
        }

        private static bool IsBlockedAbove(TilePosition pos, HashSet<TilePosition> occupied)
        {
            for (int dx = -1; dx <= 1; dx++)
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (occupied.Contains(new TilePosition(pos.x + dx, pos.y + dy, pos.z + 1)))
                        return true;
                }
            return false;
        }

        private static bool IsBlockedBothSides(TilePosition pos, HashSet<TilePosition> occupied)
        {
            bool left = occupied.Contains(new TilePosition(pos.x - 1, pos.y, pos.z));
            bool right = occupied.Contains(new TilePosition(pos.x + 1, pos.y, pos.z));
            return left && right;
        }

        // ── Batch helpers ──────────────────────────────────────────────

        public static List<TilePosition> GetFreeTiles(List<TilePosition> all)
        {
            var set = new HashSet<TilePosition>(all);
            var free = new List<TilePosition>();
            foreach (var t in all)
                if (IsFree(t, set)) free.Add(t);
            return free;
        }

        public static (Tile a, Tile b) FindMatchingPair(List<Tile> tiles)
        {
            var occupied = BuildOccupied(tiles);
            var freeBySymbol = new Dictionary<TileSymbol, List<Tile>>();

            foreach (var t in tiles)
            {
                if (t.State == TileState.Removed) continue;
                if (!IsFree(t.GridPosition, occupied)) continue;
                if (!freeBySymbol.ContainsKey(t.Symbol))
                    freeBySymbol[t.Symbol] = new List<Tile>();
                freeBySymbol[t.Symbol].Add(t);
            }

            foreach (var kvp in freeBySymbol)
                if (kvp.Value.Count >= 2)
                    return (kvp.Value[0], kvp.Value[1]);

            return (null, null);
        }

        public static bool HasAnyMatch(List<Tile> tiles)
        {
            var (a, _) = FindMatchingPair(tiles);
            return a != null;
        }

        public static HashSet<TilePosition> BuildOccupied(List<Tile> tiles)
        {
            var set = new HashSet<TilePosition>();
            foreach (var t in tiles)
                if (t.State != TileState.Removed)
                    set.Add(t.GridPosition);
            return set;
        }
    }
}
