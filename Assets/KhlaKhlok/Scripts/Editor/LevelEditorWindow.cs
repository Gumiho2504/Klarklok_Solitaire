using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;
using KhlaKhlok.Data;

namespace KhlaKhlok.Editor
{
    /// <summary>
    /// Unity Editor Window — Visual Level Editor for Khla Khlok Mahjong.
    ///
    /// HOW TO OPEN:
    ///   Unity menu → KhlaKhlok → Level Editor
    ///
    /// HOW TO USE:
    ///   1. Set level number, name, difficulty
    ///   2. Pick a Z layer (0 = bottom, 1 = middle, 2 = top...)
    ///   3. Left-click grid cells to ADD tiles
    ///   4. Right-click to REMOVE tiles
    ///   5. Click "Save Level" to create a LevelDataSO asset
    ///   6. Or "Load from Preset" to start from a built-in shape
    /// </summary>
    public class LevelEditorWindow : EditorWindow
    {
        // ── Menu entry ─────────────────────────────────────────────────────
        [MenuItem("KhlaKhlok/Level Editor")]
        public static void Open()
        {
            var win = GetWindow<LevelEditorWindow>("Level Editor");
            win.minSize = new Vector2(780, 620);
            win.Show();
        }

        // ── Constants ──────────────────────────────────────────────────────
        private const int   GRID_COLS   = 14;
        private const int   GRID_ROWS   = 10;
        private const int   MAX_LAYERS  = 5;
        private const float CELL_SIZE   = 38f;
        private const float CELL_GAP    = 2f;
        private const float PANEL_W     = 220f;

        // ── Colors ─────────────────────────────────────────────────────────
        private static readonly Color COL_EMPTY    = new Color(0.18f, 0.18f, 0.18f);
        private static readonly Color COL_GRID_LINE= new Color(0.28f, 0.28f, 0.28f);
        private static readonly Color COL_HOVER    = new Color(0.4f,  0.7f,  0.4f,  0.4f);
        private static readonly Color[] COL_LAYER  =
        {
            new Color(0.91f, 0.79f, 0.42f), // z0 gold
            new Color(0.78f, 0.63f, 0.25f), // z1 dark gold
            new Color(0.63f, 0.47f, 0.13f), // z2 brown-gold
            new Color(0.48f, 0.35f, 0.04f), // z3 dark brown
            new Color(0.33f, 0.22f, 0.02f), // z4 very dark
        };
        private static readonly Color COL_BORDER   = new Color(0.55f, 0.42f, 0.08f);
        private static readonly Color COL_SELECTED = new Color(0.20f, 0.70f, 0.35f);
        private static readonly Color COL_PANEL_BG = new Color(0.15f, 0.15f, 0.15f);

        // ── State ──────────────────────────────────────────────────────────
        private HashSet<Vector3Int>   placed     = new HashSet<Vector3Int>();
        private int                   activeZ    = 0;
        private Vector2Int            hoverCell  = new Vector2Int(-1, -1);
        private Vector2               scrollPos;

        // Level metadata
        private int    levelNumber   = 1;
        private string levelName     = "New Level";
        private int    difficulty    = 0;  // 0=Easy 1=Medium 2=Hard
        private int    coinsReward   = 50;
        private string savePath      = "Assets/KhlaKhlok/Levels";

        // Stats
        private int tileCount => placed.Count;
        private bool isEven   => tileCount % 2 == 0;

        // ── GUI ────────────────────────────────────────────────────────────
        private void OnGUI()
        {
            DrawBackground();

            EditorGUILayout.BeginHorizontal();
            DrawGrid();
            DrawPanel();
            EditorGUILayout.EndHorizontal();

            HandleInput();
            Repaint();
        }

        // ── Background ─────────────────────────────────────────────────────
        private void DrawBackground()
        {
            EditorGUI.DrawRect(new Rect(0, 0, position.width, position.height),
                new Color(0.12f, 0.12f, 0.12f));
        }

        // ── Grid ───────────────────────────────────────────────────────────
        private Rect gridRect;

