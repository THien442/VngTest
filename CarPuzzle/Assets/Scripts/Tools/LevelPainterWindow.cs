using System.Collections.Generic;
using System.IO;
using System.Linq;
using CarMatch.Core;
using CarMatch.Data;
using UnityEditor;
using UnityEngine;

namespace CarMatch.Tools
{
    /// <summary>Click-to-draw editor for a level's shape: walls, road, cars, "?" boxes and tunnels.
    /// Colors and difficulty are set in the Difficulty Tuner; order and targets in the Ladder window.</summary>
    public sealed class LevelPainterWindow : EditorWindow
    {
        private const string Title = "Level Painter";
        private const string LevelsFolder = "Assets/Resources/Levels";
        private const float SideWidth = 230f;
        private const float InfoWidth = 330f;

        private static readonly Color[] CarTints =
        {
            new Color(0.94f, 0.27f, 0.27f), new Color(0.13f, 0.77f, 0.37f), new Color(0.23f, 0.51f, 0.96f),
            new Color(0.92f, 0.70f, 0.03f), new Color(0.98f, 0.45f, 0.09f), new Color(0.66f, 0.33f, 0.97f)
        };
        private static readonly Color Road = new Color(0.90f, 0.92f, 0.95f);
        private static readonly Color RoadEdge = new Color(0.55f, 0.60f, 0.68f);
        private static readonly Color Wall = new Color(0.13f, 0.15f, 0.20f);
        private static readonly Color WallHatch = new Color(0.36f, 0.40f, 0.48f);
        private static readonly Color TunnelBody = new Color(0.20f, 0.24f, 0.30f);
        private static readonly Color CarBlue = new Color(0.30f, 0.52f, 0.85f);
        private static readonly Color BoxBrown = new Color(0.65f, 0.40f, 0.17f);
        private static readonly Color Exit = new Color(0.58f, 0.64f, 0.72f);
        private static readonly Color ErrorRed = new Color(0.86f, 0.15f, 0.15f);
        private static readonly Color HoverTint = new Color(1f, 1f, 1f, 0.25f);
        private static readonly Color ActiveTool = new Color(0.35f, 0.75f, 1f);

        private static readonly (char ch, string label, string tip)[] Tools =
        {
            ('.', "Road", "Empty road: cars can drive over it"),
            ('C', "Car", "Car (blue = no color yet; C1 colors it later)"),
            ('?', "Box ?", "Mystery box (brown, ?): hides its car's color"),
            ('#', "Wall", "Wall / outside the lot: nothing can enter"),
            ('^', "Tunnel ↑", "Tunnel, mouth facing up"),
            ('v', "Tunnel ↓", "Tunnel, mouth facing down"),
            ('<', "Tunnel ←", "Tunnel, mouth facing left"),
            ('>', "Tunnel →", "Tunnel, mouth facing right"),
        };

        private LevelLadder ladder;
        [SerializeField] private LevelData level;      // the asset on disk: only Save writes to it
        [SerializeField] private string draftJson;      // the working copy survives script reloads here
        private LevelData draft;                         // the working copy everything draws and paints on
        [SerializeField] private char tool = 'C';
        [SerializeField] private int tunnelCars = 3;
        private int newRows, newCols;
        private Vector2 infoScroll, boardScroll;
        private bool painting;
        private char strokeTool;
        private int strokeGroup;
        private (int r, int c) hover = (-1, -1);
        private GUIStyle center, bigBold, cellLabel;

        [MenuItem("CarMatch/Level Design/2 Level Painter", priority = 2)]
        public static void Open()
        {
            var window = GetWindow<LevelPainterWindow>(Title);
            window.minSize = new Vector2(1000, 560);
        }

        public static void Open(LevelData level)
        {
            Open();
            GetWindow<LevelPainterWindow>(Title).Select(level);
        }

        private void OnEnable()
        {
            ladder = LevelLadder.Load();
            if (level == null && ladder != null && ladder.Count > 0) level = ladder[0].level;
            LoadDraft(!string.IsNullOrEmpty(draftJson));
            SyncSize();
            Undo.undoRedoPerformed += OnUndoRedo;
            wantsMouseMove = true;
        }

