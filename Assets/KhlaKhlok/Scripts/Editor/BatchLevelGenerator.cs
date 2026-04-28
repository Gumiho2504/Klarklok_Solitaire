#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;
using KhlaKhlok.Data;
using KhlaKhlok.Levels;

namespace KhlaKhlok.Editor
{
    public static class BatchLevelGenerator
    {
        private const string PATH = "Assets/KhlaKhlok/Levels";

        [MenuItem("KhlaKhlok/Generate All 100 Levels")]
        public static void GenerateAll()
        {
            if (!EditorUtility.DisplayDialog("Generate 100 Levels",
                $"Create 100 LevelDataSO files in {PATH}?\nExisting files overwritten.", "Go", "Cancel")) return;

            if (!Directory.Exists(PATH)) Directory.CreateDirectory(PATH);

            int done = 0;

            try
            {
                for (int i = 1; i <= 100; i++)
                {
                    EditorUtility.DisplayProgressBar("Generating…", $"Level {i}/100", i / 100f);

                    var asset = Build(i);
                    Save(asset, i);

                    done++;
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorUtility.DisplayDialog("Done!", $"{done} levels created in {PATH}", "OK");
        }

        private static LevelDataSO Build(int n)
        {
            var a = ScriptableObject.CreateInstance<LevelDataSO>();
            a.levelNumber = n;

            if (n <= 5)
            {
                a.levelName = TutName(n);
                a.difficulty = LevelDataSO.Difficulty.Easy;
                a.coinsOnComplete = 30;
                a.tilePositions = FlatSized(n + 1, 2);
            }
            else if (n <= 15)
            {
                a.levelName = EasyName(n);
                a.difficulty = LevelDataSO.Difficulty.Easy;
                a.coinsOnComplete = 40;
                a.tilePositions = EasyLayout(n);
            }
            else if (n <= 30)
            {
                a.levelName = EasyName(n);
                a.difficulty = LevelDataSO.Difficulty.Easy;
                a.coinsOnComplete = 50;
                a.tilePositions = EasyMedLayout(n);
            }
            else if (n <= 55)
            {
                a.levelName = MedName(n);
                a.difficulty = LevelDataSO.Difficulty.Medium;
                a.coinsOnComplete = 60;
                a.tilePositions = MedLayout(n);
            }
            else if (n <= 80)
            {
                a.levelName = HardName(n);
                a.difficulty = LevelDataSO.Difficulty.Hard;
                a.coinsOnComplete = 80;
                a.tilePositions = HardLayout(n);
            }
            else
            {
                a.levelName = ExpertName(n);
                a.difficulty = LevelDataSO.Difficulty.Hard;
                a.coinsOnComplete = 100;
                a.tilePositions = ExpertLayout(n);
            }

            // Ensure even number of tiles
            if (a.tilePositions.Count % 2 != 0 && a.tilePositions.Count > 0)
                a.tilePositions.RemoveAt(a.tilePositions.Count - 1);

            return a;
        }

        private static List<TilePosition> FlatSized(int cols, int rows)
        {
            var p = new List<TilePosition>();

            for (int y = 0; y < rows; y++)
                for (int x = 0; x < cols; x++)
                    p.Add(new TilePosition(x, y, 0));

            return p;
        }

        private static List<TilePosition> ScaledPyramid(int maxZ)
        {
            var p = new List<TilePosition>();

            for (int z = 0; z < maxZ; z++)
            {
                int w = Mathf.Max(2, 8 - z * 2);
                int sx = z;

                for (int y = 0; y < 2; y++)
                    for (int x = sx; x < sx + w; x++)
                        p.Add(new TilePosition(x, y, z));
            }

            return p;
        }

        // ✅ FIXED HERE
        private static List<TilePosition> MixedLayout(int seed, int complexity)
        {
            // Force correct type
            List<TilePosition>[] opts = new List<TilePosition>[]
            {
                new List<TilePosition>(Layouts.Pyramid()),
                new List<TilePosition>(Layouts.Cross()),
                new List<TilePosition>(Layouts.Diamond()),
                new List<TilePosition>(Layouts.Turtle()),
                new List<TilePosition>(Layouts.Staircase())
            };

            var r = new List<TilePosition>();

            // First layout
            var layoutA = opts[seed % opts.Length];
            foreach (var p in layoutA)
                r.Add(p);

            // Second layout (offset)
            int ox = 10;
            var layoutB = opts[(seed + 2) % opts.Length];
            foreach (var p in layoutB)
                r.Add(new TilePosition(p.x + ox, p.y, p.z));

            // Extra complexity layer
            if (complexity >= 4)
            {
                for (int x = 3; x <= 5; x++)
                    for (int y = 0; y < 2; y++)
                        r.Add(new TilePosition(x, y, complexity - 1));
            }

            return r;
        }

        private static List<TilePosition> EasyLayout(int n)
        {
            switch ((n - 6) % 5)
            {
                case 0: return Layouts.Staircase();
                case 1: return Layouts.Cross();
                case 2: return Layouts.FlatGrid();
                case 3: return Layouts.Turtle();
                default: return ScaledPyramid(2);
            }
        }

        private static List<TilePosition> EasyMedLayout(int n)
        {
            switch ((n - 16) % 5)
            {
                case 0: return Layouts.Pyramid();
                case 1: return Layouts.Diamond();
                case 2: return Layouts.Turtle();
                case 3: return Layouts.Cross();
                default: return Layouts.Staircase();
            }
        }

        private static List<TilePosition> MedLayout(int n)
        {
            switch ((n - 31) % 6)
            {
                case 0: return Layouts.Boat();
                case 1: return Layouts.Flower();
                case 2: return Layouts.Diamond();
                case 3: return Layouts.Pyramid();
                case 4: return Layouts.Dragon();
                default: return MixedLayout(n, 3);
            }
        }

        private static List<TilePosition> HardLayout(int n)
        {
            switch ((n - 56) % 5)
            {
                case 0: return Layouts.Temple();
                case 1: return Layouts.Dragon();
                case 2: return Layouts.Flower();
                case 3: return MixedLayout(n, 4);
                default: return ScaledPyramid(4);
            }
        }

        private static List<TilePosition> ExpertLayout(int n)
        {
            switch ((n - 81) % 4)
            {
                case 0: return Layouts.Temple();
                case 1: return MixedLayout(n, 5);
                case 2: return Layouts.Dragon();
                default: return ScaledPyramid(5);
            }
        }

        private static string TutName(int n) =>
            new[] { "First Steps", "Getting Started", "Learn Rules", "Practice", "Warm Up" }[(n - 1) % 5];

        private static string EasyName(int n) =>
            new[] { "Morning River", "Golden Field", "Bamboo Forest", "Lotus Pond", "Rice Paddies", "Mekong Dawn", "Temple Path", "Simple Garden", "Village Square", "Riverside" }[(n - 6) % 10];

        private static string MedName(int n) =>
            new[] { "Angkor Trail", "Bayon Faces", "Ta Prohm Roots", "Neak Pean Lake", "Phnom Bakheng", "Baphuon Steps", "Preah Khan", "Banteay Srei", "Koh Ker Tower", "Roluos Group" }[(n - 31) % 10];

        private static string HardName(int n) =>
            new[] { "Five Towers", "Serpent Bridge", "Causeway of Gods", "Gallery of Bas-reliefs", "Churning the Ocean", "Battle of Kurukshetra", "Heaven and Hell", "Vishnu Reclining", "Apsara Dance", "Devata Shrine" }[(n - 56) % 10];

        private static string ExpertName(int n) =>
            new[] { "Angkor Wat", "The Grand Temple", "Realm of Gods", "Eternal Khmer", "The Final Challenge", "Naga Guardian", "Garuda Wings", "Summit of Meru", "Heart of Angkor", "Legend of Khla Khlok" }[(n - 81) % 10];

        private static void Save(LevelDataSO asset, int n)
        {
            string path = Path.Combine(PATH, $"Level_{n:D3}.asset");

            var existing = AssetDatabase.LoadAssetAtPath<LevelDataSO>(path);

            if (existing != null)
            {
                EditorUtility.CopySerialized(asset, existing);
                Object.DestroyImmediate(asset);
            }
            else
            {
                AssetDatabase.CreateAsset(asset, path);
            }
        }
    }
}
#endif