        private void DrawGrid()
        {
            float gridW = GRID_COLS * (CELL_SIZE + CELL_GAP) + 20;
            float gridH = GRID_ROWS * (CELL_SIZE + CELL_GAP) + 20;

            EditorGUILayout.BeginVertical(GUILayout.Width(gridW));
            GUILayout.Space(8);

            // Layer tabs
            DrawLayerTabs();
            GUILayout.Space(6);

            // Grid area
            Rect area = GUILayoutUtility.GetRect(gridW, gridH);
            gridRect = area;

            // Background
            EditorGUI.DrawRect(area, COL_EMPTY);

            float startX = area.x + 10;
            float startY = area.y + 10;

            // Draw cells
            for (int row = 0; row < GRID_ROWS; row++)
            {
                for (int col = 0; col < GRID_COLS; col++)
                {
                    float cx = startX + col * (CELL_SIZE + CELL_GAP);
                    float cy = startY + row * (CELL_SIZE + CELL_GAP);
                    Rect cell = new Rect(cx, cy, CELL_SIZE, CELL_SIZE);

                    // Find which layer has a tile here (draw all layers, darkest first)
                    bool anyTile = false;
                    for (int z = MAX_LAYERS - 1; z >= 0; z--)
                    {
                        var key = new Vector3Int(col, row, z);
                        if (!placed.Contains(key)) continue;

                        anyTile = true;
                        Color c = COL_LAYER[Mathf.Min(z, COL_LAYER.Length - 1)];

                        // Offset higher layers slightly
                        Rect tileRect = new Rect(cx + z * 2, cy - z * 2, CELL_SIZE, CELL_SIZE);
                        EditorGUI.DrawRect(tileRect, c);
                        DrawCellBorder(tileRect, COL_BORDER);

                        // Layer label on active-z tile
                        if (z == activeZ)
                        {
                            DrawCellBorder(tileRect, COL_SELECTED, 2f);
                            var style = new GUIStyle(EditorStyles.boldLabel)
                            {
                                fontSize  = 9,
                                alignment = TextAnchor.LowerRight,
                                normal    = { textColor = new Color(0.2f, 0.2f, 0.2f) }
                            };
                            GUI.Label(new Rect(tileRect.x, tileRect.y, tileRect.width - 2,
                                tileRect.height - 2), $"z{z}", style);
                        }
                    }

                    // Empty cell border
                    if (!anyTile)
                        DrawCellBorder(cell, COL_GRID_LINE);

                    // Hover highlight
                    if (hoverCell.x == col && hoverCell.y == row)
                    {
                        EditorGUI.DrawRect(cell, COL_HOVER);
                        DrawCellBorder(cell, Color.green);
                    }
                }
            }

            // Coordinate label top-left
            var coordStyle = new GUIStyle(EditorStyles.miniLabel)
            {
                normal = { textColor = new Color(0.5f, 0.5f, 0.5f) }
            };
            GUI.Label(new Rect(area.x + 2, area.y + 2, 120, 16),
                hoverCell.x >= 0
                    ? $"x={hoverCell.x}  y={hoverCell.y}  z={activeZ}"
                    : "hover to see coords",
                coordStyle);

            EditorGUILayout.EndVertical();
        }

        private void DrawLayerTabs()
        {
            EditorGUILayout.BeginHorizontal();
            GUILayout.Space(10);
            for (int z = 0; z < MAX_LAYERS; z++)
            {
                Color prev = GUI.backgroundColor;
                GUI.backgroundColor = (z == activeZ)
                    ? COL_LAYER[z]
                    : new Color(0.25f, 0.25f, 0.25f);

                if (GUILayout.Button($"Layer {z}", GUILayout.Width(72), GUILayout.Height(24)))
                    activeZ = z;

                GUI.backgroundColor = prev;
            }
            EditorGUILayout.EndHorizontal();
        }

        private static void DrawCellBorder(Rect r, Color c, float thickness = 1f)
        {
            EditorGUI.DrawRect(new Rect(r.x,              r.y,               r.width, thickness), c);
            EditorGUI.DrawRect(new Rect(r.x,              r.yMax - thickness, r.width, thickness), c);
            EditorGUI.DrawRect(new Rect(r.x,              r.y,               thickness, r.height), c);
            EditorGUI.DrawRect(new Rect(r.xMax - thickness, r.y,             thickness, r.height), c);
        }

