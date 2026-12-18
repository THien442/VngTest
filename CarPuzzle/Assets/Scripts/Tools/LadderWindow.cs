using System.Collections.Generic;
using System.Linq;
using CarMatch.Data;
using UnityEditor;
using UnityEngine;

namespace CarMatch.Tools
{
    /// <summary>The game's level ladder in one table: order, targets, what each level measures, and what is wrong.
    /// Shapes are drawn in the Level Painter, colors are tuned in the Difficulty Tuner.</summary>
    public sealed class LadderWindow : EditorWindow
    {
        private const string Title = "Ladder";
        private const float OffTarget = 0.05f;   // measured win rate further than this from the target = warning

        private sealed class Measure
        {
            public string key;
            public int tray;          // tray size this was measured with
            public bool winnable;     // can be won with the game's tray
            public bool capReached;   // bot never won and the solver ran out of states: unknown
            public float mixed, random;
        }

        private LevelLadder ladder;
        private readonly Dictionary<LevelData, Measure> measures = new Dictionary<LevelData, Measure>();
        private LevelData toAdd;
        private Vector2 scroll;
        private GUIStyle red, yellow, green;

        [MenuItem("CarMatch/Level Design/1 Ladder", priority = 1)]
        public static void Open()
        {
            var window = GetWindow<LadderWindow>(Title);
            window.minSize = new Vector2(980, 300);
        }

        /// <summary>The game's tray size (GameConfig), so measures match what players get.</summary>
        private static int Tray
        {
            get
            {
                var config = GameConfig.Load();
                return config != null ? config.trayCapacity : WinRateMeter.DefaultTray;
            }
        }

        private void OnEnable()
        {
            ladder = LevelLadder.Load();
            Undo.undoRedoPerformed += Repaint;
        }

        private void OnDisable() => Undo.undoRedoPerformed -= Repaint;

        private static string Key(LevelData level) =>
            string.Join("|", level.grid ?? new string[0]) + "/" + string.Join("|", level.colors ?? new string[0]) + "/" +
            string.Join("|", (level.tunnels ?? new Core.TunnelData[0]).Select(t => $"{t.row},{t.col},{t.colors}"));

        private Measure Cached(LevelData level) =>
            level != null && measures.TryGetValue(level, out var m) && m.key == Key(level) && m.tray == Tray ? m : null;

        private void OnGUI()
        {
            red ??= new GUIStyle(EditorStyles.wordWrappedMiniLabel) { normal = { textColor = new Color(1f, 0.4f, 0.4f) } };
            yellow ??= new GUIStyle(EditorStyles.wordWrappedMiniLabel) { normal = { textColor = new Color(1f, 0.8f, 0.3f) } };
            green ??= new GUIStyle(EditorStyles.wordWrappedMiniLabel) { normal = { textColor = new Color(0.45f, 0.85f, 0.45f) } };

            if (ladder == null)
            {
                EditorGUILayout.HelpBox($"LevelLadder not found at Resources/{LevelLadder.ResourcePath}.", MessageType.Error);
                if (GUILayout.Button("Reload")) ladder = LevelLadder.Load();
                return;
            }

            DrawToolbar();
            DrawHeader();
            scroll = EditorGUILayout.BeginScrollView(scroll);
            for (int i = 0; i < ladder.Count; i++) DrawRow(i);
            EditorGUILayout.EndScrollView();
            DrawFooter();
        }

