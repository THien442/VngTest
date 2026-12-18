using System;
using System.Collections.Generic;
using CarMatch.Core;

namespace CarMatch.Tools
{
    public readonly struct BotProfile
    {
        public readonly float greedy;
        public readonly float cautious;
        public readonly float random;
        public readonly int nearFullSlots;

        public BotProfile(float greedy, float cautious, float random, int nearFullSlots)
        {
            this.greedy = greedy;
            this.cautious = cautious;
            this.random = random;
            this.nearFullSlots = nearFullSlots;
        }

        public static readonly BotProfile Mixed = new BotProfile(0.7f, 0.2f, 0.1f, 3);
        public static readonly BotProfile Random = new BotProfile(0f, 0f, 1f, 3);
    }

    public sealed class Bot
    {
        private readonly BotProfile profile;
        private readonly List<Car> movable = new List<Car>();
        private readonly List<Car> best = new List<Car>();

        public Bot(BotProfile profile)
        {
            this.profile = profile;
        }

        public GamePhase Play(GameSession session, System.Random rng)
        {
            session.recordEvents = false;
            while (session.Phase == GamePhase.Playing)
            {
                CollectMovable(session);
                if (movable.Count == 0) return GamePhase.Lost;
                session.Pick(Choose(session, rng));
            }
            return session.Phase;
        }

        private Car Choose(GameSession session, System.Random rng)
        {
            double roll = rng.NextDouble() * (profile.greedy + profile.cautious + profile.random);
            if (roll >= profile.greedy + profile.cautious) return movable[rng.Next(movable.Count)];
            bool cautious = roll >= profile.greedy;

            int freeSlots = session.tray.capacity - session.tray.Count;
            bool rankPairs = !cautious || freeSlots <= profile.nearFullSlots;
            int bestRank = int.MaxValue;
            best.Clear();
            foreach (var car in movable)
            {
                int same = SameColorInTray(session.tray, car.color);
                int rank = same >= 2 ? 0 : same == 1 && rankPairs ? 1 : 2;
                if (rank < bestRank)
                {
                    bestRank = rank;
                    best.Clear();
                }
                if (rank == bestRank) best.Add(car);
            }
            return best[rng.Next(best.Count)];
        }

        private static int SameColorInTray(Tray tray, CarColor color)
        {
            int n = 0;
            foreach (var car in tray.Cars)
                if (car.color == color) n++;
            return n;
        }

        private void CollectMovable(GameSession session)
        {
            movable.Clear();
            for (int r = 0; r < session.board.Rows; r++)
                for (int c = 0; c < session.board.Cols; c++)
                    if (session.HasEyes(r, c)) movable.Add(session.board[r, c].car);
        }
    }

    public static class WinRateMeter
    {
        public const int DefaultGames = 1000;
        public const int DefaultTray = 7;

        /// <summary>Plays every game on a copy of <paramref name="start"/>, which stays untouched. The tray size is the
        /// one the session was built with.</summary>
        public static float WinRate(GameSession start, BotProfile profile, int games = DefaultGames, int seed = 0)
        {
            var bot = new Bot(profile);
            int wins = 0;
            for (int i = 0; i < games; i++)
                if (bot.Play(start.Clone(), new System.Random(seed + i)) == GamePhase.Won) wins++;
            return (float)wins / games;
        }

        // The level is parsed (and validated) once, not once per game: every game starts from the same board.
        public static float WinRate(Func<int, GameSession> newSession, BotProfile profile,
                                    int games = DefaultGames, int seed = 0, int tray = DefaultTray) =>
            WinRate(newSession(tray), profile, games, seed);

        public static float WinRate(string[] grid, string[] colors, TunnelData[] tunnels, BotProfile profile,
                                    int games = DefaultGames, int seed = 0, int tray = DefaultTray) =>
            WinRate(k => BoardParser.Parse(grid, colors, tunnels, k), profile, games, seed, tray);
    }
}
