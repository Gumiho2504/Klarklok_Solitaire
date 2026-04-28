using UnityEngine;
using System.Collections.Generic;

namespace KhlaKhlok.Data
{
    [CreateAssetMenu(fileName = "Level_001", menuName = "KhlaKhlok/Level")]
    public class LevelDataSO : ScriptableObject
    {
        [Header("Level Info")]
        public int levelNumber;
        public string levelName;
        public Difficulty difficulty;

        [Header("Tiles")]
        public List<TilePosition> tilePositions = new List<TilePosition>();

        [Header("Rules")]
        public int moveLimit = 0;   // 0 = unlimited
        public int timeLimit = 0;   // 0 = unlimited (seconds)

        [Header("Rewards")]
        public int coinsOnComplete = 50;
        public int bonusCoinsPerExtraMove = 2;

        public enum Difficulty { Easy, Medium, Hard }

        // ── Built-in layouts ──────────────────────────────────────────

        public static List<TilePosition> PyramidLayout() => new List<TilePosition>
        {
            new(0,0,0),new(1,0,0),new(2,0,0),new(3,0,0),new(4,0,0),new(5,0,0),new(6,0,0),new(7,0,0),
            new(0,1,0),new(1,1,0),new(2,1,0),new(3,1,0),new(4,1,0),new(5,1,0),new(6,1,0),new(7,1,0),
            new(1,0,1),new(2,0,1),new(3,0,1),new(4,0,1),new(5,0,1),new(6,0,1),
            new(1,1,1),new(2,1,1),new(3,1,1),new(4,1,1),new(5,1,1),new(6,1,1),
            new(2,0,2),new(3,0,2),new(4,0,2),new(5,0,2),
            new(2,1,2),new(3,1,2),new(4,1,2),new(5,1,2),
            new(3,0,3),new(3,1,3),
        };

        public static List<TilePosition> DiamondLayout() => new List<TilePosition>
        {
            new(3,0,0),new(4,0,0),
            new(2,1,0),new(3,1,0),new(4,1,0),new(5,1,0),
            new(1,2,0),new(2,2,0),new(3,2,0),new(4,2,0),new(5,2,0),new(6,2,0),
            new(2,3,0),new(3,3,0),new(4,3,0),new(5,3,0),
            new(3,4,0),new(4,4,0),
            new(0,2,0),new(7,2,0),
            new(3,1,1),new(4,1,1),
            new(2,2,1),new(3,2,1),new(4,2,1),new(5,2,1),
            new(3,3,1),new(4,3,1),
            new(3,2,2),new(4,2,2),
        };

        public static List<TilePosition> TurtleLayout() => new List<TilePosition>
        {
            new(4,0,0),new(4,1,0),
            new(2,2,0),new(3,2,0),new(4,2,0),new(5,2,0),new(6,2,0),
            new(2,3,0),new(3,3,0),new(4,3,0),new(5,3,0),new(6,3,0),
            new(2,4,0),new(3,4,0),new(4,4,0),new(5,4,0),new(6,4,0),
            new(3,2,1),new(4,2,1),new(5,2,1),
            new(3,3,1),new(4,3,1),new(5,3,1),
            new(3,4,1),new(4,4,1),new(5,4,1),
            new(4,3,2),
            new(1,2,0),new(7,2,0),new(1,4,0),new(7,4,0),
            new(4,5,0),
        };

        public static List<TilePosition> TempleLayout()
        {
            var p = new List<TilePosition>();
            for (int x = 0; x <= 8; x++) { p.Add(new(x, 0, 0)); p.Add(new(x, 1, 0)); }
            for (int x = 1; x <= 7; x++) { p.Add(new(x, 0, 1)); p.Add(new(x, 1, 1)); }
            for (int x = 2; x <= 6; x++) { p.Add(new(x, 0, 2)); p.Add(new(x, 1, 2)); }
            for (int x = 3; x <= 5; x++) { p.Add(new(x, 0, 3)); p.Add(new(x, 1, 3)); }
            p.Add(new(4, 0, 4)); p.Add(new(4, 1, 4));
            return p;
        }