        private void OnDisable()
        {
            Undo.undoRedoPerformed -= OnUndoRedo;
            if (draft != null) { Undo.ClearUndo(draft); DestroyImmediate(draft); }
        }

        private void OnUndoRedo()
        {
            Persist();
            SyncSize();
            Repaint();
        }

        // ── Working copy: nothing touches the asset until Save ────────────────

        /// <summary>Builds the working copy from the asset, or (after a script reload) from the saved draft text.</summary>
        private void LoadDraft(bool fromJson)
        {
            if (draft != null) { Undo.ClearUndo(draft); DestroyImmediate(draft); }
            draft = null;
            if (level == null) { draftJson = null; return; }
            draft = CreateInstance<LevelData>();
            draft.hideFlags = HideFlags.HideAndDontSave;
            draft.name = level.name;
            if (fromJson) JsonUtility.FromJsonOverwrite(draftJson, draft);
            else
            {
                draft.grid = (string[])level.grid.Clone();
                draft.colors = (string[])level.colors.Clone();
                draft.tunnels = CloneTunnels(level.tunnels);
            }
            Persist();
        }

        private static TunnelData[] CloneTunnels(TunnelData[] t) =>
            (t ?? new TunnelData[0]).Where(x => x != null).Select(x => new TunnelData(x.row, x.col, x.colors)).ToArray();

        private void Persist()
        {
            if (draft == null) return;
            draftJson = JsonUtility.ToJson(draft);
            hasUnsavedChanges = Dirty;
            saveChangesMessage = Dirty ? $"{level.name} has unsaved changes. Save them?" : "";
        }

        private static string Key(LevelData l) =>
            string.Join("|", l.grid ?? new string[0]) + "/" + string.Join("|", l.colors ?? new string[0]) + "/" +
            string.Join("|", (l.tunnels ?? new TunnelData[0]).Where(t => t != null).Select(t => $"{t.row},{t.col},{t.colors}"));

        private bool Dirty => level != null && draft != null && Key(level) != Key(draft);

        public override void SaveChanges()
        {
            Save();
            base.SaveChanges();
        }

        public override void DiscardChanges()
        {
            LoadDraft(false);
            SyncSize();
            base.DiscardChanges();
        }

        private void Save()
        {
            if (!Dirty) return;
            LevelBackup.Snapshot($"before-save-{level.name}");
            level.grid = (string[])draft.grid.Clone();
            level.colors = (string[])draft.colors.Clone();
            level.tunnels = CloneTunnels(draft.tunnels);
            EditorUtility.SetDirty(level);
            AssetDatabase.SaveAssetIfDirty(level);
            Persist();
            Debug.Log($"{Title}: saved {level.name}");
            Repaint();
        }

        private void Revert()
        {
            if (!Dirty) return;
            if (!EditorUtility.DisplayDialog(Title, $"Throw away the unsaved changes to {level.name}?", "Discard", "Keep editing")) return;
            LoadDraft(false);
            SyncSize();
            Repaint();
        }

        /// <summary>True when it is fine to switch away from the current level.</summary>
        private bool ConfirmLeave()
        {
            if (!Dirty) return true;
            int choice = EditorUtility.DisplayDialogComplex(Title, $"{level.name} has unsaved changes.", "Save", "Discard", "Cancel");
            if (choice == 2) return false;
            if (choice == 0) Save();
            return true;
        }

        private int Rows => draft != null && draft.grid != null ? draft.grid.Length : 0;
        private int Cols => Rows > 0 && draft.grid[0] != null ? draft.grid[0].Length : 0;
        private int LadderIndex => ladder == null || level == null ? -1 : ladder.entries.FindIndex(e => e.level == level);

        private void SyncSize()
        {
            newRows = Mathf.Max(1, Rows);
            newCols = Mathf.Max(1, Cols);
        }

