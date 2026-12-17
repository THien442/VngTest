using System;
using System.Collections.Generic;
using UnityEngine;

namespace CarMatch.Data
{
    [Serializable]
    public sealed class LadderEntry
    {
        public LevelData level;
        public int colorCount;
        public int trayPeak;
        [Range(0f, 1f)] public float winRate;
    }

    [CreateAssetMenu(fileName = "LevelLadder", menuName = "CarMatch/Level Ladder")]
    public sealed class LevelLadder : ScriptableObject
    {
        public const string ResourcePath = "LevelLadder";

        public List<LadderEntry> entries = new List<LadderEntry>();

        public int Count => entries.Count;

        public LadderEntry this[int index] => entries[index];

        public static LevelLadder Load()
        {
            var ladder = Resources.Load<LevelLadder>(ResourcePath);
            if (ladder == null) Debug.LogError($"LevelLadder not found at Resources/{ResourcePath}");
            return ladder;
        }
    }
}
