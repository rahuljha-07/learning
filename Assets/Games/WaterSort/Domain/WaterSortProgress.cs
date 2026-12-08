using System;
using System.Linq;

namespace Statue.WaterSort
{
    [Serializable]
    public sealed class WaterSortProgress
    {
        public const int CurrentVersion = 1;
        public int version = CurrentVersion;
        public bool tutorialComplete;
        public int storyUnlocked;
        public string activeDaily;
        public DailyAttempt[] dailyAttempts = Array.Empty<DailyAttempt>();
        public ReefPlacement[] placements = Array.Empty<ReefPlacement>();

        public WaterSortProgress Copy() => new WaterSortProgress
        {
            version = version,
            tutorialComplete = tutorialComplete,
            storyUnlocked = storyUnlocked,
            activeDaily = activeDaily,
            dailyAttempts = (dailyAttempts ?? Array.Empty<DailyAttempt>()).Select(attempt => attempt?.Copy()).ToArray(),
            placements = (placements ?? Array.Empty<ReefPlacement>()).Select(placement => placement?.Copy()).ToArray()
        };
    }

    [Serializable]
    public sealed class DailyAttempt
    {
        public string day;
        public SavedPuzzle puzzle;

        internal DailyAttempt Copy() => new DailyAttempt { day = day, puzzle = CopyPuzzle(puzzle) };

        internal static SavedPuzzle CopyPuzzle(SavedPuzzle value) => value == null ? null : new SavedPuzzle
        {
            levelId = value.levelId,
            contentVersion = value.contentVersion,
            moves = value.moves == null ? null : (int[])value.moves.Clone()
        };
    }

    [Serializable]
    public sealed class ReefPlacement
    {
        public string sku;
        public string zoneId;
        public string siteId;

        internal ReefPlacement Copy() => new ReefPlacement { sku = sku, zoneId = zoneId, siteId = siteId };
    }
}
