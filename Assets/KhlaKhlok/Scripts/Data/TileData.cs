using UnityEngine;

namespace KhlaKhlok.Data
{
    public enum TileSymbol
    {
        Tiger = 0,
        Crab = 1,
        Fish = 2,
        Shrimp = 3,
        Rooster = 4,
        Deer = 5
    }

    public enum TileState
    {
        Free,
        Blocked,
        Selected,
        Removed
    }

    public enum GameMode
    {
        Normal,
        QuickPlay,
        Classic
    }

    [System.Serializable]
    public class TilePosition
    {
        public int x, y, z;

        public TilePosition(int x, int y, int z)
        {
            this.x = x; this.y = y; this.z = z;
        }

        public override bool Equals(object obj)
        {
            if (obj is TilePosition o) return x == o.x && y == o.y && z == o.z;
            return false;
        }
        public override int GetHashCode() => (x * 10000 + y * 100 + z);
        public override string ToString() => $"({x},{y},{z})";
    }

    
}
