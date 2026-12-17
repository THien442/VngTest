using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;

namespace CarMatch.Tools
{
    /// <summary>Snapshots of every level asset and the ladder, taken before the tools write to them.
    /// Lives in CarPuzzle/LevelBackups (outside Assets, so Unity ignores it and git does not track it).</summary>
    public static class LevelBackup
    {
        private const string Source = "Assets/Resources";
        private const int Keep = 300;
        private static DateTime lastAuto = DateTime.MinValue;

        public static string Root => Path.GetFullPath(Path.Combine(Application.dataPath, "..", "LevelBackups"));

        /// <summary>Copies all level/ladder assets into a new folder, unless nothing changed since the last snapshot.
        /// <paramref name="minSeconds"/> &gt; 0 skips it if one was taken that recently (for frequent small edits).</summary>
        public static void Snapshot(string reason, double minSeconds = 0)
        {
            try
            {
                if (minSeconds > 0 && (DateTime.Now - lastAuto).TotalSeconds < minSeconds) return;
                string src = Path.GetFullPath(Path.Combine(Application.dataPath, "..", Source));
                if (!Directory.Exists(src)) return;
                var files = Directory.GetFiles(src, "*.asset", SearchOption.AllDirectories);
                if (files.Length == 0) return;

                string hash = Hash(files);
                var latest = List().FirstOrDefault();
                if (latest != null && File.Exists(Path.Combine(latest.path, ".hash")) &&
                    File.ReadAllText(Path.Combine(latest.path, ".hash")) == hash) { lastAuto = DateTime.Now; return; }

                string safe = new string(reason.Select(ch => char.IsLetterOrDigit(ch) ? ch : '-').ToArray());
                string dir = Path.Combine(Root, $"{DateTime.Now:yyyyMMdd-HHmmss}_{safe}");
                foreach (var f in files)
                {
                    string rel = Path.GetRelativePath(src, f);
                    string dest = Path.Combine(dir, rel);
                    Directory.CreateDirectory(Path.GetDirectoryName(dest));
                    File.Copy(f, dest, true);
                }
                File.WriteAllText(Path.Combine(dir, ".hash"), hash);
                lastAuto = DateTime.Now;
                Prune();
            }
            catch (Exception e)
            {
                Debug.LogWarning($"LevelBackup: could not snapshot ({e.Message})");
            }
        }

        private static string Hash(string[] files)
        {
            using var sha = SHA1.Create();
            var bytes = new List<byte>();
            foreach (var f in files.OrderBy(x => x, StringComparer.Ordinal))
            {
                bytes.AddRange(System.Text.Encoding.UTF8.GetBytes(Path.GetFileName(f)));
                bytes.AddRange(File.ReadAllBytes(f));
            }
            return BitConverter.ToString(sha.ComputeHash(bytes.ToArray()));
        }

        public sealed class Entry
        {
            public string path;
            public string name;
            public DateTime time;
            public string reason;
            public string[] files;   // paths relative to Assets/Resources
        }

        /// <summary>Newest first.</summary>
        public static List<Entry> List()
        {
            var list = new List<Entry>();
            if (!Directory.Exists(Root)) return list;
            foreach (var dir in Directory.GetDirectories(Root).OrderByDescending(d => d, StringComparer.Ordinal))
            {
                string name = Path.GetFileName(dir);
                int us = name.IndexOf('_');
                DateTime.TryParseExact(us > 0 ? name.Substring(0, us) : name, "yyyyMMdd-HHmmss",
                                       null, System.Globalization.DateTimeStyles.None, out var t);
                list.Add(new Entry
                {
                    path = dir,
                    name = name,
                    time = t,
                    reason = us > 0 ? name.Substring(us + 1) : "",
                    files = Directory.GetFiles(dir, "*.asset", SearchOption.AllDirectories)
                                     .Select(f => Path.GetRelativePath(dir, f)).OrderBy(f => f).ToArray()
                });
            }
            return list;
        }

