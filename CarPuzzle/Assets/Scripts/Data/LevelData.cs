using System.Collections.Generic;
using CarMatch.Core;
using UnityEngine;

namespace CarMatch.Data
{
    [CreateAssetMenu(fileName = "Level", menuName = "CarMatch/Level Data")]
    public sealed class LevelData : ScriptableObject
    {
        public string[] grid = new string[0];
        public string[] colors = new string[0];
        public TunnelData[] tunnels = new TunnelData[0];

        public List<BoardError> Validate() => BoardParser.Validate(grid, colors, tunnels);

        public GameSession CreateSession(int trayCapacity) => BoardParser.Parse(grid, colors, tunnels, trayCapacity);

        public int CarCount
        {
            get
            {
                int n = 0;
                foreach (var row in grid)
                    if (row != null)
                        foreach (char ch in row)
                            if (ch == 'C' || ch == '?') n++;
                if (tunnels != null)
                    foreach (var t in tunnels)
                        if (t != null && t.colors != null) n += t.colors.Length;
                return n;
            }
        }
    }
}
