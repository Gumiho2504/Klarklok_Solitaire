// ═══════════════════════════════════════════════════════════════════════════════
// LevelEditorWindow.cs   — Visual tile painter
// Place in:  Assets/KhlaKhlok/Scripts/Editor/LevelEditorWindow.cs
// Open via:  Unity menu → KhlaKhlok → Level Editor
// ═══════════════════════════════════════════════════════════════════════════════
#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;
using KhlaKhlok.Data;

namespace KhlaKhlok.Editor
{
    public class LevelEditorWindow : EditorWindow
    {
        [MenuItem("KhlaKhlok/Level Editor")]
        public static void Open()
        {
            var w = GetWindow<LevelEditorWindow>("KhlaKhlok Level Editor");
            w.minSize = new Vector2(800, 640);
        }

        // ── Grid constants ─────────────────────────────────────────────
        private const int COLS = 14;
        private const int ROWS = 10;
        private const int MAX_Z = 5;
        private const float CELL = 38f;
        private const float GAP = 2f;
        private const float PANEL_W = 230f;

        private static readonly Color[] Z_COLOR =
        {
            new(0.91f,0.79f,0.42f), new(0.78f,0.63f,0.25f),
            new(0.63f,0.47f,0.13f), new(0.48f,0.35f,0.04f), new(0.33f,0.22f,0.02f)
        };
        private static readonly Color C_EMPTY = new(0.16f, 0.16f, 0.16f);
        private static readonly Color C_GRID = new(0.26f, 0.26f, 0.26f);
        private static readonly Color C_HOVER = new(0.4f, 0.7f, 0.4f, 0.4f);
        private static readonly Color C_SEL = new(0.2f, 0.7f, 0.35f);
        private static readonly Color C_BORDER = new(0.55f, 0.42f, 0.08f);

        private HashSet<Vector3Int> placed = new();
        private int activeZ = 0;
        private Vector2Int hover = new(-1, -1);
        private Rect gridRect;

        // Level metadata
        private int levelNum = 1;
        private string levelName = "New Level";
        private int difficulty = 0;
        private int coins = 50;
        private string savePath = "Assets/KhlaKhlok/Levels";

        private void OnGUI()
        {
            EditorGUI.DrawRect(new Rect(0, 0, position.width, position.height), new Color(0.12f, 0.12f, 0.12f));
            EditorGUILayout.BeginHorizontal();
            DrawGrid();
            DrawPanel();
            EditorGUILayout.EndHorizontal();
            HandleInput();
            Repaint();
        }

        private void DrawGrid()
        {
            float w = COLS * (CELL + GAP) + 20, h = ROWS * (CELL + GAP) + 60;
            EditorGUILayout.BeginVertical(GUILayout.Width(w));
            GUILayout.Space(8);
            DrawLayerTabs();
            GUILayout.Space(4);
            Rect area = GUILayoutUtility.GetRect(w, h);
            gridRect = area;
            EditorGUI.DrawRect(area, C_EMPTY);

            float sx = area.x + 10, sy = area.y + 10;
            for (int row = 0; row < ROWS; row++)
                for (int col = 0; col < COLS; col++)
                {
                    float cx = sx + col * (CELL + GAP), cy = sy + row * (CELL + GAP);
                    Rect cell = new(cx, cy, CELL, CELL);
                    bool any = false;
                    for (int z = MAX_Z - 1; z >= 0; z--)
                    {
                        if (!placed.Contains(new Vector3Int(col, row, z))) continue;
                        any = true;
                        Rect tr = new(cx + z * 2, cy - z * 2, CELL, CELL);
                        EditorGUI.DrawRect(tr, Z_COLOR[Mathf.Min(z, Z_COLOR.Length - 1)]);
                        Border(tr, z == activeZ ? C_SEL : C_BORDER, z == activeZ ? 2f : 1f);
                        if (z == activeZ)
                        {
                            var s = new GUIStyle(EditorStyles.miniLabel) { fontSize = 8, alignment = TextAnchor.LowerRight, normal = { textColor = new Color(0.2f, 0.2f, 0.2f) } };
                            GUI.Label(new Rect(tr.x, tr.y, tr.width - 2, tr.height - 2), $"z{z}", s);
                        }
                    }
                    if (!any) Border(cell, C_GRID);
                    if (hover.x == col && hover.y == row) { EditorGUI.DrawRect(cell, C_HOVER); Border(cell, Color.green); }
                }

            var cs = new GUIStyle(EditorStyles.miniLabel) { normal = { textColor = new Color(0.5f, 0.5f, 0.5f) } };
            GUI.Label(new Rect(area.x + 2, area.y + 2, 140, 16),
                hover.x >= 0 ? $"x={hover.x}  y={hover.y}  z={activeZ}" : "hover to see coords", cs);
            EditorGUILayout.EndVertical();
        }

