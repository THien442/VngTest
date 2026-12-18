using System;
using System.Collections.Generic;
using System.Linq;
using CarMatch.Core;
using CarMatch.Data;
using UnityEditor;
using UnityEngine;

namespace CarMatch.Tools
{
    public sealed class DifficultyTunerWindow : EditorWindow
    {
        private const float ListWidth = 330f;
        private const float ChartWidth = 340f;
        private const float RowHeight = 20f;

        private static readonly Color[] CarTints =
        {
            new Color(0.94f, 0.27f, 0.27f), new Color(0.13f, 0.77f, 0.37f), new Color(0.23f, 0.51f, 0.96f),
            new Color(0.92f, 0.70f, 0.03f), new Color(0.98f, 0.45f, 0.09f), new Color(0.66f, 0.33f, 0.97f)
        };
        private static readonly Color Road = new Color(0.80f, 0.83f, 0.87f);
        private static readonly Color Wall = new Color(0.28f, 0.33f, 0.41f);
        private static readonly Color Exit = new Color(0.58f, 0.64f, 0.72f);
        private static readonly Color Target = new Color(0.09f, 0.64f, 0.29f);
        private static readonly Color Highlight = new Color(0.86f, 0.15f, 0.15f);
        private static readonly Color Selected = new Color(0.24f, 0.49f, 0.91f, 0.35f);

        private LevelLadder ladder;
        [SerializeField] private string ladderPath;
        private readonly Dictionary<int, (SolveOutcome outcome, float rate)> assetStats = new Dictionary<int, (SolveOutcome, float)>();
        private int levelIndex;
        private readonly Dictionary<int, ColorSearchResult> results = new Dictionary<int, ColorSearchResult>();
        private bool onlyWinnable = true;
        private int selectedSeed = -1;
        private ColorAssignment preview;
        private SolveOutcome selectedOutcome = SolveOutcome.Lost;

        private static string OutcomeText(SolveOutcome o) =>
            o == SolveOutcome.Won ? "Winnable" : o == SolveOutcome.Lost ? "NOT winnable" : "Undecided (solver hit its state cap)";
        private float selectedRate = float.NaN;
        private int seedInput;
        private int tries = ColorAssigner.DefaultTries;
        private int games = WinRateMeter.DefaultGames;
        /// <summary>GameConfig.trayCapacity, read every time so a changed config is never mixed with old results.</summary>
        private static int tray
        {
            get
            {
                var config = GameConfig.Load();
                return config != null ? config.trayCapacity : WinRateMeter.DefaultTray;
            }
        }

        private int assetStatsTray = -1;
        private const int MinGames = 50, MaxGames = 10000;
        // Pref keys keep the old "ColoringTuner" name so saved settings survive the rename.
        private const string GamesPref = "CarMatch.ColoringTuner.Games";
        private readonly Dictionary<int, int> searchedGames = new Dictionary<int, int>();
        private readonly Dictionary<int, int> searchedTray = new Dictionary<int, int>();
        private const int MaxTries = 2000;
        private readonly Dictionary<int, LadderEntry> drafts = new Dictionary<int, LadderEntry>();
        private readonly Dictionary<int, (int colors, float rate)> searchedWith = new Dictionary<int, (int, float)>();
        private Vector2 listScroll;
        private Vector2 boardScroll;
        private GUIStyle center;
        private GUIStyle bigBold;

        private const string Title = "Difficulty Tuner";
        private const string KeepResultsPref = "CarMatch.ColoringTuner.KeepResults";

        // 2: outcomes keep Lost and StateCapReached apart, and runs remember their tray size.
        private const int DataVersion = 2;

        [Serializable]
        private sealed class SavedRun
        {
            public int version;      // DataVersion when saved; other versions are dropped on load
            public int tray;         // tray size the seeds were measured with
            public string ladder;
            public int level;
            public int games = WinRateMeter.DefaultGames;
            public int colors;
            public float rate;
            public int bestSeed = -1;
            public int[] seeds;
            public bool[] winnable;
            public int[] outcomes;   // SolveOutcome per seed; older saves only have `winnable`
            public float[] rates;
        }

        [SerializeField] private List<SavedRun> savedRuns = new List<SavedRun>();
        private bool keepResults;

        [MenuItem("CarMatch/Level Design/3 Difficulty Tuner", priority = 3)]
        public static void Open()
        {
            var window = GetWindow<DifficultyTunerWindow>(Title);
            window.minSize = new Vector2(1100, 600);
        }

