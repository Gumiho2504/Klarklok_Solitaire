using System.Collections.Generic;
using KhlaKhlok.Data;

namespace KhlaKhlok.Levels
{
    /// <summary>All built-in layouts as compact coordinate lists.</summary>
    public static class Layouts
    {
        static TilePosition P(int x, int y, int z) => new TilePosition(x, y, z);

        public static List<TilePosition> Pyramid() => new List<TilePosition>
        {
            P(0,0,0),P(1,0,0),P(2,0,0),P(3,0,0),P(4,0,0),P(5,0,0),P(6,0,0),P(7,0,0),
            P(0,1,0),P(1,1,0),P(2,1,0),P(3,1,0),P(4,1,0),P(5,1,0),P(6,1,0),P(7,1,0),
            P(1,0,1),P(2,0,1),P(3,0,1),P(4,0,1),P(5,0,1),P(6,0,1),
            P(1,1,1),P(2,1,1),P(3,1,1),P(4,1,1),P(5,1,1),P(6,1,1),
            P(2,0,2),P(3,0,2),P(4,0,2),P(5,0,2),
            P(2,1,2),P(3,1,2),P(4,1,2),P(5,1,2),
            P(3,0,3),P(3,1,3),
        };
        public static List<TilePosition> Diamond() => new List<TilePosition>
        {
            P(3,0,0),P(4,0,0),P(2,1,0),P(3,1,0),P(4,1,0),P(5,1,0),
            P(1,2,0),P(2,2,0),P(3,2,0),P(4,2,0),P(5,2,0),P(6,2,0),
            P(2,3,0),P(3,3,0),P(4,3,0),P(5,3,0),P(3,4,0),P(4,4,0),P(0,2,0),P(7,2,0),
            P(3,1,1),P(4,1,1),P(2,2,1),P(3,2,1),P(4,2,1),P(5,2,1),P(3,3,1),P(4,3,1),
            P(3,2,2),P(4,2,2),
        };
        public static List<TilePosition> Turtle() => new List<TilePosition>
        {
            P(4,0,0),P(4,1,0),
            P(2,2,0),P(3,2,0),P(4,2,0),P(5,2,0),P(6,2,0),
            P(2,3,0),P(3,3,0),P(4,3,0),P(5,3,0),P(6,3,0),
            P(2,4,0),P(3,4,0),P(4,4,0),P(5,4,0),P(6,4,0),
            P(3,2,1),P(4,2,1),P(5,2,1),P(3,3,1),P(4,3,1),P(5,3,1),P(3,4,1),P(4,4,1),P(5,4,1),
            P(4,3,2),P(1,2,0),P(7,2,0),P(1,4,0),P(7,4,0),P(4,5,0),
        };
        public static List<TilePosition> Temple()
        {
            var p = new List<TilePosition>();
            for (int x = 0; x <= 8; x++) { p.Add(P(x, 0, 0)); p.Add(P(x, 1, 0)); }
            for (int x = 1; x <= 7; x++) { p.Add(P(x, 0, 1)); p.Add(P(x, 1, 1)); }
            for (int x = 2; x <= 6; x++) { p.Add(P(x, 0, 2)); p.Add(P(x, 1, 2)); }
            for (int x = 3; x <= 5; x++) { p.Add(P(x, 0, 3)); p.Add(P(x, 1, 3)); }
            p.Add(P(4, 0, 4)); p.Add(P(4, 1, 4));
            return p;
        }
        public static List<TilePosition> Cross() => new List<TilePosition>
        {
            P(3,0,0),P(4,0,0),P(3,1,0),P(4,1,0),P(3,2,0),P(4,2,0),
            P(3,3,0),P(4,3,0),P(3,4,0),P(4,4,0),P(3,5,0),P(4,5,0),
            P(0,2,0),P(1,2,0),P(2,2,0),P(5,2,0),P(6,2,0),P(7,2,0),
            P(0,3,0),P(1,3,0),P(2,3,0),P(5,3,0),P(6,3,0),P(7,3,0),
            P(3,2,1),P(4,2,1),P(3,3,1),P(4,3,1),
        };
        public static List<TilePosition> Dragon() => new List<TilePosition>
        {
            P(0,1,0),P(1,1,0),P(0,2,0),P(1,2,0),P(2,1,0),P(2,2,0),
            P(3,0,0),P(4,0,0),P(5,0,0),P(6,0,0),P(7,0,0),
            P(3,1,0),P(4,1,0),P(5,1,0),P(6,1,0),P(7,1,0),
            P(3,2,0),P(4,2,0),P(5,2,0),P(6,2,0),P(7,2,0),
            P(3,3,0),P(4,3,0),P(5,3,0),P(6,3,0),P(7,3,0),
            P(3,1,1),P(4,1,1),P(5,1,1),P(6,1,1),P(3,2,1),P(4,2,1),P(5,2,1),P(6,2,1),
            P(4,1,2),P(5,1,2),P(4,2,2),P(5,2,2),
            P(8,1,0),P(9,0,0),P(8,2,0),P(9,3,0),P(10,0,0),P(10,3,0),
        };
        public static List<TilePosition> Flower() => new List<TilePosition>
        {
            P(3,3,0),P(4,3,0),P(3,4,0),P(4,4,0),
            P(3,0,0),P(4,0,0),P(3,1,0),P(4,1,0),
            P(6,1,0),P(7,1,0),P(6,2,0),P(7,2,0),
            P(6,5,0),P(7,5,0),P(6,6,0),P(7,6,0),
            P(3,6,0),P(4,6,0),P(3,7,0),P(4,7,0),
            P(0,5,0),P(1,5,0),P(0,6,0),P(1,6,0),
            P(0,1,0),P(1,1,0),P(0,2,0),P(1,2,0),
            P(3,3,1),P(4,3,1),P(3,4,1),P(4,4,1),
            P(3,3,2),P(4,3,2),P(3,4,2),P(4,4,2),
        };
        public static List<TilePosition> Staircase() => new List<TilePosition>
        {
            P(0,0,0),P(1,0,0),P(0,1,0),P(1,1,0),
            P(2,0,0),P(3,0,0),P(2,1,0),P(3,1,0),P(2,0,1),P(3,0,1),P(2,1,1),P(3,1,1),
            P(4,0,0),P(5,0,0),P(4,1,0),P(5,1,0),P(4,0,1),P(5,0,1),P(4,1,1),P(5,1,1),
            P(4,0,2),P(5,0,2),P(4,1,2),P(5,1,2),
        };
        public static List<TilePosition> Boat() => new List<TilePosition>
        {
            P(1,3,0),P(2,3,0),P(3,3,0),P(4,3,0),P(5,3,0),P(6,3,0),P(7,3,0),
            P(0,4,0),P(1,4,0),P(2,4,0),P(3,4,0),P(4,4,0),P(5,4,0),P(6,4,0),P(7,4,0),P(8,4,0),
            P(3,0,0),P(4,0,0),P(3,1,0),P(4,1,0),P(3,2,0),P(4,2,0),
            P(3,1,1),P(4,1,1),P(3,2,1),P(4,2,1),
            P(2,3,1),P(3,3,1),P(4,3,1),P(5,3,1),P(6,3,1),
        };
        public static List<TilePosition> FlatGrid()
        {
            var p = new List<TilePosition>();
            for (int y = 0; y < 4; y++) for (int x = 0; x < 5; x++) p.Add(P(x, y, 0));
            return p;
        }
    }
}
