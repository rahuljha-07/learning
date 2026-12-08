using System;
using System.Collections.Generic;
using System.Linq;

namespace Statue.WaterSort
{
    public sealed class DailyChallenge
    {
        public const int CurrentPuzzleVersion = 1;

        public string Day { get; }
        public string LevelId { get; }
        public int StoryIndex { get; }
        public int PuzzleVersion => CurrentPuzzleVersion;

        internal DailyChallenge(string day, string levelId, int storyIndex)
        {
            Day = day;
            LevelId = levelId;
            StoryIndex = storyIndex;
        }

        // Permuting whole tubes and color names preserves every legal solution.
        public Puzzle CreatePuzzle(Puzzle catalogPuzzle)
        {
            if (catalogPuzzle == null)
                throw new ArgumentNullException(nameof(catalogPuzzle));

            uint random = DaySeed(Day);
            var tubes = catalogPuzzle.Snapshot();
            var colors = tubes.SelectMany(tube => tube).Distinct().OrderBy(color => color).ToArray();
            var shuffledColors = (int[])colors.Clone();
            Shuffle(shuffledColors, ref random);

            var aliases = new Dictionary<int, int>();
            for (int i = 0; i < colors.Length; i++)
                aliases.Add(colors[i], shuffledColors[i]);

            foreach (var tube in tubes)
            {
                for (int i = 0; i < tube.Length; i++)
                    tube[i] = aliases[tube[i]];
            }

            Shuffle(tubes, ref random);
            return new Puzzle(catalogPuzzle.Capacity, tubes);
        }

        private static uint DaySeed(string day)
        {
            uint hash = 2166136261;
            foreach (char character in day)
                hash = unchecked((hash ^ character) * 16777619);

            return hash == 0 ? 2166136261 : hash;
        }

        private static void Shuffle<T>(T[] values, ref uint random)
        {
            for (int i = values.Length - 1; i > 0; i--)
            {
                random ^= random << 13;
                random ^= random >> 17;
                random ^= random << 5;
                int other = (int)(random % (uint)(i + 1));
                (values[i], values[other]) = (values[other], values[i]);
            }
        }
    }
}
