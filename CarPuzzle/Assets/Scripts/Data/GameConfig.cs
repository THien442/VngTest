using UnityEngine;

namespace CarMatch.Data
{
    [CreateAssetMenu(fileName = "GameConfig", menuName = "CarMatch/Game Config")]
    public sealed class GameConfig : ScriptableObject
    {
        public const string ResourcePath = "GameConfig";

        public int trayCapacity = 7;
        public int maxLives = 5;
        public int lifeRegenSeconds = 60;
        public int startCoins = 100;
        public int winCoins = 50;
        public int loseCoins = 20;

        public static GameConfig Load()
        {
            var config = Resources.Load<GameConfig>(ResourcePath);
            if (config == null) Debug.LogError($"GameConfig not found at Resources/{ResourcePath}");
            return config;
        }
    }
}