        // ── Right panel ────────────────────────────────────────────────────
        private void DrawPanel()
        {
            EditorGUILayout.BeginVertical(GUILayout.Width(PANEL_W));
            GUILayout.Space(8);

            EditorGUI.DrawRect(
                new Rect(position.width - PANEL_W, 0, PANEL_W, position.height),
                COL_PANEL_BG);

            // ── Level info ──────────────────────────────────────────────
            SectionHeader("Level Info");

            levelNumber = EditorGUILayout.IntField("Number",     levelNumber);
            levelName   = EditorGUILayout.TextField("Name",      levelName);
            difficulty  = EditorGUILayout.Popup("Difficulty",    difficulty,
                new[] { "Easy", "Medium", "Hard" });
            coinsReward = EditorGUILayout.IntField("Coins reward", coinsReward);
            savePath    = EditorGUILayout.TextField("Save path", savePath);

            GUILayout.Space(8);

            // ── Stats ───────────────────────────────────────────────────
            SectionHeader("Stats");

            var validStyle = new GUIStyle(EditorStyles.boldLabel)
            {
                normal = { textColor = isEven ? Color.green : Color.red }
            };
            GUILayout.Label($"Tiles: {tileCount}  {(isEven ? "(valid)" : "(ODD!)")}",
                validStyle);
            GUILayout.Label($"Active layer: Z = {activeZ}",  EditorStyles.miniLabel);

            // Count per layer
            int[] perLayer = new int[MAX_LAYERS];
            foreach (var p in placed) perLayer[p.z]++;
            for (int z = 0; z < MAX_LAYERS; z++)
                if (perLayer[z] > 0)
                    GUILayout.Label($"  z{z}: {perLayer[z]} tiles", EditorStyles.miniLabel);

            GUILayout.Space(8);

            // ── Drawing tools ────────────────────────────────────────────
            SectionHeader("Drawing");
            GUILayout.Label("Left click  = place tile",  EditorStyles.miniLabel);
            GUILayout.Label("Right click = remove tile", EditorStyles.miniLabel);

            GUILayout.Space(6);
            if (GUILayout.Button("Clear Layer " + activeZ, GUILayout.Height(28)))
                ClearLayer(activeZ);
            if (GUILayout.Button("Clear ALL", GUILayout.Height(28)))
            {
                if (EditorUtility.DisplayDialog("Clear all?",
                    "Remove all tiles from every layer?", "Yes", "Cancel"))
                    placed.Clear();
            }

            GUILayout.Space(8);

            // ── Presets ─────────────────────────────────────────────────
            SectionHeader("Load Preset");
            DrawPresetButtons();

            GUILayout.Space(8);

            // ── Fill helpers ─────────────────────────────────────────────
            SectionHeader("Fill Helpers");
            if (GUILayout.Button("Fill row (y=0, z=" + activeZ + ")", GUILayout.Height(24)))
                FillRow(0, activeZ);
            if (GUILayout.Button("Fill 4×2 centre", GUILayout.Height(24)))
                FillRect(5, 4, 4, 2, activeZ);
            if (GUILayout.Button("Mirror left→right", GUILayout.Height(24)))
                MirrorHorizontal();

            GUILayout.Space(8);

            // ── Save ─────────────────────────────────────────────────────
            SectionHeader("Export");

            GUI.enabled = isEven && tileCount > 0;
            Color prev2 = GUI.backgroundColor;
            GUI.backgroundColor = new Color(0.15f, 0.50f, 0.20f);
            if (GUILayout.Button("Save LevelDataSO", GUILayout.Height(36)))
                SaveLevel();
            GUI.backgroundColor = prev2;
            GUI.enabled = true;

            if (!isEven && tileCount > 0)
            {
                var warn = new GUIStyle(EditorStyles.miniLabel)
                { normal = { textColor = Color.red } };
                GUILayout.Label("Tile count must be even!", warn);
            }

            GUILayout.Space(4);
            if (GUILayout.Button("Print positions to Console", GUILayout.Height(24)))
                PrintPositions();

            EditorGUILayout.EndVertical();
        }

        private void DrawPresetButtons()
        {
            var presets = new (string name, System.Func<List<TilePosition>> fn)[]
            {
                ("Pyramid",   Levels.Layouts.Pyramid),
                ("Diamond",   Levels.Layouts.Diamond),
                ("Turtle",    Levels.Layouts.Turtle),
                ("Temple",    Levels.Layouts.Temple),
                ("Cross",     Levels.Layouts.Cross),
                ("Dragon",    Levels.Layouts.Dragon),
                ("Flower",    Levels.Layouts.Flower),
                ("Staircase", Levels.Layouts.Staircase),
                ("Boat",      Levels.Layouts.Boat),
                ("Flat Grid", Levels.Layouts.FlatGrid),
            };

            int cols = 2;
            for (int i = 0; i < presets.Length; i += cols)
            {
                EditorGUILayout.BeginHorizontal();
                for (int j = 0; j < cols && i + j < presets.Length; j++)
                {
                    var (name, fn) = presets[i + j];
                    if (GUILayout.Button(name, GUILayout.Height(22)))
                        LoadPreset(fn());
                }
                EditorGUILayout.EndHorizontal();
            }
        }