        private void OnGUI()
        {
            center ??= new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.MiddleCenter };
            bigBold ??= new GUIStyle(EditorStyles.boldLabel) { fontSize = 13 };
            cellLabel ??= new GUIStyle(EditorStyles.boldLabel) { alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.white } };

            DrawToolbar();
            if (level == null || draft == null)
            {
                EditorGUILayout.HelpBox("Pick a level from the ladder, drop a LevelData asset in the field, or press \"New level\".", MessageType.Info);
                return;
            }
            if (Rows == 0 || Cols == 0)
            {
                EditorGUILayout.HelpBox("This level has an empty grid. Set a size on the left and press Resize.", MessageType.Warning);
            }

            var errors = Rows > 0 ? BoardParser.Validate(draft.grid, null, draft.tunnels) : new List<BoardError>();
            EditorGUILayout.BeginHorizontal(GUILayout.ExpandHeight(true));
            DrawToolPanel();
            DrawBoard(errors);
            DrawInfoPanel(errors);
            EditorGUILayout.EndHorizontal();
        }

        // ── Toolbar ────────────────────────────────────────────────────────────

        private void DrawToolbar()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            if (ladder != null)
            {
                var names = new List<string>();
                for (int i = 0; i < ladder.Count; i++)
                    names.Add($"Level {i + 1}" + (ladder[i].level != null ? $" ({ladder[i].level.name})" : " (empty)"));
                names.Add("— not in ladder —");
                int current = LadderIndex < 0 ? ladder.Count : LadderIndex;
                int next = EditorGUILayout.Popup(current, names.ToArray(), EditorStyles.toolbarPopup, GUILayout.Width(190));
                if (next != current && next < ladder.Count) Select(ladder[next].level);
            }
            var picked = (LevelData)EditorGUILayout.ObjectField(level, typeof(LevelData), false, GUILayout.Width(200));
            if (picked != level) Select(picked);

            if (GUILayout.Button("New level", EditorStyles.toolbarButton, GUILayout.Width(80)) && ConfirmLeave()) CreateLevel();
            using (new EditorGUI.DisabledScope(level == null || ladder == null || LadderIndex >= 0 || Dirty))
                if (GUILayout.Button("Add to ladder", EditorStyles.toolbarButton, GUILayout.Width(95))) AddToLadder();
            GUILayout.FlexibleSpace();
            bool dirty = Dirty;
            if (dirty)
            {
                var old = GUI.color;
                GUI.color = new Color(1f, 0.75f, 0.3f);
                GUILayout.Label("● unsaved", EditorStyles.miniLabel, GUILayout.Width(60));
                GUI.color = old;
            }
            using (new EditorGUI.DisabledScope(!dirty))
            {
                if (GUILayout.Button(new GUIContent("Save", "Write this level to its asset (a backup is taken first)"),
                                     EditorStyles.toolbarButton, GUILayout.Width(50))) Save();
                if (GUILayout.Button(new GUIContent("Revert", "Throw away unsaved changes"),
                                     EditorStyles.toolbarButton, GUILayout.Width(50))) Revert();
            }
            if (GUILayout.Button(new GUIContent("Backups…", "Restore an earlier copy of a level or the ladder"),
                                 EditorStyles.toolbarButton, GUILayout.Width(70))) LevelBackupWindow.Open();
            using (new EditorGUI.DisabledScope(level == null))
                if (GUILayout.Button("Ping asset", EditorStyles.toolbarButton, GUILayout.Width(75))) EditorGUIUtility.PingObject(level);
            EditorGUILayout.EndHorizontal();
        }

        private void Select(LevelData next)
        {
            if (next != level && !ConfirmLeave()) return;
            level = next;
            LoadDraft(false);
            SyncSize();
            GUI.FocusControl(null);
        }

        private void CreateLevel()
        {
            Directory.CreateDirectory(LevelsFolder);
            // Next number after every LevelNN in the folder and its subfolders, so a moved level never gets reused.
            int n = 1 + Directory.GetFiles(LevelsFolder, "Level*.asset", SearchOption.AllDirectories)
                                 .Select(f => int.TryParse(Path.GetFileNameWithoutExtension(f).Substring(5), out int k) ? k : 0)
                                 .DefaultIfEmpty(0).Max();
            string path = $"{LevelsFolder}/Level{n:00}.asset";
            var asset = CreateInstance<LevelData>();
            asset.grid = LevelPainter.NewGrid(7, 6);
            asset.colors = new string[0];
            asset.tunnels = new TunnelData[0];
            AssetDatabase.CreateAsset(asset, path);
            AssetDatabase.SaveAssets();
            Debug.Log($"{Title}: created {path}");
            Select(asset);
        }

        private void AddToLadder()
        {
            LadderWindow.Add(ladder, level);
        }

        // ── Left: brushes and size ─────────────────────────────────────────────

        private void DrawToolPanel()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox, GUILayout.Width(SideWidth), GUILayout.ExpandHeight(true));
            GUILayout.Label("① Brush", bigBold);
            for (int i = 0; i < Tools.Length; i += 2)
            {
                EditorGUILayout.BeginHorizontal();
                ToolButton(Tools[i]);
                ToolButton(Tools[i + 1]);
                EditorGUILayout.EndHorizontal();
            }
            using (new EditorGUI.DisabledScope(!BoardParser.IsTunnelChar(tool)))
            {
                EditorGUIUtility.labelWidth = 90;
                tunnelCars = EditorGUILayout.IntSlider("Cars in tunnel", tunnelCars, 1, LevelPainter.MaxTunnelCars);
                EditorGUIUtility.labelWidth = 0;
            }
            EditorGUILayout.HelpBox("Left drag: paint · Right drag: road (erase)\nClick a tunnel with a tunnel brush to change its direction / car count.\nCtrl+Z undoes a stroke. Nothing is written until Save.", MessageType.None);

            GUILayout.Space(8);
            GUILayout.Label("② Size", bigBold);
            EditorGUIUtility.labelWidth = 40;
            EditorGUILayout.BeginHorizontal();
            newRows = Mathf.Clamp(EditorGUILayout.IntField("Rows", newRows), 1, LevelPainter.MaxSize);
            newCols = Mathf.Clamp(EditorGUILayout.IntField("Cols", newCols), 1, LevelPainter.MaxSize);
            EditorGUILayout.EndHorizontal();
            EditorGUIUtility.labelWidth = 0;
            using (new EditorGUI.DisabledScope(newRows == Rows && newCols == Cols))
                if (GUILayout.Button("Resize (keeps top-left, new cells = wall)"))
                {
                    var (g, t) = LevelPainter.Resize(draft.grid, draft.tunnels, newRows, newCols);
                    ApplyShape(g, t, "Resize level");
                }
            EditorGUILayout.BeginHorizontal();
            using (new EditorGUI.DisabledScope(Rows == 0))
            {
                if (GUILayout.Button("Mirror ↔"))
                    ApplyShape(LevelPainter.Mirror(draft.grid), LevelPainter.MirrorTunnels(draft.tunnels, Cols), "Mirror level");
                if (GUILayout.Button("Fill road") &&
                    EditorUtility.DisplayDialog(Title, $"Replace every cell of {draft.name} with road?", "Fill", "Cancel"))
                    ApplyShape(LevelPainter.NewGrid(Rows, Cols), new TunnelData[0], "Fill level");
            }
            EditorGUILayout.EndHorizontal();
            GUILayout.Label($"Max {LevelPainter.MaxSize}×{LevelPainter.MaxSize}. Cars leave through the bottom (EXIT).",
                            EditorStyles.wordWrappedMiniLabel);
            EditorGUILayout.EndVertical();
        }

        private void ToolButton((char ch, string label, string tip) t)
        {
            var old = GUI.backgroundColor;
            if (tool == t.ch) GUI.backgroundColor = ActiveTool;
            if (GUILayout.Button(new GUIContent("      " + t.label, t.tip), GUILayout.Height(26))) tool = t.ch;
            GUI.backgroundColor = old;
            // Swatch drawn exactly as the board draws this cell, so the button and the board match.
            var last = GUILayoutUtility.GetLastRect();
            var sw = new Rect(last.x + 5, last.y + 5, 16, 16);
            if (Event.current.type != EventType.Repaint) return;
            switch (t.ch)
            {
                case '.': EditorGUI.DrawRect(sw, RoadEdge); EditorGUI.DrawRect(new Rect(sw.x + 1, sw.y + 1, 14, 14), Road);
                          EditorGUI.DrawRect(new Rect(sw.x + 6, sw.y + 6, 4, 4), RoadEdge); break;
                case 'C': EditorGUI.DrawRect(sw, CarBlue); break;
                case '?': EditorGUI.DrawRect(sw, BoxBrown); break;
                case '#': EditorGUI.DrawRect(sw, Wall); DrawHatch(sw); break;
                default: EditorGUI.DrawRect(sw, TunnelBody); break;
            }
        }

        // ── Center: the board ──────────────────────────────────────────────────

        private void DrawBoard(List<BoardError> errors)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
            GUILayout.Label($"③ {draft.name}  ({Rows}×{Cols})" + (hover.r >= 0 ? $"   cell ({hover.r},{hover.c})" : ""), bigBold);
            boardScroll = EditorGUILayout.BeginScrollView(boardScroll);
            int rows = Rows, cols = Cols;
            float cell = Mathf.Clamp(Mathf.Min((position.width - SideWidth - InfoWidth - 60) / Mathf.Max(1, cols),
                                               (position.height - 120) / Mathf.Max(1, rows + 1)), 24f, 56f);
            var area = GUILayoutUtility.GetRect(cols * cell, rows * cell + cell * 0.6f, GUILayout.ExpandWidth(false));
            var bad = new HashSet<(int, int)>(errors.Where(e => e.row >= 0 && e.col >= 0).Select(e => (e.row, e.col)));
            bool colored = LevelPainter.IsColored(draft.grid, draft.colors, draft.tunnels);

            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                {
                    var rect = new Rect(area.x + c * cell, area.y + r * cell, cell, cell);
                    DrawCell(rect, r, c, colored);
                    if (bad.Contains((r, c))) DrawOutline(rect, ErrorRed, 3);
                    if (hover == (r, c)) EditorGUI.DrawRect(rect, HoverTint);
                }
            var exitRect = new Rect(area.x, area.y + rows * cell + 2, cols * cell, cell * 0.6f - 2);
            EditorGUI.DrawRect(exitRect, Exit);
            GUI.Label(exitRect, "EXIT ↓", center);

            HandleMouse(area, cell, rows, cols);
            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();
        }

        private void DrawCell(Rect rect, int r, int c, bool colored)
        {
            char ch = draft.grid[r] != null && c < draft.grid[r].Length ? draft.grid[r][c] : '#';
            var inner = new Rect(rect.x + 1, rect.y + 1, rect.width - 2, rect.height - 2);
            if (ch == '#')
            {
                EditorGUI.DrawRect(rect, Wall);
                DrawHatch(rect);
                return;
            }
            EditorGUI.DrawRect(inner, RoadEdge);
            EditorGUI.DrawRect(new Rect(inner.x + 1, inner.y + 1, inner.width - 2, inner.height - 2), Road);
            if (ch == '.')
            {
                float d = Mathf.Max(4f, inner.width * 0.14f);
                EditorGUI.DrawRect(new Rect(inner.center.x - d / 2, inner.center.y - d / 2, d, d), RoadEdge);
                return;
            }
            if (BoardParser.IsTunnelChar(ch))
            {
                EditorGUI.DrawRect(inner, TunnelBody);
                var t = draft.tunnels?.FirstOrDefault(x => x != null && x.row == r && x.col == c);
                if (t != null && colored && !string.IsNullOrEmpty(t.colors) && CarColors.TryParse(t.colors[0], out var first))
                    EditorGUI.DrawRect(new Rect(inner.x + 4, inner.y + 4, inner.width - 8, inner.height * 0.25f), CarTints[(int)first]);
                string arrow = ch == '^' ? "↑" : ch == 'v' ? "↓" : ch == '<' ? "←" : "→";
                GUI.Label(inner, $"{arrow}{t?.colors?.Length ?? 0}", cellLabel);
                return;
            }
            if (!LevelPainter.IsCarChar(ch)) return;
            var body = new Rect(inner.x + 4, inner.y + 4, inner.width - 8, inner.height - 8);
            char colorCh = colored && r < draft.colors.Length && c < draft.colors[r].Length ? draft.colors[r][c] : '.';
            bool hasColor = CarColors.TryParse(colorCh, out var color);
            if (ch == '?')
            {
                // Box: brown crate with a big "?" (its color shows as the fill once colored).
                EditorGUI.DrawRect(body, BoxBrown);
                if (hasColor) EditorGUI.DrawRect(new Rect(body.x + 4, body.y + 4, body.width - 8, body.height - 8), CarTints[(int)color]);
                GUI.Label(body, "?", cellLabel);
            }
            else
            {
                // Car: blue block labelled Car until C1 gives it a color.
                EditorGUI.DrawRect(body, hasColor ? CarTints[(int)color] : CarBlue);
                if (!hasColor) GUI.Label(body, "Car", cellLabel);
            }
        }

        /// <summary>Diagonal stripes so a wall never looks like an empty cell.</summary>
        private static void DrawHatch(Rect r)
        {
            if (Event.current.type != EventType.Repaint) return;
            Handles.BeginGUI();
            Handles.color = WallHatch;
            float size = r.width, step = Mathf.Max(6f, size / 5f);
            for (float d = step; d < size * 2f; d += step)
            {
                var a = d <= size ? new Vector3(r.x + d, r.y) : new Vector3(r.xMax, r.y + d - size);
                var b = d <= size ? new Vector3(r.x, r.y + d) : new Vector3(r.x + d - size, r.yMax);
                Handles.DrawLine(a, b);
            }
            Handles.EndGUI();
        }

        private static void DrawOutline(Rect r, Color color, float w)
        {
            EditorGUI.DrawRect(new Rect(r.x, r.y, r.width, w), color);
            EditorGUI.DrawRect(new Rect(r.x, r.yMax - w, r.width, w), color);
            EditorGUI.DrawRect(new Rect(r.x, r.y, w, r.height), color);
            EditorGUI.DrawRect(new Rect(r.xMax - w, r.y, w, r.height), color);
        }

        private void HandleMouse(Rect area, float cell, int rows, int cols)
        {
            var e = Event.current;
            (int r, int c) at = (-1, -1);
            if (area.Contains(e.mousePosition))
            {
                int r = Mathf.FloorToInt((e.mousePosition.y - area.y) / cell);
                int c = Mathf.FloorToInt((e.mousePosition.x - area.x) / cell);
                if (r >= 0 && r < rows && c >= 0 && c < cols) at = (r, c);
            }
            if (e.type == EventType.MouseMove || e.type == EventType.MouseDrag)
            {
                if (at != hover)
                {
                    hover = at;
                    Repaint();
                }
            }

            switch (e.type)
            {
                case EventType.MouseDown when at.r >= 0 && (e.button == 0 || e.button == 1):
                    painting = true;
                    strokeTool = e.button == 1 ? '.' : tool;
                    Undo.IncrementCurrentGroup();
                    strokeGroup = Undo.GetCurrentGroup();
                    PaintCell(at.r, at.c, true);
                    e.Use();
                    break;
                case EventType.MouseDrag when painting:
                    if (at.r >= 0 && !BoardParser.IsTunnelChar(strokeTool)) PaintCell(at.r, at.c, false);
                    e.Use();
                    break;
                case EventType.MouseUp when painting:
                    painting = false;
                    Undo.CollapseUndoOperations(strokeGroup);
                    e.Use();
                    break;
            }
        }

        private void PaintCell(int r, int c, bool click)
        {
            if (draft.grid[r] == null || c >= draft.grid[r].Length) return;
            char current = draft.grid[r][c];
            if (current == strokeTool)
            {
                if (!BoardParser.IsTunnelChar(current) || !click) return;
                var existing = draft.tunnels?.FirstOrDefault(t => t != null && t.row == r && t.col == c);
                if (existing?.colors != null && existing.colors.Length == tunnelCars) return;
            }
            var (g, tunnels) = LevelPainter.Paint(draft.grid, draft.tunnels, r, c, strokeTool, tunnelCars);
            ApplyShape(g, tunnels, "Paint level");
        }

        /// <summary>Writes a new shape. Old colors no longer fit, so they are cleared (recolor with C1).</summary>
        private void ApplyShape(string[] grid, TunnelData[] tunnels, string undoName)
        {
            Undo.RecordObject(draft, undoName);
            draft.grid = grid;
            draft.tunnels = LevelPainter.Uncolor(tunnels);
            draft.colors = new string[0];
            Persist();
            SyncSize();
            Repaint();
        }

        // ── Right: checks and next step ──────────────────────────────────

        private void DrawInfoPanel(List<BoardError> errors)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox, GUILayout.Width(InfoWidth), GUILayout.ExpandHeight(true));
            infoScroll = EditorGUILayout.BeginScrollView(infoScroll);

            GUILayout.Label("④ Check (B1)", bigBold);
            int gridCars = 0, boxes = 0, tunnelCarsTotal = 0;
            for (int r = 0; r < Rows; r++)
                foreach (char ch in draft.grid[r])
                {
                    if (ch == 'C') gridCars++;
                    if (ch == '?') boxes++;
                }
            if (draft.tunnels != null)
                foreach (var t in draft.tunnels)
                    if (t?.colors != null) tunnelCarsTotal += t.colors.Length;
            int total = gridCars + boxes + tunnelCarsTotal;
            GUILayout.Label($"Cars {gridCars} · boxes {boxes} · in tunnels {tunnelCarsTotal}", EditorStyles.label);
            int missing = (3 - total % 3) % 3;
            GUILayout.Label($"Total {total}" + (missing == 0 ? " ✓ divisible by 3" : $" ✗ add {missing} or remove {total % 3}"),
                            EditorStyles.boldLabel);
            if (errors.Count == 0)
                EditorGUILayout.HelpBox("Shape is valid ✓", MessageType.Info);
            else
            {
                EditorGUILayout.HelpBox($"{errors.Count} error(s); red outline = cell with an error", MessageType.Error);
                foreach (var e in errors.Take(12))
                    GUILayout.Label("• " + e, EditorStyles.wordWrappedMiniLabel);
                if (errors.Count > 12) GUILayout.Label($"… {errors.Count - 12} more", EditorStyles.miniLabel);
            }

            GUILayout.Space(10);
            GUILayout.Label("⑤ Difficulty", bigBold);
            bool colored = LevelPainter.IsColored(draft.grid, draft.colors, draft.tunnels);
            GUILayout.Label(colored ? "Colored ✓ (shown on the board)" : "Not colored: the game cannot load this level yet.",
                            EditorStyles.wordWrappedLabel);
            int index = LadderIndex;
            if (index < 0)
            {
                EditorGUILayout.HelpBox("Not in the ladder. Press \"Add to ladder\" to give it a level number and targets.", MessageType.Warning);
            }
            else
            {
                var entry = ladder[index];
                GUILayout.Label($"Level {index + 1} · target {entry.colorCount} colors, win rate {entry.winRate:P0}", EditorStyles.label);
                if (Dirty)
                    EditorGUILayout.HelpBox("Unsaved shape changes. Save first: the Tuner reads the saved level.", MessageType.Warning);
                using (new EditorGUI.DisabledScope(errors.Count > 0 || Dirty))
                    if (GUILayout.Button("Color + measure in Difficulty Tuner →", GUILayout.Height(26))) DifficultyTunerWindow.Open(index);
                if (GUILayout.Button("Show in Ladder")) LadderWindow.Open();
            }

            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();
        }
    }
}