        public static void Open(int levelIndex)
        {
            Open();
            var window = GetWindow<DifficultyTunerWindow>(Title);
            var game = LevelLadder.Load();
            if (game != null && window.ladder != game) window.SwitchLadder(game);
            if (window.ladder == null || levelIndex < 0 || levelIndex >= window.ladder.Count) return;
            window.levelIndex = levelIndex;
            window.drafts.Remove(levelIndex);
            window.SelectSeed(-1);
        }

        private void OnEnable()
        {
            ladder = LevelLadder.Load();
            ladderPath = ladder != null ? AssetDatabase.GetAssetPath(ladder) : null;
            if (ladder != null && levelIndex >= ladder.Count) levelIndex = 0;
            keepResults = EditorPrefs.GetBool(KeepResultsPref, true);
            games = Mathf.Clamp(EditorPrefs.GetInt(GamesPref, WinRateMeter.DefaultGames), MinGames, MaxGames);
            if (keepResults) RestoreRuns();
            else savedRuns.Clear();
            if (selectedSeed >= 0 && ladder != null) SelectSeed(selectedSeed);
        }

        private void RestoreRuns()
        {
            if (ladder == null) return;
            foreach (var run in savedRuns)
            {
                if (run.ladder != ladderPath) continue;
                if (run.version != DataVersion || run.tray != tray) continue;
                if (run.level < 0 || run.level >= ladder.Count || ladder[run.level].level == null) continue;
                var level = ladder[run.level].level;
                var trials = new List<ColorTrial>(run.seeds.Length);
                ColorTrial bestTrial = default;
                for (int i = 0; i < run.seeds.Length; i++)
                {
                    SolveOutcome outcome;
                    if (run.outcomes != null && i < run.outcomes.Length) outcome = (SolveOutcome)run.outcomes[i];
                    else outcome = run.winnable != null && i < run.winnable.Length && run.winnable[i]
                        ? SolveOutcome.Won : SolveOutcome.Lost;
                    var trial = new ColorTrial(run.seeds[i], outcome, run.rates[i]);
                    trials.Add(trial);
                    if (trial.seed == run.bestSeed) bestTrial = trial;
                }
                var best = run.bestSeed >= 0 ? ColorAssigner.Assign(level.grid, level.tunnels, run.colors, run.bestSeed) : null;
                results[run.level] = new ColorSearchResult(best, bestTrial, trials);
                searchedWith[run.level] = (run.colors, run.rate);
                searchedGames[run.level] = run.games;
                searchedTray[run.level] = run.tray;
            }
        }

        private void SaveRun(int level, int colors, float rate, ColorSearchResult result)
        {
            savedRuns.RemoveAll(r => r.level == level && r.ladder == ladderPath);
            if (!keepResults) return;
            savedRuns.Add(new SavedRun
            {
                version = DataVersion,
                tray = searchedTray.TryGetValue(level, out int tr) ? tr : tray,
                ladder = ladderPath,
                level = level,
                games = searchedGames.TryGetValue(level, out int g) ? g : games,
                colors = colors,
                rate = rate,
                bestSeed = result.Found ? result.best.seed : -1,
                seeds = result.trials.Select(t => t.seed).ToArray(),
                winnable = result.trials.Select(t => t.winnable).ToArray(),
                outcomes = result.trials.Select(t => (int)t.outcome).ToArray(),
                rates = result.trials.Select(t => t.winRate).ToArray()
            });
        }

        private LadderEntry Entry => ladder != null && levelIndex < ladder.Count ? ladder[levelIndex] : null;

        private ColorSearchResult Result => results.TryGetValue(levelIndex, out var r) ? r : null;

        private LadderEntry Draft
        {
            get
            {
                var entry = Entry;
                if (entry == null) return null;
                if (!drafts.TryGetValue(levelIndex, out var draft))
                {
                    draft = Copy(entry);
                    drafts[levelIndex] = draft;
                }
                return draft;
            }
        }

        private static LadderEntry Copy(LadderEntry e) =>
            new LadderEntry { level = e.level, colorCount = e.colorCount, winRate = e.winRate };

        private static bool SameTargets(LadderEntry a, LadderEntry b) =>
            a.colorCount == b.colorCount && Mathf.Approximately(a.winRate, b.winRate);

