using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;
using KhlaKhlok.Data;
using KhlaKhlok.Levels;

namespace KhlaKhlok.Editor
{
    /// <summary>
    /// Batch generates all 100 levels as LevelDataSO assets.
    /// Unity menu → KhlaKhlok → Generate All 100 Levels
    ///
    /// LEVEL PLAN (matches your GDD):
    ///   Level  1–10  : Easy    (flat / staircase / pyramid)
    ///   Level 11–30  : Easy    (cross, turtle, diamond)
    ///   Level 31–60  : Medium  (boat, flower, dragon variations)
    ///   Level 61–90  : Hard    (temple + layered versions)
    ///   Level 91–100 : Expert  (combined layouts, max stacks)
    /// </summary>
    public static class BatchLevelGenerator
    {
        private const string SAVE_PATH = "Assets/KhlaKhlok/Levels";

        [MenuItem("KhlaKhlok/Generate All 100 Levels")]
        public static void GenerateAll()
        {
            bool confirm = EditorUtility.DisplayDialog(
                "Generate 100 levels?",
                $"This will create 100 LevelDataSO files in:\n{SAVE_PATH}\n\nExisting files will be overwritten.",
                "Generate", "Cancel");

            if (!confirm) return;

            if (!Directory.Exists(SAVE_PATH))
                Directory.CreateDirectory(SAVE_PATH);

            int created = 0;
            try
            {
                for (int i = 1; i <= 100; i++)
                {
                    EditorUtility.DisplayProgressBar(
                        "Generating levels...",
                        $"Level {i}/100",
                        i / 100f);

                    var levelData = BuildLevel(i);
                    SaveAsset(levelData, i);
                    created++;
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"[BatchGenerator] Created {created} levels in {SAVE_PATH}");
            EditorUtility.DisplayDialog("Done!",
                $"{created} levels created in:\n{SAVE_PATH}", "OK");
        }

        // ── Build one level ────────────────────────────────────────────────
        private static LevelDataSO BuildLevel(int n)
        {
            var asset = ScriptableObject.CreateInstance<LevelDataSO>();
            asset.levelNumber = n;

            // ── Tiers ──────────────────────────────────────────────────────
            if (n <= 5)
            {
                // Tutorial: tiny flat grids
                asset.levelName     = TutorialName(n);
                asset.difficulty    = LevelDataSO.LevelDifficulty.Easy;
                asset.coinsOnComplete = 30;
                asset.tilePositions = FlatGridSized(n + 1, 2); // grows 2→6 cols
            }
            else if (n <= 15)
            {
                asset.levelName     = EasyName(n);
                asset.difficulty    = LevelDataSO.LevelDifficulty.Easy;
                asset.coinsOnComplete = 40;
                asset.tilePositions = EasyLayout(n);
            }
            else if (n <= 30)
            {
                asset.levelName     = EasyName(n);
                asset.difficulty    = LevelDataSO.LevelDifficulty.Easy;
                asset.coinsOnComplete = 50;
                asset.tilePositions = EasyMedLayout(n);
            }
            else if (n <= 55)
            {
                asset.levelName     = MediumName(n);
                asset.difficulty    = LevelDataSO.LevelDifficulty.Medium;
                asset.coinsOnComplete = 60;
                asset.tilePositions = MediumLayout(n);
            }
            else if (n <= 80)
            {
                asset.levelName     = HardName(n);
                asset.difficulty    = LevelDataSO.LevelDifficulty.Hard;
                asset.coinsOnComplete = 80;
                asset.tilePositions = HardLayout(n);
            }
            else
            {
                asset.levelName     = ExpertName(n);
                asset.difficulty    = LevelDataSO.LevelDifficulty.Hard;
                asset.coinsOnComplete = 100;
                asset.tilePositions = ExpertLayout(n);
            }

            // Guarantee even tile count
            EnsureEven(asset.tilePositions);
            return asset;
        }

        // ── Layout selectors ───────────────────────────────────────────────

        private static List<TilePosition> EasyLayout(int n)
        {
            int pick = (n - 6) % 5;
            return pick switch
            {
                0 => Layouts.Staircase(),
                1 => Layouts.Cross(),
                2 => Layouts.FlatGrid(),
                3 => Layouts.Turtle(),
                _ => ScaledPyramid(2),
            };
        }

        private static List<TilePosition> EasyMedLayout(int n)
        {
            int pick = (n - 16) % 5;
            return pick switch
            {
                0 => Layouts.Pyramid(),
                1 => Layouts.Diamond(),
                2 => Layouts.Turtle(),
                3 => Layouts.Cross(),
                _ => Layouts.Staircase(),
            };
        }

        private static List<TilePosition> MediumLayout(int n)
        {
            int pick = (n - 31) % 6;
            return pick switch
            {
                0 => Layouts.Boat(),
                1 => Layouts.Flower(),
                2 => Layouts.Diamond(),
                3 => Layouts.Pyramid(),
                4 => Layouts.Dragon(),
                _ => MixedLayout(n, 3),
            };
        }

        private static List<TilePosition> HardLayout(int n)
        {
            int pick = (n - 56) % 5;
            return pick switch
            {
                0 => Layouts.Temple(),
                1 => Layouts.Dragon(),
                2 => Layouts.Flower(),
                3 => MixedLayout(n, 4),
                _ => ScaledPyramid(4),
            };
        }

        private static List<TilePosition> ExpertLayout(int n)
        {
            int pick = (n - 81) % 4;
            return pick switch
            {
                0 => Layouts.Temple(),
                1 => MixedLayout(n, 5),
                2 => Layouts.Dragon(),
                _ => ScaledPyramid(5),
            };
        }

        // ── Layout builders ────────────────────────────────────────────────

        /// <summary>Simple flat grid, cols × 2 rows, single layer.</summary>
        private static List<TilePosition> FlatGridSized(int cols, int rows)
        {
            var list = new List<TilePosition>();
            for (int y = 0; y < rows; y++)
                for (int x = 0; x < cols; x++)
                    list.Add(new TilePosition(x, y, 0));
            return list;
        }

        /// <summary>Pyramid with configurable max Z layers.</summary>
        private static List<TilePosition> ScaledPyramid(int maxZ)
        {
            var list = new List<TilePosition>();
            int baseW = 8;
            for (int z = 0; z < maxZ; z++)
            {
                int w = Mathf.Max(2, baseW - z * 2);
                int startX = z;
                for (int y = 0; y < 2; y++)
                    for (int x = startX; x < startX + w; x++)
                        list.Add(new TilePosition(x, y, z));
            }
            return list;
        }

        /// <summary>
        /// Mixed layout: combine two shapes side by side,
        /// stacking extra layers based on complexity.
        /// </summary>
        private static List<TilePosition> MixedLayout(int seed, int complexity)
        {
            var result = new List<TilePosition>();
            var options = new List<TilePosition>[]
            {
                Layouts.Pyramid(),
                Layouts.Cross(),
                Layouts.Diamond(),
                Layouts.Turtle(),
                Layouts.Staircase(),
            };

            int pick1 = seed % options.Length;
            int pick2 = (seed + 2) % options.Length;
            int offsetX = 10;

            // First shape
            foreach (var p in options[pick1])
                result.Add(p);

            // Second shape — shifted right
            foreach (var p in options[pick2])
                result.Add(new TilePosition(p.x + offsetX, p.y, p.z));

            // Add extra top layer for hard/expert
            if (complexity >= 4)
            {
                for (int x = 3; x <= 5; x++)
                    for (int y = 0; y < 2; y++)
                        result.Add(new TilePosition(x, y, complexity - 1));
            }

            return result;
        }

        // ── Utility ────────────────────────────────────────────────────────

        /// <summary>If tile count is odd, remove the last tile to make it even.</summary>
        private static void EnsureEven(List<TilePosition> list)
        {
            if (list.Count % 2 != 0 && list.Count > 0)
                list.RemoveAt(list.Count - 1);
        }

        private static void SaveAsset(LevelDataSO asset, int n)
        {
            string path = Path.Combine(SAVE_PATH, $"Level_{n:D3}.asset");
            // Overwrite if exists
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

        // ── Name generators ────────────────────────────────────────────────
        private static string TutorialName(int n) =>
            new[] { "First Steps", "Getting Started", "Learn the Rules",
                    "Practice", "Warm Up" }[(n - 1) % 5];

        private static string EasyName(int n) =>
            new[] { "Morning River", "Golden Field", "Bamboo Forest",
                    "Lotus Pond", "Rice Paddies", "Mekong Dawn",
                    "Temple Path", "Simple Garden", "Village Square",
                    "Riverside" }[(n - 6) % 10];

        private static string MediumName(int n) =>
            new[] { "Angkor Trail", "Bayon Faces", "Ta Prohm Roots",
                    "Neak Pean Lake", "Phnom Bakheng", "Baphuon Steps",
                    "Preah Khan Halls", "Banteay Srei", "Koh Ker Tower",
                    "Roluos Group" }[(n - 31) % 10];

        private static string HardName(int n) =>
            new[] { "Five Towers", "Serpent Bridge", "Causeway of Gods",
                    "Gallery of Bas-reliefs", "Churning the Ocean",
                    "Battle of Kurukshetra", "Heaven and Hell",
                    "Vishnu Reclining", "Apsara Dance", "Devata Shrine" }[(n - 56) % 10];

        private static string ExpertName(int n) =>
            new[] { "Angkor Wat", "The Grand Temple", "Realm of the Gods",
                    "Eternal Khmer", "The Final Challenge",
                    "Naga Guardian", "Garuda's Wings", "Summit of Meru",
                    "Heart of Angkor", "Legend of Khla Khlok" }[(n - 81) % 10];
    }
}