        private static void Prune()
        {
            foreach (var old in List().Skip(Keep))
                try { Directory.Delete(old.path, true); } catch { /* ignore */ }
        }

        /// <summary>Copies the given files (relative to Assets/Resources) from a snapshot back into the project.
        /// Takes a snapshot of the current state first, so a restore can itself be undone.</summary>
        public static void Restore(Entry entry, IEnumerable<string> relFiles)
        {
            Snapshot("before-restore");
            string dst = Path.GetFullPath(Path.Combine(Application.dataPath, "..", Source));
            foreach (var rel in relFiles)
            {
                string from = Path.Combine(entry.path, rel);
                string to = Path.Combine(dst, rel);
                Directory.CreateDirectory(Path.GetDirectoryName(to));
                File.Copy(from, to, true);
            }
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
        }
    }

    public sealed class LevelBackupWindow : EditorWindow
    {
        private List<LevelBackup.Entry> entries = new List<LevelBackup.Entry>();
        private int open = -1;
        private Vector2 scroll;

        [MenuItem("CarMatch/Level Design/4 Backups", priority = 4)]
        public static void Open()
        {
            var window = GetWindow<LevelBackupWindow>("Level Backups");
            window.minSize = new Vector2(520, 320);
            window.Reload();
        }

        private void OnEnable() => Reload();

        private void Reload()
        {
            entries = LevelBackup.List();
            open = -1;
        }

        private void OnGUI()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            GUILayout.Label($"{entries.Count} backups · a copy is taken before every save/write", EditorStyles.miniLabel);
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("Back up now", EditorStyles.toolbarButton, GUILayout.Width(90)))
            {
                LevelBackup.Snapshot("manual");
                Reload();
            }
            if (GUILayout.Button("Refresh", EditorStyles.toolbarButton, GUILayout.Width(60))) Reload();
            if (GUILayout.Button("Open folder", EditorStyles.toolbarButton, GUILayout.Width(80)))
            {
                Directory.CreateDirectory(LevelBackup.Root);
                EditorUtility.RevealInFinder(LevelBackup.Root);
            }
            EditorGUILayout.EndHorizontal();

            scroll = EditorGUILayout.BeginScrollView(scroll);
            for (int i = 0; i < entries.Count; i++)
            {
                var e = entries[i];
                EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
                if (GUILayout.Button(open == i ? "▼" : "▶", EditorStyles.label, GUILayout.Width(18))) open = open == i ? -1 : i;
                GUILayout.Label($"{e.time:dd/MM HH:mm:ss}", EditorStyles.boldLabel, GUILayout.Width(100));
                GUILayout.Label(e.reason, GUILayout.ExpandWidth(true));
                GUILayout.Label($"{e.files.Length} files", EditorStyles.miniLabel, GUILayout.Width(55));
                if (GUILayout.Button("Restore all", GUILayout.Width(80)) &&
                    EditorUtility.DisplayDialog("Level Backups",
                        $"Copy all {e.files.Length} files of this backup over the current ones?\nThe current state is backed up first.",
                        "Restore", "Cancel"))
                {
                    LevelBackup.Restore(e, e.files);
                    Reload();
                    GUIUtility.ExitGUI();
                }
                EditorGUILayout.EndHorizontal();
                if (open != i) continue;
                foreach (var rel in e.files)
                {
                    EditorGUILayout.BeginHorizontal();
                    GUILayout.Space(30);
                    GUILayout.Label(rel);
                    if (GUILayout.Button("Restore this file", GUILayout.Width(110)) &&
                        EditorUtility.DisplayDialog("Level Backups",
                            $"Copy {rel} from this backup over the current file?\nThe current state is backed up first.",
                            "Restore", "Cancel"))
                    {
                        LevelBackup.Restore(e, new[] { rel });
                        Reload();
                        GUIUtility.ExitGUI();
                    }
                    EditorGUILayout.EndHorizontal();
                }
            }
            EditorGUILayout.EndScrollView();
        }
    }
}
