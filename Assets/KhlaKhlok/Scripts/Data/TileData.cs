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

    [System.Serializable]
    public class TilePosition
    {
        public int x;
        public int y;
        public int z;

        public TilePosition(int x, int y, int z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        public override bool Equals(object obj)
        {
            if (obj is TilePosition other)
                return x == other.x && y == other.y && z == other.z;
            return false;
        }

        public override int GetHashCode() => (x * 1000 + y * 100 + z).GetHashCode();
        public override string ToString() => $"({x},{y},{z})";
    }


}