        private void DrawLayerTabs()
        {
            EditorGUILayout.BeginHorizontal();
            GUILayout.Space(10);
            for (int z = 0; z < MAX_Z; z++)
            {
                var prev = GUI.backgroundColor;
                GUI.backgroundColor = z == activeZ ? Z_COLOR[z] : new Color(0.25f, 0.25f, 0.25f);
                if (GUILayout.Button($"Layer {z}", GUILayout.Width(74), GUILayout.Height(24))) activeZ = z;
                GUI.backgroundColor = prev;
            }
            EditorGUILayout.EndHorizontal();
        }

        private void DrawPanel()
        {
            EditorGUILayout.BeginVertical(GUILayout.Width(PANEL_W));
            GUILayout.Space(8);

            Section("Level Info");
            levelNum = EditorGUILayout.IntField("Number", levelNum);
            levelName = EditorGUILayout.TextField("Name", levelName);
            difficulty = EditorGUILayout.Popup("Difficulty", difficulty, new[] { "Easy", "Medium", "Hard" });
            coins = EditorGUILayout.IntField("Coin reward", coins);
            savePath = EditorGUILayout.TextField("Save path", savePath);
            GUILayout.Space(6);

            Section("Stats");
            bool even = placed.Count % 2 == 0;
            var vc = new GUIStyle(EditorStyles.boldLabel) { normal = { textColor = even ? Color.green : Color.red } };
            GUILayout.Label($"Tiles: {placed.Count}  {(even ? "(OK)" : "(ODD!)")}", vc);

            int[] pz = new int[MAX_Z];
            foreach (var p in placed) pz[p.z]++;
            for (int z = 0; z < MAX_Z; z++) if (pz[z] > 0) GUILayout.Label($"  z{z}: {pz[z]}", EditorStyles.miniLabel);
            GUILayout.Space(6);

            Section("Draw");
            GUILayout.Label("Left click = place | Right click = erase", EditorStyles.miniLabel);
            GUILayout.Space(4);
            if (GUILayout.Button($"Clear Layer {activeZ}", GUILayout.Height(26))) placed.RemoveWhere(p => p.z == activeZ);
            if (GUILayout.Button("Clear ALL", GUILayout.Height(26)))
                if (EditorUtility.DisplayDialog("Clear all?", "Remove all tiles?", "Yes", "Cancel")) placed.Clear();
            GUILayout.Space(6);

            Section("Presets");
            DrawPresets();
            GUILayout.Space(6);

            Section("Helpers");
            if (GUILayout.Button("Mirror left → right", GUILayout.Height(24))) MirrorH();
            if (GUILayout.Button("Fill 4×2 centre", GUILayout.Height(24))) FillRect(5, 4, 4, 2, activeZ);
            GUILayout.Space(6);

            Section("Export");
            GUI.enabled = even && placed.Count > 0;
            var prev2 = GUI.backgroundColor;
            GUI.backgroundColor = new Color(0.15f, 0.50f, 0.20f);
            if (GUILayout.Button("Save LevelDataSO", GUILayout.Height(36))) SaveLevel();
            GUI.backgroundColor = prev2;
            GUI.enabled = true;

            if (!even && placed.Count > 0)
            {
                var ws = new GUIStyle(EditorStyles.miniLabel) { normal = { textColor = Color.red } };
                GUILayout.Label("Count must be even!", ws);
            }
            GUILayout.Space(4);
            if (GUILayout.Button("Print to Console", GUILayout.Height(24))) PrintPos();

            EditorGUILayout.EndVertical();
        }