        private static void SectionHeader(string title)
        {
            GUILayout.Space(2);
            var style = new GUIStyle(EditorStyles.boldLabel)
            {
                fontSize = 11,
                normal   = { textColor = new Color(0.85f, 0.75f, 0.30f) }
            };
            GUILayout.Label(title, style);
            EditorGUI.DrawRect(
                GUILayoutUtility.GetRect(PANEL_W - 16, 1f),
                new Color(0.85f, 0.75f, 0.30f, 0.3f));
            GUILayout.Space(4);
        }

        // ── Mouse input ────────────────────────────────────────────────────
        private void HandleInput()
        {
            Event e = Event.current;
            if (e == null) return;

            Vector2 mouse = e.mousePosition;

            // Only process inside grid area
            if (!gridRect.Contains(mouse)) { hoverCell = new Vector2Int(-1, -1); return; }

            float startX = gridRect.x + 10;
            float startY = gridRect.y + 10;
            int col = Mathf.FloorToInt((mouse.x - startX) / (CELL_SIZE + CELL_GAP));
            int row = Mathf.FloorToInt((mouse.y - startY) / (CELL_SIZE + CELL_GAP));

            if (col < 0 || col >= GRID_COLS || row < 0 || row >= GRID_ROWS)
            {
                hoverCell = new Vector2Int(-1, -1);
                return;
            }

            hoverCell = new Vector2Int(col, row);

            if (e.type == EventType.MouseDown || e.type == EventType.MouseDrag)
            {
                var key = new Vector3Int(col, row, activeZ);
                if (e.button == 0)      // left = place
                {
                    placed.Add(key);
                    e.Use();
                }
                else if (e.button == 1) // right = remove
                {
                    // Remove from ALL layers at this cell
                    for (int z = 0; z < MAX_LAYERS; z++)
                        placed.Remove(new Vector3Int(col, row, z));
                    e.Use();
                }
            }
        }

        // ── Fill helpers ───────────────────────────────────────────────────
        private void FillRow(int row, int z)
        {
            for (int col = 0; col < GRID_COLS; col++)
                placed.Add(new Vector3Int(col, row, z));
        }

        private void FillRect(int x, int y, int w, int h, int z)
        {
            for (int row = y; row < y + h; row++)
                for (int col = x; col < x + w; col++)
                    placed.Add(new Vector3Int(col, row, z));
        }

        private void MirrorHorizontal()
        {
            var copy = new List<Vector3Int>(placed);
            int maxX  = 0;
            foreach (var p in copy) if (p.x > maxX) maxX = p.x;
            foreach (var p in copy)
                placed.Add(new Vector3Int(maxX - p.x, p.y, p.z));
        }

        private void ClearLayer(int z)
        {
            placed.RemoveWhere(p => p.z == z);
        }

        // ── Preset loader ──────────────────────────────────────────────────
        private void LoadPreset(List<TilePosition> positions)
        {
            placed.Clear();
            foreach (var p in positions)
                placed.Add(new Vector3Int(p.x, p.y, p.z));
        }

        // ── Save ───────────────────────────────────────────────────────────
        private void SaveLevel()
        {
            if (!Directory.Exists(savePath))
                Directory.CreateDirectory(savePath);

            string fileName = $"Level_{levelNumber:D3}_{levelName.Replace(" ", "_")}.asset";
            string fullPath = Path.Combine(savePath, fileName);

            var asset = ScriptableObject.CreateInstance<LevelDataSO>();
            asset.levelNumber   = levelNumber;
            asset.levelName     = levelName;
            asset.difficulty    = (LevelDataSO.LevelDifficulty)difficulty;
            asset.coinsOnComplete = coinsReward;
            asset.tilePositions = new List<TilePosition>();

            foreach (var p in placed)
                asset.tilePositions.Add(new TilePosition(p.x, p.y, p.z));

            AssetDatabase.CreateAsset(asset, fullPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorUtility.FocusProjectWindow();
            Selection.activeObject = asset;

            Debug.Log($"[LevelEditor] Saved: {fullPath}  ({tileCount} tiles)");
            EditorUtility.DisplayDialog("Saved!",
                $"Level_{levelNumber:D3} saved to:\n{fullPath}\n\n{tileCount} tiles",
                "OK");

            levelNumber++;   // auto-increment for next level
        }

        // ── Debug ──────────────────────────────────────────────────────────
        private void PrintPositions()
        {
            var lines = new System.Text.StringBuilder();
            lines.AppendLine($"// Level {levelNumber} — {levelName} ({tileCount} tiles)");
            lines.AppendLine("new List<TilePosition> {");
            foreach (var p in placed)
                lines.AppendLine($"    P({p.x},{p.y},{p.z}),");
            lines.AppendLine("};");
            Debug.Log(lines.ToString());
        }
    }
}