        private bool Stale
        {
            get
            {
                var draft = Draft;
                return Result != null && draft != null && searchedWith.TryGetValue(levelIndex, out var used) &&
                       (used.colors != draft.colorCount || !Mathf.Approximately(used.rate, draft.winRate) ||
                        (searchedGames.TryGetValue(levelIndex, out int g) && g != games) ||
                        (searchedTray.TryGetValue(levelIndex, out int st) && st != tray));
            }
        }

        private void OnGUI()
        {
            center ??= new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.MiddleCenter };
            bigBold ??= new GUIStyle(EditorStyles.boldLabel) { fontSize = 13 };
            if (ladder == null)
            {
                EditorGUILayout.HelpBox("LevelLadder not found in Resources.", MessageType.Error);
                if (GUILayout.Button("Reload")) SwitchLadder(LevelLadder.Load());
                return;
            }

            DrawToolbar();
            // if (ladderPath != null && !ladderPath.Contains("/Resources/"))
            //     EditorGUILayout.HelpBox("Test ladder (not in the game). \"Write … seed\" replaces the colors stored in these levels.", MessageType.Warning);
            var entry = Entry;
            if (entry == null || entry.level == null)
            {
                EditorGUILayout.HelpBox("This ladder entry has no LevelData.", MessageType.Error);
                return;
            }

            var errors = BoardParser.Validate(entry.level.grid, null, entry.level.tunnels);
            if (errors.Count > 0)
            {
                EditorGUILayout.HelpBox("B1 errors, coloring disabled:\n" + string.Join("\n", errors), MessageType.Error);
                return;
            }

            var draft = Draft;
            DrawTargets(entry, draft);
            EditorGUILayout.BeginHorizontal(GUILayout.ExpandHeight(true));
            DrawSeedList(draft);
            DrawBoards(draft);
            DrawCharts(draft);
            EditorGUILayout.EndHorizontal();
            DrawFooter(draft);
        }

        private void SwitchLadder(LevelLadder next)
        {
            if (next == null) return;
            ladder = next;
            ladderPath = AssetDatabase.GetAssetPath(next);
            levelIndex = 0;
            results.Clear();
            drafts.Clear();
            searchedWith.Clear();
            searchedGames.Clear();
            searchedTray.Clear();
            assetStats.Clear();
            if (keepResults) RestoreRuns();
            SelectSeed(-1);
            GUI.FocusControl(null);
        }

        /// <summary>Winnable flag and mixed-bot win rate of the colors stored in the level asset (cached).</summary>
        private (SolveOutcome outcome, float rate)? AssetStats(LevelData level)
        {
            if (!LevelPainter.IsColored(level.grid, level.colors, level.tunnels)) return null;
            if (BoardParser.Validate(level.grid, level.colors, level.tunnels).Count > 0) return null;
            if (assetStatsTray != tray)
            {
                assetStats.Clear();
                assetStatsTray = tray;
            }
            if (!assetStats.TryGetValue(levelIndex, out var stats))
            {
                float rate = WinRateMeter.WinRate(level.grid, level.colors, level.tunnels, BotProfile.Mixed, games, 0, tray);
                stats = (DifficultyMeter.Check(level.grid, level.colors, level.tunnels, rate, tray), rate);
                assetStats[levelIndex] = stats;
            }
            return stats;
        }

