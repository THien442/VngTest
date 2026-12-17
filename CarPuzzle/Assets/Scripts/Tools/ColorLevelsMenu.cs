using System.Text;
using CarMatch.Core;
using CarMatch.Data;
using UnityEditor;
using UnityEngine;

namespace CarMatch.Tools
{
    public static class ColorLevelsMenu
    {
        [MenuItem("CarMatch/Color Levels/Whole Ladder")]
        public static void ColorLadder()
        {
            var ladder = LevelLadder.Load();
            if (ladder == null) return;
            var report = new StringBuilder("Color levels\n");
            bool ok = true;
            try
            {
                for (int i = 0; i < ladder.Count; i++)
                    ok &= ColorEntry(ladder, i, report);
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
            AssetDatabase.SaveAssets();
            Log(report, ok);
        }

        [MenuItem("CarMatch/Color Levels/Selected Level")]
        public static void ColorSelected()
        {
            var ladder = LevelLadder.Load();
            if (ladder == null) return;
            var selected = Selection.activeObject as LevelData;
            int index = selected == null ? -1 : ladder.entries.FindIndex(e => e.level == selected);
            if (index < 0)
            {
                Debug.LogError("Select a LevelData asset that is in the LevelLadder");
                return;
            }
            var report = new StringBuilder("Color levels\n");
            bool ok;
            try
            {
                ok = ColorEntry(ladder, index, report);
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
            AssetDatabase.SaveAssets();
            Log(report, ok);
        }

        [MenuItem("CarMatch/Color Levels/Selected Level", true)]
        private static bool ColorSelectedValid() => Selection.activeObject is LevelData;

        public static bool ColorEntry(LevelLadder ladder, int index, StringBuilder report)
        {
            var entry = ladder[index];
            var level = entry.level;
            string label = $"Level {index + 1}" + (level == null ? "" : $" ({level.name})");
            if (level == null)
            {
                report.AppendLine($"{label}: missing LevelData");
                return false;
            }
            var errors = BoardParser.Validate(level.grid, null, level.tunnels);
            if (errors.Count > 0)
            {
                report.AppendLine($"{label}: {errors.Count} B1 error(s), not colored");
                foreach (var e in errors) report.AppendLine("  " + e);
                return false;
            }

            var result = ColorAssigner.Search(level.grid, level.tunnels, entry.colorCount, entry.winRate,
                progress: seed => EditorUtility.DisplayProgressBar("Color levels", $"{label}: seed {seed}",
                                                                    (float)seed / ColorAssigner.DefaultTries));
            if (!result.Found)
            {
                report.AppendLine($"{label}: no seed out of {result.trials.Count} is winnable with a tray of {DifficultyMeter.MaxTray}, not changed");
                return false;
            }

            Apply(level, result.best);
            report.AppendLine($"{label}: seed {result.best.seed}, tray peak {result.bestTrial.peak}, " +
                              $"win rate {result.bestTrial.winRate:P1} (target {entry.winRate:P0}), " +
                              $"{result.Winnable}/{result.trials.Count} seeds winnable");
            return true;
        }

        public static void Apply(LevelData level, ColorAssignment assignment)
        {
            Undo.RecordObject(level, "Color level");
            level.colors = assignment.colors;
            level.tunnels = assignment.tunnels;
            EditorUtility.SetDirty(level);
        }

        private static void Log(StringBuilder report, bool ok)
        {
            if (ok) Debug.Log(report.ToString());
            else Debug.LogError(report.ToString());
        }
    }
}
