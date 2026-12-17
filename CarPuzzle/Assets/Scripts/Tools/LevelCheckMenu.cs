using System.Text;
using CarMatch.Data;
using UnityEditor;
using UnityEngine;

namespace CarMatch.Tools
{
    public static class LevelCheckMenu
    {
        [MenuItem("CarMatch/Check Levels")]
        public static void CheckLevels()
        {
            var ladder = LevelLadder.Load();
            if (ladder == null) return;

            var report = new StringBuilder("Level check\n");
            bool ok = true;
            for (int i = 0; i < ladder.Count; i++)
            {
                var entry = ladder[i];
                if (entry.level == null)
                {
                    report.AppendLine($"Level {i + 1}: missing LevelData");
                    ok = false;
                    continue;
                }
                var errors = entry.level.Validate();
                if (errors.Count > 0)
                {
                    report.AppendLine($"Level {i + 1} ({entry.level.name}): {errors.Count} error(s)");
                    foreach (var e in errors) report.AppendLine("  " + e);
                    ok = false;
                    continue;
                }
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var peak = DifficultyMeter.TrayPeak(entry.level);
                watch.Stop();
                string measured = peak.Found ? peak.peak.ToString()
                                : peak.capReached ? "state cap reached"
                                : $"not winnable with {DifficultyMeter.MaxTray}";
                bool match = peak.Found && peak.peak == entry.trayPeak;
                if (!match) ok = false;
                report.AppendLine($"Level {i + 1} ({entry.level.name}): cars {entry.level.CarCount}, " +
                                  $"tray peak {measured} (target {entry.trayPeak}){(match ? "" : " MISMATCH")}, " +
                                  $"states {peak.statesExpanded}, {watch.ElapsedMilliseconds} ms");
                float mixed = WinRateMeter.WinRate(entry.level.CreateSession, BotProfile.Mixed);
                float random = WinRateMeter.WinRate(entry.level.CreateSession, BotProfile.Random);
                report.AppendLine($"    win rate mixed bot {mixed:P1} (target {entry.winRate:P0}), random bot {random:P1}");
            }

            if (ok) Debug.Log(report.ToString());
            else Debug.LogError(report.ToString());
        }
    }
}
