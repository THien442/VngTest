using CarMatch.Core;
using CarMatch.Data;
using NUnit.Framework;
using UnityEditor;

namespace CarMatch.Tools.Tests
{
    /// <summary>
    /// Levels 1, 5, 10, 15, 20 of the original game, copied from gameplay videos (hidden box and
    /// tunnel colors taken from when they were revealed). The player won all of them, so the
    /// level check must call each one valid and solvable. Test data only: not in the ladder or the build.
    /// </summary>
    public class OriginalLevelsTests
    {
        private const string Folder = "Assets/Tests/OriginalLevels/";
        private static readonly string[] Names = { "Original01", "Original05", "Original10", "Original15", "Original20" };

        private static LevelData Load(string name)
        {
            var level = AssetDatabase.LoadAssetAtPath<LevelData>(Folder + name + ".asset");
            Assert.IsNotNull(level, $"missing {Folder}{name}.asset");
            return level;
        }

        [TestCaseSource(nameof(Names))]
        public void PassesB1(string name) => CollectionAssert.IsEmpty(Load(name).Validate());

        [TestCaseSource(nameof(Names))]
        public void IsSolvableWithSevenSlots(string name)
        {
            var peak = DifficultyMeter.TrayPeak(Load(name));
            Assert.IsTrue(peak.Found, $"{name}: solver says not winnable (cap reached: {peak.capReached})");
        }

        [Test]
        public void MixedBotWinRateDoesNotRiseAlongTheOriginalLadder()
        {
            float previous = 1.01f;
            foreach (var name in Names)
            {
                float rate = WinRateMeter.WinRate(Load(name).CreateSession, BotProfile.Mixed);
                Assert.LessOrEqual(rate, previous + 0.001f, $"{name}: {rate:P1} is above the level before ({previous:P1})");
                previous = rate;
            }
        }
    }
}
