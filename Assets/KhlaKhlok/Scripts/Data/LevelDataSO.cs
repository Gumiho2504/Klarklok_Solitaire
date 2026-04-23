using UnityEngine;
using System.Collections.Generic;

namespace KhlaKhlok.Data
{
    [CreateAssetMenu(fileName = "Level_01", menuName = "KhlaKhlok/Level")]
    public class LevelDataSO : ScriptableObject
    {
        [Header("Level Info")]
        public int levelNumber;
        public string levelName;
        public LevelDifficulty difficulty;

        [Header("Layout")]
        public List<TilePosition> tilePositions = new List<TilePosition>();

        [Header("Rules")]
        public int moveLimit = 0;       // 0 = unlimited
        public int timeLimit  = 0;      // 0 = unlimited (seconds)

        [Header("Rewards")]
        public int coinsOnComplete = 50;
        public int bonusCoinsPerExtraMove = 5;

        public enum LevelDifficulty { Easy, Medium, Hard }

        // ── Built-in layouts ──────────────────────────────────────────────

        public static List<TilePosition> PyramidLayout()
        {
            return new List<TilePosition>
            {
                // Layer 0 (bottom) — row 0
                new TilePosition(1,0,0), new TilePosition(2,0,0),
                new TilePosition(3,0,0), new TilePosition(4,0,0),
                new TilePosition(5,0,0), new TilePosition(6,0,0),
                new TilePosition(7,0,0),
                // Layer 0 — row 1
                new TilePosition(0,1,0), new TilePosition(1,1,0),
                new TilePosition(2,1,0), new TilePosition(3,1,0),
                new TilePosition(4,1,0), new TilePosition(5,1,0),
                new TilePosition(6,1,0), new TilePosition(7,1,0),
                new TilePosition(8,1,0),
                // Layer 1
                new TilePosition(2,0,1), new TilePosition(3,0,1),
                new TilePosition(4,0,1), new TilePosition(5,0,1),
                new TilePosition(6,0,1),
                new TilePosition(2,1,1), new TilePosition(3,1,1),
                new TilePosition(4,1,1), new TilePosition(5,1,1),
                new TilePosition(6,1,1),
                // Layer 2
                new TilePosition(3,0,2), new TilePosition(4,0,2),
                new TilePosition(5,0,2),
                new TilePosition(3,1,2), new TilePosition(4,1,2),
                new TilePosition(5,1,2),
            };
        }

        public static List<TilePosition> TurtleLayout()
        {
            return new List<TilePosition>
            {
                // Shell body
                new TilePosition(2,1,0), new TilePosition(3,1,0),
                new TilePosition(4,1,0), new TilePosition(5,1,0),
                new TilePosition(6,1,0),
                new TilePosition(2,2,0), new TilePosition(3,2,0),
                new TilePosition(4,2,0), new TilePosition(5,2,0),
                new TilePosition(6,2,0),
                new TilePosition(2,3,0), new TilePosition(3,3,0),
                new TilePosition(4,3,0), new TilePosition(5,3,0),
                new TilePosition(6,3,0),
                // Head
                new TilePosition(4,0,0),
                // Tail
                new TilePosition(4,4,0),
                // Legs
                new TilePosition(1,1,0), new TilePosition(7,1,0),
                new TilePosition(1,3,0), new TilePosition(7,3,0),
                // Layer 1 (shell top)
                new TilePosition(3,1,1), new TilePosition(4,1,1),
                new TilePosition(5,1,1),
                new TilePosition(3,2,1), new TilePosition(4,2,1),
                new TilePosition(5,2,1),
                new TilePosition(3,3,1), new TilePosition(4,3,1),
                new TilePosition(5,3,1),
                // Layer 2 (shell crown)
                new TilePosition(4,2,2),
            };
        }

        public static List<TilePosition> TempleLayout()
        {
            var positions = new List<TilePosition>();
            // Base platform
            for (int x = 0; x <= 8; x++)
                positions.Add(new TilePosition(x, 0, 0));
            // Steps
            for (int x = 1; x <= 7; x++)
                positions.Add(new TilePosition(x, 0, 1));
            for (int x = 2; x <= 6; x++)
                positions.Add(new TilePosition(x, 0, 2));
            for (int x = 3; x <= 5; x++)
                positions.Add(new TilePosition(x, 0, 3));
            // Spire
            positions.Add(new TilePosition(4, 0, 4));
            // Side towers
            for (int z = 0; z <= 1; z++)
            {
                positions.Add(new TilePosition(0, 0, z));
                positions.Add(new TilePosition(8, 0, z));
            }
            return positions;
        }
    }
}