        private void DrawPresets()
        {
            var presets = new (string n, System.Func<List<TilePosition>> f)[]
            {
                ("Pyramid",   Levels.Layouts.Pyramid),   ("Diamond",  Levels.Layouts.Diamond),
                ("Turtle",    Levels.Layouts.Turtle),     ("Temple",   Levels.Layouts.Temple),
                ("Cross",     Levels.Layouts.Cross),      ("Dragon",   Levels.Layouts.Dragon),
                ("Flower",    Levels.Layouts.Flower),     ("Staircase",Levels.Layouts.Staircase),
                ("Boat",      Levels.Layouts.Boat),       ("Flat Grid",Levels.Layouts.FlatGrid),
            };
            for (int i = 0; i < presets.Length; i += 2)
            {
                EditorGUILayout.BeginHorizontal();
                for (int j = 0; j < 2 && i + j < presets.Length; j++)
                {
                    var (n, f) = presets[i + j];
                    if (GUILayout.Button(n, GUILayout.Height(22))) LoadPreset(f());
                }
                EditorGUILayout.EndHorizontal();
            }
        }

        private static void Section(string title)
        {
            GUILayout.Space(2);
            var s = new GUIStyle(EditorStyles.boldLabel) { fontSize = 11, normal = { textColor = new Color(0.85f, 0.75f, 0.30f) } };
            GUILayout.Label(title, s);
            EditorGUI.DrawRect(GUILayoutUtility.GetRect(PANEL_W - 16, 1f), new Color(0.85f, 0.75f, 0.30f, 0.3f));
            GUILayout.Space(4);
        }

        private static void Border(Rect r, Color c, float t = 1f)
        {
            EditorGUI.DrawRect(new Rect(r.x, r.y, r.width, t), c);
            EditorGUI.DrawRect(new Rect(r.x, r.yMax - t, r.width, t), c);
            EditorGUI.DrawRect(new Rect(r.x, r.y, t, r.height), c);
            EditorGUI.DrawRect(new Rect(r.xMax - t, r.y, t, r.height), c);
        }

        private void HandleInput()
        {
            var e = Event.current;
            if (!gridRect.Contains(e.mousePosition)) { hover = new(-1, -1); return; }
            float sx = gridRect.x + 10, sy = gridRect.y + 10;
            int col = Mathf.FloorToInt((e.mousePosition.x - sx) / (CELL + GAP));
            int row = Mathf.FloorToInt((e.mousePosition.y - sy) / (CELL + GAP));
            if (col < 0 || col >= COLS || row < 0 || row >= ROWS) { hover = new(-1, -1); return; }
            hover = new(col, row);
            if (e.type is EventType.MouseDown or EventType.MouseDrag)
            {
                var key = new Vector3Int(col, row, activeZ);
                if (e.button == 0) placed.Add(key);
                else if (e.button == 1) for (int z = 0; z < MAX_Z; z++) placed.Remove(new(col, row, z));
                e.Use();
            }
        }

        private void LoadPreset(List<TilePosition> list)
        {
            placed.Clear();
            foreach (var p in list) placed.Add(new(p.x, p.y, p.z));
        }

        private void MirrorH()
        {
            var copy = new List<Vector3Int>(placed);
            int mx = 0; foreach (var p in copy) if (p.x > mx) mx = p.x;
            foreach (var p in copy) placed.Add(new(mx - p.x, p.y, p.z));
        }

        private void FillRect(int x, int y, int w, int h, int z)
        {
            for (int ry = y; ry < y + h; ry++) for (int rx = x; rx < x + w; rx++) placed.Add(new(rx, ry, z));
        }

        private void SaveLevel()
        {
            if (!Directory.Exists(savePath)) Directory.CreateDirectory(savePath);
            string path = Path.Combine(savePath, $"Level_{levelNum:D3}_{levelName.Replace(" ", "_")}.asset");
            var asset = ScriptableObject.CreateInstance<LevelDataSO>();
            asset.levelNumber = levelNum; asset.levelName = levelName;
            asset.difficulty = (LevelDataSO.Difficulty)difficulty;
            asset.coinsOnComplete = coins;
            asset.tilePositions = new();
            foreach (var p in placed) asset.tilePositions.Add(new(p.x, p.y, p.z));
            AssetDatabase.CreateAsset(asset, path);
            AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
            Selection.activeObject = asset;
            EditorUtility.DisplayDialog("Saved!", $"Level_{levelNum:D3} → {path}\n{placed.Count} tiles", "OK");
            levelNum++;
        }

        private void PrintPos()
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"// Level {levelNum} — {levelName}");
            sb.AppendLine("new List<TilePosition> {");
            foreach (var p in placed) sb.AppendLine($"    P({p.x},{p.y},{p.z}),");
            sb.AppendLine("};");
            Debug.Log(sb.ToString());
        }
    }
}
#endif