        public static List<TilePosition> CrossLayout() => new List<TilePosition>
        {
            new(3,0,0),new(4,0,0),new(3,1,0),new(4,1,0),
            new(3,2,0),new(4,2,0),new(3,3,0),new(4,3,0),
            new(3,4,0),new(4,4,0),new(3,5,0),new(4,5,0),
            new(0,2,0),new(1,2,0),new(2,2,0),new(5,2,0),new(6,2,0),new(7,2,0),
            new(0,3,0),new(1,3,0),new(2,3,0),new(5,3,0),new(6,3,0),new(7,3,0),
            new(3,2,1),new(4,2,1),new(3,3,1),new(4,3,1),
        };

        public static List<TilePosition> DragonLayout() => new List<TilePosition>
        {
            new(0,1,0),new(1,1,0),new(0,2,0),new(1,2,0),new(2,1,0),new(2,2,0),
            new(3,0,0),new(4,0,0),new(5,0,0),new(6,0,0),new(7,0,0),
            new(3,1,0),new(4,1,0),new(5,1,0),new(6,1,0),new(7,1,0),
            new(3,2,0),new(4,2,0),new(5,2,0),new(6,2,0),new(7,2,0),
            new(3,3,0),new(4,3,0),new(5,3,0),new(6,3,0),new(7,3,0),
            new(3,1,1),new(4,1,1),new(5,1,1),new(6,1,1),
            new(3,2,1),new(4,2,1),new(5,2,1),new(6,2,1),
            new(4,1,2),new(5,1,2),new(4,2,2),new(5,2,2),
            new(8,1,0),new(9,0,0),new(8,2,0),new(9,3,0),
            new(10,0,0),new(10,3,0),
        };

        public static List<TilePosition> StaircaseLayout() => new List<TilePosition>
        {
            new(0,0,0),new(1,0,0),new(0,1,0),new(1,1,0),
            new(2,0,0),new(3,0,0),new(2,1,0),new(3,1,0),
            new(2,0,1),new(3,0,1),new(2,1,1),new(3,1,1),
            new(4,0,0),new(5,0,0),new(4,1,0),new(5,1,0),
            new(4,0,1),new(5,0,1),new(4,1,1),new(5,1,1),
            new(4,0,2),new(5,0,2),new(4,1,2),new(5,1,2),
        };

        public static List<TilePosition> BoatLayout() => new List<TilePosition>
        {
            new(1,3,0),new(2,3,0),new(3,3,0),new(4,3,0),new(5,3,0),new(6,3,0),new(7,3,0),
            new(0,4,0),new(1,4,0),new(2,4,0),new(3,4,0),new(4,4,0),new(5,4,0),new(6,4,0),new(7,4,0),new(8,4,0),
            new(3,0,0),new(4,0,0),new(3,1,0),new(4,1,0),new(3,2,0),new(4,2,0),
            new(3,1,1),new(4,1,1),new(3,2,1),new(4,2,1),
            new(2,3,1),new(3,3,1),new(4,3,1),new(5,3,1),new(6,3,1),
        };

        public static List<TilePosition> FlatGridLayout()
        {
            var p = new List<TilePosition>();
            for (int y = 0; y < 4; y++)
                for (int x = 0; x < 5; x++)
                    p.Add(new(x, y, 0));
            return p;
        }

        public static List<TilePosition> FlowerLayout() => new List<TilePosition>
        {
            new(3,3,0),new(4,3,0),new(3,4,0),new(4,4,0),
            new(3,0,0),new(4,0,0),new(3,1,0),new(4,1,0),
            new(6,1,0),new(7,1,0),new(6,2,0),new(7,2,0),
            new(6,5,0),new(7,5,0),new(6,6,0),new(7,6,0),
            new(3,6,0),new(4,6,0),new(3,7,0),new(4,7,0),
            new(0,5,0),new(1,5,0),new(0,6,0),new(1,6,0),
            new(0,1,0),new(1,1,0),new(0,2,0),new(1,2,0),
            new(3,3,1),new(4,3,1),new(3,4,1),new(4,4,1),
            new(3,3,2),new(4,3,2),new(3,4,2),new(4,4,2),
        };
    }
}