        private void DrawToolbar()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            var names = new string[ladder.Count];
            for (int i = 0; i < ladder.Count; i++)
                names[i] = $"Level {i + 1}" + (ladder[i].level != null ? $" ({ladder[i].level.name})" : "");
            int next = EditorGUILayout.Popup(levelIndex, names, EditorStyles.toolbarPopup, GUILayout.Width(170));
            if (next != levelIndex)
            {
                levelIndex = next;
                SelectSeed(-1);
            }
            var entry = Entry;
            GUILayout.FlexibleSpace();
            bool keep = GUILayout.Toggle(keepResults, new GUIContent("Keep results", "Keep seed runs after scripts reload or Play mode"),
                                         EditorStyles.toolbarButton, GUILayout.Width(90));
            if (keep != keepResults)
            {
                keepResults = keep;
                EditorPrefs.SetBool(KeepResultsPref, keep);
                savedRuns.RemoveAll(r => r.ladder == ladderPath);
                if (keep)
                    foreach (var pair in results)
                        SaveRun(pair.Key, searchedWith[pair.Key].colors, searchedWith[pair.Key].rate, pair.Value);
            }
            GUILayout.Space(8);
            using (new EditorGUI.DisabledScope(entry == null || entry.level == null))
            {
                GUILayout.Label("Seeds", EditorStyles.miniLabel, GUILayout.Width(36));
                tries = Mathf.Clamp(EditorGUILayout.IntField(tries, EditorStyles.toolbarTextField, GUILayout.Width(50)), 1, MaxTries);
                GUILayout.Label(new GUIContent("Games", "Games the mixed bot plays per coloring. More games = steadier win rate, slower run."),
                                EditorStyles.miniLabel, GUILayout.Width(40));
                int nextGames = Mathf.Clamp(EditorGUILayout.DelayedIntField(games, EditorStyles.toolbarTextField, GUILayout.Width(55)), MinGames, MaxGames);
                if (nextGames != games)
                {
                    games = nextGames;
                    EditorPrefs.SetInt(GamesPref, games);
                    assetStats.Clear();
                    if (preview != null) SelectSeed(selectedSeed);
                }
                GUILayout.Label($"= {tries * games:N0} games", EditorStyles.miniLabel, GUILayout.Width(95));
                if (GUILayout.Button($"Run {tries} seeds", EditorStyles.toolbarButton, GUILayout.Width(110)))
                    Run(Draft);
            }
            EditorGUILayout.EndHorizontal();
        }

        private void DrawTargets(LadderEntry entry, LadderEntry draft)
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
            GUILayout.Label("Targets", bigBold, GUILayout.Width(60));
            int maxColors = Mathf.Clamp(entry.level.CarCount / 3, 1, ColorAssigner.MaxColors);
            EditorGUIUtility.labelWidth = 48;
            int colors = Mathf.Clamp(EditorGUILayout.IntField("Colors", draft.colorCount, GUILayout.Width(110)), 1, maxColors);
            if (colors != draft.colorCount)
            {
                draft.colorCount = colors;
                if (preview != null) SelectSeed(selectedSeed);
            }
            EditorGUIUtility.labelWidth = 62;
            int percent = Mathf.Clamp(EditorGUILayout.IntField("Win rate", Mathf.RoundToInt(draft.winRate * 100), GUILayout.Width(120)), 0, 100);
            draft.winRate = percent / 100f;
            EditorGUIUtility.labelWidth = 0;
            GUILayout.Label("%", GUILayout.Width(14));
            bool changed = !SameTargets(entry, draft);
            using (new EditorGUI.DisabledScope(!changed))
            {
                if (GUILayout.Button("Save targets", GUILayout.Width(90)))
                {
                    LevelBackup.Snapshot("before-save-targets");
                    Undo.RecordObject(ladder, "Edit ladder targets");
                    entry.colorCount = draft.colorCount;
                    entry.winRate = draft.winRate;
                    EditorUtility.SetDirty(ladder);
                    AssetDatabase.SaveAssets();
                    Debug.Log($"{Title}: saved targets of level {levelIndex + 1} ({draft.colorCount} colors, win rate {draft.winRate:P0})");
                }
                if (GUILayout.Button("Revert", GUILayout.Width(60)))
                {
                    drafts[levelIndex] = Copy(entry);
                    GUI.FocusControl(null);
                    if (preview != null) SelectSeed(selectedSeed);
                }
            }
            GUILayout.Label(changed ? "unsaved" : "saved", EditorStyles.miniLabel, GUILayout.Width(50));
            GUILayout.FlexibleSpace();
            EditorGUIUtility.labelWidth = 36;
            seedInput = Mathf.Max(0, EditorGUILayout.IntField("Seed", seedInput, GUILayout.Width(110)));
            EditorGUIUtility.labelWidth = 0;
            if (GUILayout.Button("Preview seed", GUILayout.Width(100)))
            {
                GUI.FocusControl(null);
                SelectSeed(seedInput);
            }
            EditorGUILayout.EndHorizontal();
        }

        private void Run(LadderEntry entry)
        {
            var level = entry.level;
            var watch = System.Diagnostics.Stopwatch.StartNew();
            try
            {
                results[levelIndex] = ColorAssigner.Search(level.grid, level.tunnels, entry.colorCount, entry.winRate, tries, games, tray: tray,
                    progress: seed => EditorUtility.DisplayProgressBar(Title, $"Level {levelIndex + 1}: seed {seed}",
                                                                        (float)seed / tries));
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
            searchedWith[levelIndex] = (entry.colorCount, entry.winRate);
            searchedGames[levelIndex] = games;
            searchedTray[levelIndex] = tray;
            SaveRun(levelIndex, entry.colorCount, entry.winRate, results[levelIndex]);
            Debug.Log($"{Title}: level {levelIndex + 1} searched in {watch.ElapsedMilliseconds} ms");
            var result = Result;
            SelectSeed(result.Found ? result.best.seed : -1);
        }

        private void SelectSeed(int seed)
        {
            selectedSeed = seed;
            if (seed >= 0) seedInput = seed;
            var draft = Draft;
            preview = seed >= 0 && draft != null && draft.level != null
                ? ColorAssigner.Assign(draft.level.grid, draft.level.tunnels, draft.colorCount, seed)
                : null;
            selectedOutcome = SolveOutcome.Lost;
            selectedRate = float.NaN;
            if (preview != null)
            {
                var trial = Result != null && !Stale ? Result.trials.FirstOrDefault(t => t.seed == seed) : default;
                if (Result != null && !Stale && trial.seed == seed)
                {
                    selectedOutcome = trial.outcome;
                    selectedRate = trial.winRate;
                }
                else
                {
                    selectedRate = WinRateMeter.WinRate(draft.level.grid, preview.colors, preview.tunnels, BotProfile.Mixed, games, 0, tray);
                    selectedOutcome = DifficultyMeter.Check(draft.level.grid, preview.colors, preview.tunnels, selectedRate, tray);
                }
            }
            Repaint();
        }

        private void DrawSeedList(LadderEntry entry)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox, GUILayout.Width(ListWidth), GUILayout.ExpandHeight(true));
            GUILayout.Label("① Seeds", bigBold);
            var result = Result;
            if (result == null)
            {
                EditorGUILayout.HelpBox($"Press \"Run {tries} seeds\" to try colorings.", MessageType.Info);
                EditorGUILayout.EndVertical();
                return;
            }
            if (Stale)
                EditorGUILayout.HelpBox("Targets or games changed since this run. Press Run again.", MessageType.Warning);
            onlyWinnable = EditorGUILayout.ToggleLeft($"Only winnable seeds, tray {tray} ({result.Winnable})", onlyWinnable);

            IEnumerable<ColorTrial> rows = result.trials;
            if (onlyWinnable)
                rows = rows.Where(t => t.winnable).OrderBy(t => Gap(t, entry)).ThenBy(t => t.seed);
            var list = rows.ToList();

            var header = GUILayoutUtility.GetRect(ListWidth - 12, RowHeight);
            DrawRow(header, "", "Seed", "Win", "Win rate", "Gap", EditorStyles.boldLabel);
            listScroll = EditorGUILayout.BeginScrollView(listScroll);
            foreach (var t in list)
            {
                var rect = GUILayoutUtility.GetRect(ListWidth - 30, RowHeight);
                if (t.seed == selectedSeed) EditorGUI.DrawRect(rect, Selected);
                bool best = result.Found && t.seed == result.best.seed;
                bool hit = t.winnable;
                DrawRow(rect, best ? "★" : "", t.seed.ToString(), hit ? "✓" : t.inconclusive ? "?" : "✗",
                        hit ? t.winRate.ToString("P1") : t.inconclusive ? "undecided" : "unwinnable",
                        hit ? (Gap(t, entry) * 100f).ToString("0.0") : "",
                        hit ? EditorStyles.label : EditorStyles.miniLabel);
                if (Event.current.type == EventType.MouseDown && rect.Contains(Event.current.mousePosition))
                {
                    SelectSeed(t.seed);
                    Event.current.Use();
                }
            }
            EditorGUILayout.EndScrollView();
            GUILayout.Label("★ = seed chosen by C1 · click a row to preview it", EditorStyles.miniLabel);
            EditorGUILayout.EndVertical();
        }

        private static float Gap(ColorTrial t, LadderEntry entry) => Mathf.Abs(t.winRate - entry.winRate);

        private static void DrawRow(Rect r, string star, string seed, string win, string rate, string gap, GUIStyle style)
        {
            GUI.Label(new Rect(r.x + 2, r.y, 18, r.height), star, style);
            GUI.Label(new Rect(r.x + 20, r.y, 50, r.height), seed, style);
            GUI.Label(new Rect(r.x + 70, r.y, 45, r.height), win, style);
            GUI.Label(new Rect(r.x + 115, r.y, 100, r.height), rate, style);
            GUI.Label(new Rect(r.x + 215, r.y, 60, r.height), gap, style);
        }

        private void DrawBoards(LadderEntry entry)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
            GUILayout.Label("② Board", bigBold);
            boardScroll = EditorGUILayout.BeginScrollView(boardScroll);
            EditorGUILayout.BeginHorizontal();
            var level = entry.level;
            DrawBoardPanel("In level asset", level.grid, level.colors, level.tunnels, null);
            GUILayout.Space(16);
            if (preview != null)
            {
                DrawBoardPanel($"Seed {preview.seed}" + (Result != null && Result.Found && Result.best.seed == preview.seed ? " ★" : ""),
                               level.grid, preview.colors, preview.tunnels, level.colors);
            }
            else
                GUILayout.Label("Select a seed to preview its coloring.", EditorStyles.wordWrappedMiniLabel, GUILayout.Width(160));
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();
        }

        private void DrawBoardPanel(string title, string[] grid, string[] colors, TunnelData[] tunnels, string[] compare)
        {
            int rows = grid.Length, cols = rows > 0 ? grid[0].Length : 0;
            float cell = Mathf.Clamp(260f / Mathf.Max(1, Mathf.Max(rows, cols)), 22f, 38f);
            EditorGUILayout.BeginVertical(GUILayout.Width(Mathf.Max(cols * cell, 180)));
            GUILayout.Label(title, EditorStyles.boldLabel);
            var area = GUILayoutUtility.GetRect(cols * cell, rows * cell + cell * 0.7f, GUILayout.ExpandWidth(false));
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                {
                    var rect = new Rect(area.x + c * cell, area.y + r * cell, cell, cell);
                    DrawCell(rect, grid[r][c], ColorChar(colors, r, c), tunnels, r, c);
                    if (compare != null && (grid[r][c] == 'C' || grid[r][c] == '?') && ColorChar(compare, r, c) != ColorChar(colors, r, c))
                        DrawOutline(rect, Highlight);
                }
            var exitRect = new Rect(area.x, area.y + rows * cell + 2, cols * cell, cell * 0.7f - 2);
            EditorGUI.DrawRect(exitRect, Exit);
            GUI.Label(exitRect, "EXIT", center);

            var tunnelText = tunnels == null || tunnels.Length == 0 ? "none"
                : string.Join(", ", tunnels.Select(t => $"({t.row},{t.col}) {t.colors}"));
            GUILayout.Label("Tunnels: " + tunnelText, EditorStyles.wordWrappedMiniLabel);
            GUILayout.Label("Cars per color: " + CountText(grid, colors, tunnels), EditorStyles.wordWrappedMiniLabel);
            if (compare == null)
            {
                var stats = AssetStats(ladder[levelIndex].level);
                GUILayout.Label(stats == null ? "Not colored (or colors invalid)"
                                : $"{OutcomeText(stats.Value.outcome)} · win rate {stats.Value.rate:P1}",
                                EditorStyles.miniBoldLabel);
            }
            if (compare != null)
            {
                GUILayout.Label($"{OutcomeText(selectedOutcome)} · win rate {selectedRate:P1}", EditorStyles.miniBoldLabel);
                GUILayout.Label($"Red outline = differs from asset ({Differences(grid, colors, compare)} cells)", EditorStyles.wordWrappedMiniLabel);
            }
            var errors = BoardParser.Validate(grid, LevelPainter.IsColored(grid, colors, tunnels) ? colors : null, tunnels);
            if (errors.Count == 0) GUILayout.Label("B1: valid ✓", EditorStyles.miniBoldLabel);
            else EditorGUILayout.HelpBox($"B1: {errors.Count} error(s)\n{errors[0]}", MessageType.Error);
            EditorGUILayout.EndVertical();
        }

        private void DrawCell(Rect rect, char ch, char colorCh, TunnelData[] tunnels, int r, int c)
        {
            var inner = new Rect(rect.x + 1, rect.y + 1, rect.width - 2, rect.height - 2);
            if (ch == '#')
            {
                EditorGUI.DrawRect(rect, Wall);
                return;
            }
            EditorGUI.DrawRect(inner, Road);
            if (BoardParser.IsTunnelChar(ch))
            {
                EditorGUI.DrawRect(inner, Wall);
                var t = tunnels?.FirstOrDefault(x => x.row == r && x.col == c);
                if (t != null && !string.IsNullOrEmpty(t.colors) && CarColors.TryParse(t.colors[0], out var first))
                    EditorGUI.DrawRect(new Rect(inner.x + 4, inner.y + 4, inner.width - 8, inner.height * 0.35f), CarTints[(int)first]);
                GUI.Label(new Rect(inner.x, inner.y + inner.height * 0.4f, inner.width, inner.height * 0.6f),
                          $"{ch}{t?.colors?.Length}", center);
                return;
            }
            if (ch != 'C' && ch != '?') return;
            var body = new Rect(inner.x + 3, inner.y + 3, inner.width - 6, inner.height - 6);
            if (CarColors.TryParse(colorCh, out var color)) EditorGUI.DrawRect(body, CarTints[(int)color]);
            else EditorGUI.DrawRect(body, Color.white);
            if (ch == '?')
            {
                EditorGUI.DrawRect(new Rect(body.x, body.y, body.width, body.height * 0.45f), new Color(0.58f, 0.64f, 0.72f));
                GUI.Label(new Rect(body.x, body.y, body.width, body.height * 0.45f), "?", center);
            }
        }

        private static void DrawOutline(Rect r, Color color)
        {
            EditorGUI.DrawRect(new Rect(r.x, r.y, r.width, 3), color);
            EditorGUI.DrawRect(new Rect(r.x, r.yMax - 3, r.width, 3), color);
            EditorGUI.DrawRect(new Rect(r.x, r.y, 3, r.height), color);
            EditorGUI.DrawRect(new Rect(r.xMax - 3, r.y, 3, r.height), color);
        }

        private static int Differences(string[] grid, string[] colors, string[] compare)
        {
            int n = 0;
            for (int r = 0; r < grid.Length; r++)
                for (int c = 0; c < grid[r].Length; c++)
                    if ((grid[r][c] == 'C' || grid[r][c] == '?') && ColorChar(compare, r, c) != ColorChar(colors, r, c)) n++;
            return n;
        }

        private static char ColorChar(string[] colors, int r, int c) =>
            colors != null && r < colors.Length && colors[r] != null && c < colors[r].Length ? colors[r][c] : '.';

        private static string CountText(string[] grid, string[] colors, TunnelData[] tunnels)
        {
            var count = new int[ColorAssigner.MaxColors];
            for (int r = 0; r < grid.Length; r++)
                for (int c = 0; c < grid[r].Length; c++)
                    if ((grid[r][c] == 'C' || grid[r][c] == '?') && CarColors.TryParse(ColorChar(colors, r, c), out var color))
                        count[(int)color]++;
            if (tunnels != null)
                foreach (var t in tunnels)
                    if (t.colors != null)
                        foreach (char ch in t.colors)
                            if (CarColors.TryParse(ch, out var color)) count[(int)color]++;
            var parts = new List<string>();
            for (int i = 0; i < count.Length; i++)
                if (count[i] > 0) parts.Add($"{(CarColor)i} {count[i]}");
            return parts.Count == 0 ? "not colored" : string.Join(" · ", parts);
        }

        private void DrawCharts(LadderEntry entry)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox, GUILayout.Width(ChartWidth), GUILayout.ExpandHeight(true));
            GUILayout.Label("③ Charts", bigBold);
            var result = Result;
            if (result == null)
            {
                GUILayout.Label("No data yet.", EditorStyles.miniLabel);
                EditorGUILayout.EndVertical();
                return;
            }

            GUILayout.Label($"Winnable with a tray of {tray}: {result.Winnable} of {result.trials.Count} seeds",
                            EditorStyles.boldLabel);
            if (result.Inconclusive > 0)
                GUILayout.Label($"{result.Inconclusive} seeds undecided (solver hit its state cap): not counted as unwinnable, not chosen by C1.",
                                EditorStyles.wordWrappedMiniLabel);
            GUILayout.Space(12);
            GUILayout.Label($"Win rate of the {result.Winnable} winnable seeds", EditorStyles.boldLabel);
            var plot = GUILayoutUtility.GetRect(ChartWidth - 12, 150);
            DrawWinRatePlot(plot, result, entry);
            GUILayout.Label("green line = target · red = chosen · light blue = selected", EditorStyles.miniLabel);
            EditorGUILayout.EndVertical();
        }

        private void DrawWinRatePlot(Rect plot, ColorSearchResult result, LadderEntry entry)
        {
            float left = plot.x + 8, right = plot.xMax - 8, axis = plot.yMax - 22;
            EditorGUI.DrawRect(new Rect(left, axis, right - left, 2), Color.gray);
            for (int p = 0; p <= 100; p += 20)
            {
                float x = Mathf.Lerp(left, right, p / 100f);
                EditorGUI.DrawRect(new Rect(x, axis - 3, 1, 8), Color.gray);
                GUI.Label(new Rect(x - 20, axis + 5, 40, 16), p + "%", center);
            }
            float tx = Mathf.Lerp(left, right, entry.winRate);
            EditorGUI.DrawRect(new Rect(tx - 1, plot.y + 18, 2, axis - plot.y - 18), Target);

            const int Buckets = 50;
            var counts = new int[Buckets];
            foreach (var t in result.trials.Where(t => t.winnable))
                counts[Mathf.Clamp(Mathf.FloorToInt(t.winRate * Buckets), 0, Buckets - 1)]++;
            int max = Mathf.Max(1, counts.Max());
            float top = plot.y + 18, height = axis - top;
            float width = (right - left) / Buckets;
            for (int b = 0; b < Buckets; b++)
            {
                if (counts[b] == 0) continue;
                float h = Mathf.Max(2f, height * counts[b] / max);
                EditorGUI.DrawRect(new Rect(left + b * width + 1, axis - h, width - 2, h), new Color(0.15f, 0.2f, 0.3f));
            }
            GUI.Label(new Rect(left, plot.y, right - left, 16), $"tallest bar = {max} seeds (each bar = 2%)", EditorStyles.miniLabel);

            if (selectedSeed >= 0 && !float.IsNaN(selectedRate))
            {
                float x = Mathf.Lerp(left, right, selectedRate);
                EditorGUI.DrawRect(new Rect(x - 1, top, 2, height), new Color(0.35f, 0.75f, 1f));
                EditorGUI.DrawRect(new Rect(x - 6, top - 6, 12, 12), new Color(0.35f, 0.75f, 1f));
            }
            if (result.Found)
            {
                float x = Mathf.Lerp(left, right, result.bestTrial.winRate);
                EditorGUI.DrawRect(new Rect(x - 4, axis - 4, 8, 8), Highlight);
            }
        }

        private void DrawFooter(LadderEntry entry)
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
            var result = Stale ? null : Result;
            string text = result == null ? (Stale ? "Targets changed, run again." : "Not searched yet.")
                : result.Found ? $"Seed chosen by C1: {result.best.seed} · win rate {result.bestTrial.winRate:P1} (target {entry.winRate:P0})"
                : result.Inconclusive > 0
                    ? $"No seed out of {result.trials.Count} is proven winnable with a tray of {tray} ({result.Inconclusive} undecided)."
                    : $"No seed out of {result.trials.Count} is winnable with a tray of {tray}.";
            GUILayout.Label(text, bigBold);
            GUILayout.FlexibleSpace();
            using (new EditorGUI.DisabledScope(result == null || !result.Found))
                if (GUILayout.Button("Write chosen seed to level…", GUILayout.Width(200), GUILayout.Height(24)) &&
                    EditorUtility.DisplayDialog("Write coloring",
                        $"Overwrite colors of {entry.level.name} with seed {result.best.seed} ({result.bestTrial.winRate:P1})?",
                        "Write", "Cancel"))
                {
                    LevelBackup.Snapshot($"before-write-colors-{entry.level.name}");
                    ApplyColors(entry.level, result.best);
                    assetStats.Remove(levelIndex);
                    AssetDatabase.SaveAssets();
                    Debug.Log($"{Title}: wrote seed {result.best.seed} to {entry.level.name}");
                }
            using (new EditorGUI.DisabledScope(preview == null))
                if (GUILayout.Button("Write selected seed…", GUILayout.Width(160), GUILayout.Height(24)) &&
                    EditorUtility.DisplayDialog("Write coloring",
                        $"Overwrite colors of {entry.level.name} with seed {preview.seed} ({entry.colorCount} colors, " +
                        $"{OutcomeText(selectedOutcome).ToLowerInvariant()}, win rate {selectedRate:P1})?\n\n" +
                        "This is a manual pick, not the seed chosen by C1.",
                        "Write", "Cancel"))
                {
                    LevelBackup.Snapshot($"before-write-colors-{entry.level.name}");
                    ApplyColors(entry.level, preview);
                    assetStats.Remove(levelIndex);
                    AssetDatabase.SaveAssets();
                    Debug.Log($"{Title}: wrote manually picked seed {preview.seed} to {entry.level.name}");
                }
            EditorGUILayout.EndHorizontal();
        }

        /// <summary>Writes a coloring into the level asset (undoable).</summary>
        public static void ApplyColors(LevelData level, ColorAssignment assignment)
        {
            Undo.RecordObject(level, "Color level");
            level.colors = assignment.colors;
            level.tunnels = assignment.tunnels;
            EditorUtility.SetDirty(level);
        }
    }
}