        private void DrawToolbar()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            GUILayout.Label($"{ladder.Count} levels · easiest first: win rate must not go up, colors must not go down",
                            EditorStyles.miniLabel);
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("Measure all", EditorStyles.toolbarButton, GUILayout.Width(90))) MeasureAll();
            if (GUILayout.Button("Ping ladder", EditorStyles.toolbarButton, GUILayout.Width(80))) EditorGUIUtility.PingObject(ladder);
            EditorGUILayout.EndHorizontal();
        }

        private static readonly (string name, float width)[] Columns =
        {
            ("#", 26), ("Level", 150), ("Cars", 38), ("Colors", 50), ("Target", 62),
            ("Win?", 40), ("Win (mixed)", 78), ("Random", 54), ("Status", 0), ("", 186)
        };

        private void DrawHeader()
        {
            EditorGUILayout.BeginHorizontal();
            foreach (var (name, width) in Columns)
                if (width > 0) GUILayout.Label(name, EditorStyles.boldLabel, GUILayout.Width(width));
                else GUILayout.Label(name, EditorStyles.boldLabel, GUILayout.ExpandWidth(true));
            EditorGUILayout.EndHorizontal();
        }

        private void DrawRow(int i)
        {
            var entry = ladder[i];
            var level = entry.level;
            var m = Cached(level);
            EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);

            GUILayout.Label((i + 1).ToString(), GUILayout.Width(Columns[0].width));
            using (new EditorGUI.DisabledScope(true))
                EditorGUILayout.ObjectField(level, typeof(LevelData), false, GUILayout.Width(Columns[1].width));
            GUILayout.Label(level != null ? level.CarCount.ToString() : "–", GUILayout.Width(Columns[2].width));

            EditorGUI.BeginChangeCheck();
            int colors = EditorGUILayout.IntField(entry.colorCount, GUILayout.Width(Columns[3].width));
            float target = EditorGUILayout.FloatField(Mathf.Round(entry.winRate * 1000f) / 10f, GUILayout.Width(Columns[4].width - 14));
            GUILayout.Label("%", GUILayout.Width(10));
            if (EditorGUI.EndChangeCheck())
            {
                LevelBackup.Snapshot("before-edit-ladder", 30);
                Undo.RecordObject(ladder, "Edit ladder targets");
                entry.colorCount = Mathf.Clamp(colors, 1, ColorAssigner.MaxColors);
                entry.winRate = Mathf.Clamp01(target / 100f);
                Save();
            }

            GUILayout.Label(m == null ? "?" : m.winnable ? "✓" : m.capReached ? "?" : "✗", GUILayout.Width(Columns[5].width));
            GUILayout.Label(m == null ? "?" : $"{m.mixed:P1}", GUILayout.Width(Columns[6].width));
            GUILayout.Label(m == null ? "?" : $"{m.random:P0}", GUILayout.Width(Columns[7].width));

            var (text, style) = Status(i, m);
            GUILayout.Label(text, style, GUILayout.ExpandWidth(true));

            using (new EditorGUI.DisabledScope(i == 0))
                if (GUILayout.Button("↑", GUILayout.Width(22))) Move(i, -1);
            using (new EditorGUI.DisabledScope(i == ladder.Count - 1))
                if (GUILayout.Button("↓", GUILayout.Width(22))) Move(i, +1);
            using (new EditorGUI.DisabledScope(level == null))
            {
                if (GUILayout.Button(new GUIContent("Paint", "Open the shape in the Level Painter"), GUILayout.Width(44)))
                    LevelPainterWindow.Open(level);
                if (GUILayout.Button(new GUIContent("Tune", "Color it for its target in the Difficulty Tuner"), GUILayout.Width(42)))
                    DifficultyTunerWindow.Open(i);
            }
            if (GUILayout.Button(new GUIContent("✕", "Remove from the ladder (the level asset is kept)"), GUILayout.Width(24)))
                Remove(i);
            EditorGUILayout.EndHorizontal();
        }

        /// <summary>Worst problem first: red = the game can't use it, yellow = it breaks the difficulty curve.</summary>
        private (string, GUIStyle) Status(int i, Measure m)
        {
            var entry = ladder[i];
            var level = entry.level;
            if (level == null) return ("Missing level asset", red);
            if (!LevelPainter.IsColored(level.grid, level.colors, level.tunnels)) return ("Not colored → Tune", red);
            var errors = level.Validate();
            if (errors.Count > 0) return ($"B1: {errors.Count} error(s) → Paint", red);
            if (m != null && !m.winnable)
                return (m.capReached ? "Solver hit its state cap" : $"Not solvable with a tray of {Tray}", red);

            var notes = new List<string>();
            if (i > 0)
            {
                var prev = ladder[i - 1];
                if (entry.winRate > prev.winRate + 1e-4f) notes.Add($"target easier than level {i}");
                if (entry.colorCount < prev.colorCount) notes.Add($"fewer colors than level {i}");
                var prevM = Cached(prev.level);
                if (m != null && prevM != null && m.mixed > prevM.mixed + 1e-4f) notes.Add($"measured easier than level {i}");
            }
            if (m != null && Mathf.Abs(m.mixed - entry.winRate) > OffTarget) notes.Add("off target → Tune");
            if (notes.Count > 0) return (string.Join(" · ", notes), yellow);
            return (m == null ? "Not measured" : "OK ✓", m == null ? EditorStyles.wordWrappedMiniLabel : green);
        }

        private void DrawFooter()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
            toAdd = (LevelData)EditorGUILayout.ObjectField("Add level", toAdd, typeof(LevelData), false, GUILayout.Width(360));
            bool already = toAdd != null && ladder.entries.Any(e => e.level == toAdd);
            using (new EditorGUI.DisabledScope(toAdd == null || already))
                if (GUILayout.Button(already ? "Already in ladder" : "Add to end", GUILayout.Width(120))) Add(toAdd);
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("New level in Painter…", GUILayout.Width(150))) LevelPainterWindow.Open();
            EditorGUILayout.EndHorizontal();
        }

        // ── Edits ──────────────────────────────────────────────────────────────

        private void Save()
        {
            EditorUtility.SetDirty(ladder);
            AssetDatabase.SaveAssetIfDirty(ladder);
        }

        private void Move(int i, int step)
        {
            LevelBackup.Snapshot("before-reorder-ladder", 30);
            Undo.RecordObject(ladder, "Reorder ladder");
            var e = ladder.entries[i];
            ladder.entries.RemoveAt(i);
            ladder.entries.Insert(i + step, e);
            Save();
        }

        private void Remove(int i)
        {
            var level = ladder[i].level;
            string name = level != null ? level.name : "empty slot";
            if (!EditorUtility.DisplayDialog(Title, $"Remove level {i + 1} ({name}) from the ladder?\nThe level asset itself is kept.",
                                             "Remove", "Cancel")) return;
            LevelBackup.Snapshot("before-remove-from-ladder");
            Undo.RecordObject(ladder, "Remove level from ladder");
            ladder.entries.RemoveAt(i);
            Save();
        }

        /// <summary>Adds a level at the end. Targets start one step harder than the current last level.</summary>
        public static void Add(LevelLadder ladder, LevelData level)
        {
            var last = ladder.Count > 0 ? ladder[ladder.Count - 1] : null;
            int colors = Mathf.Clamp(last != null ? last.colorCount : 3, 1, Mathf.Max(1, level.CarCount / 3));
            float rate = last != null ? Mathf.Max(0.05f, last.winRate - 0.05f) : 1f;
            LevelBackup.Snapshot("before-add-to-ladder");
            Undo.RecordObject(ladder, "Add level to ladder");
            ladder.entries.Add(new LadderEntry { level = level, colorCount = colors, winRate = rate });
            EditorUtility.SetDirty(ladder);
            AssetDatabase.SaveAssetIfDirty(ladder);
            Debug.Log($"{Title}: added {level.name} as level {ladder.Count} ({colors} colors, target {rate:P0})");
        }

        private void Add(LevelData level)
        {
            Add(ladder, level);
            toAdd = null;
        }

        // ── Measuring ──────────────────────────────────────────────────────────

        private void MeasureAll()
        {
            try
            {
                for (int i = 0; i < ladder.Count; i++)
                {
                    var level = ladder[i].level;
                    EditorUtility.DisplayProgressBar(Title, $"Level {i + 1}", (float)i / ladder.Count);
                    if (level == null || level.Validate().Count > 0) continue;
                    int tray = Tray;
                    float mixed = WinRateMeter.WinRate(level.CreateSession, BotProfile.Mixed, tray: tray);
                    float random = WinRateMeter.WinRate(level.CreateSession, BotProfile.Random, tray: tray);
                    // Any bot win is a winning order; the solver is only asked when no bot ever won.
                    var outcome = mixed > 0f || random > 0f ? SolveOutcome.Won : DifficultyMeter.Winnable(level, tray);
                    measures[level] = new Measure
                    {
                        key = Key(level),
                        tray = tray,
                        winnable = outcome == SolveOutcome.Won,
                        capReached = outcome == SolveOutcome.StateCapReached,
                        mixed = mixed,
                        random = random
                    };
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }
    }
}
