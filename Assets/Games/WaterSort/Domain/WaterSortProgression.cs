using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Statue.Core;

namespace Statue.WaterSort
{
    public sealed class WaterSortProgression
    {
        public const int StoryRewardCoins = 10;
        public const int DailyRewardCoins = 12;
        public static readonly DateTimeOffset DailyEpoch = new DateTimeOffset(2026, 12, 7, 0, 0, 0, TimeSpan.Zero);

        private const string StoryRewardPrefix = "level:";
        private const string DailyRewardPrefix = "daily:";
        private const string AchievementRewardPrefix = "achievement:";
        private const int DailySeed = 20261207;

        // This season always uses the validated v1 layouts, including after story catalog expansions.
        private static readonly string[] DailyLevelIds = Enumerable.Range(11, 90)
            .Where(number => number != 26)
            .Select(number => "v1-" + number.ToString("D4", CultureInfo.InvariantCulture))
            .ToArray();

        private readonly string[] storyLevelIds;
        private readonly Dictionary<string, int> storyIndices;
        private readonly Dictionary<string, ReefZone> zonesById;
        private readonly Dictionary<string, ReefItem> itemsBySku;
        private readonly EarnableCatalog shop;
        private readonly DailySchedule dailySchedule;

        public IReadOnlyList<ReefZone> Zones { get; }
        public IReadOnlyList<ReefItem> Items { get; }
        public IReadOnlyList<WaterSortAchievement> Achievements { get; }

        public WaterSortProgression(IEnumerable<string> storyLevelIds,
            IEnumerable<ReefZone> zones = null, IEnumerable<ReefItem> items = null,
            IEnumerable<WaterSortAchievement> achievements = null)
        {
            this.storyLevelIds = storyLevelIds?.ToArray() ?? throw new ArgumentNullException(nameof(storyLevelIds));
            if (this.storyLevelIds.Any(string.IsNullOrWhiteSpace))
                throw new ArgumentException("Story levels need stable IDs.", nameof(storyLevelIds));

            storyIndices = new Dictionary<string, int>(StringComparer.Ordinal);
            for (int i = 0; i < this.storyLevelIds.Length; i++)
                storyIndices.Add(this.storyLevelIds[i], i);
            if (DailyLevelIds.Any(id => !storyIndices.ContainsKey(id)))
                throw new ArgumentException("The story catalog is missing a level used by the current daily schedule.",
                    nameof(storyLevelIds));

            dailySchedule = new DailySchedule(DailyEpoch, DailyLevelIds.Length, DailySeed);
            Zones = Array.AsReadOnly((zones ?? DefaultZones()).ToArray());
            Items = Array.AsReadOnly((items ?? DefaultItems()).ToArray());
            Achievements = Array.AsReadOnly((achievements ?? DefaultAchievements()).ToArray());
            zonesById = Zones.ToDictionary(zone => zone.Id, StringComparer.Ordinal);
            itemsBySku = Items.ToDictionary(item => item.Sku, StringComparer.Ordinal);
            if (Achievements.Select(achievement => achievement.Id).Distinct(StringComparer.Ordinal).Count() !=
                Achievements.Count)
                throw new ArgumentException("Achievement IDs must be unique.", nameof(achievements));

            shop = new EarnableCatalog(Items.Select(item => new KeyValuePair<string, int>(item.Sku, item.Cost)));
        }

        public int LastUnlockedStoryIndex(ProgressData data, WaterSortProgress state = null)
        {
            int highest = Math.Max(data.level, state?.storyUnlocked ?? 0);
            foreach (string reward in data.rewards)
            {
                if (TryGetStoryIndex(reward, out int index))
                    highest = Math.Max(highest, index + 1);
            }
            return Math.Max(0, Math.Min(highest, storyLevelIds.Length - 1));
        }

        public void RememberStoryUnlocks(ProgressData data, WaterSortProgress state) =>
            state.storyUnlocked = LastUnlockedStoryIndex(data, state);

        public bool CanPlayStory(ProgressData data, int index, WaterSortProgress state = null) =>
            index >= 0 && index <= LastUnlockedStoryIndex(data, state);

        public bool IsStoryCompleted(ProgressData data, int index) =>
            index >= 0 && index < storyLevelIds.Length &&
            data.rewards.Contains(StoryRewardPrefix + storyLevelIds[index]);

        public int StoryWins(ProgressData data) =>
            data.rewards.Distinct(StringComparer.Ordinal).Count(reward => TryGetStoryIndex(reward, out _));

        public bool CompleteStory(ProgressData data, WaterSortProgress state, int index)
        {
            if (!CanPlayStory(data, index, state))
                return false;

            bool earned = Economy.Grant(data, StoryRewardPrefix + storyLevelIds[index], StoryRewardCoins);
            RememberStoryUnlocks(data, state);
            GrantEarnedAchievements(data, state);
            return earned;
        }

        public int AvailableDailyDays(DateTimeOffset now) => dailySchedule.AvailableDays(now);

        public DailyChallenge Daily(DateTimeOffset now, int daysAgo = 0)
        {
            string day = dailySchedule.DayAt(now, daysAgo);
            return TryDaily(day, now, out var challenge) ? challenge : null;
        }

        public bool TryDaily(string day, DateTimeOffset now, out DailyChallenge challenge)
        {
            challenge = null;
            if (!dailySchedule.TryGetIndex(day, now, out int index))
                return false;

            string levelId = DailyLevelIds[index];
            challenge = new DailyChallenge(day, levelId, storyIndices[levelId]);
            return true;
        }

        public bool IsDailyCompleted(ProgressData data, string day) =>
            dailySchedule.TryGetIndex(day, out _) && data.rewards.Contains(DailyRewardPrefix + day);

        public int DailyWins(ProgressData data) => data.rewards
            .Distinct(StringComparer.Ordinal)
            .Count(reward => reward.StartsWith(DailyRewardPrefix, StringComparison.Ordinal) &&
                dailySchedule.TryGetIndex(reward.Substring(DailyRewardPrefix.Length), out _));

        public bool CompleteDaily(ProgressData data, WaterSortProgress state, DailyChallenge challenge)
        {
            if (challenge == null || !dailySchedule.TryGetIndex(challenge.Day, out int index) ||
                DailyLevelIds[index] != challenge.LevelId)
                return false;

            bool earned = Economy.Grant(data, DailyRewardPrefix + challenge.Day, DailyRewardCoins);
            GrantEarnedAchievements(data, state);
            return earned;
        }

        public DailyAttempt FindDailyAttempt(WaterSortProgress state, string day) =>
            state.dailyAttempts?.FirstOrDefault(attempt => attempt != null && attempt.day == day);

        public bool SaveDailyAttempt(WaterSortProgress state, string day, SavedPuzzle puzzle)
        {
            if (!dailySchedule.TryGetIndex(day, out int index) || puzzle == null ||
                puzzle.levelId != DailyLevelIds[index] || puzzle.contentVersion != DailyChallenge.CurrentPuzzleVersion ||
                puzzle.moves == null || puzzle.moves.Length % 2 != 0)
                return false;

            var saved = new DailyAttempt { day = day, puzzle = DailyAttempt.CopyPuzzle(puzzle) };
            state.dailyAttempts = (state.dailyAttempts ?? Array.Empty<DailyAttempt>())
                .Where(attempt => attempt != null && attempt.day != day)
                .Append(saved).ToArray();
            return true;
        }

        public bool IsZoneUnlocked(ProgressData data, string zoneId) =>
            zoneId != null && zonesById.TryGetValue(zoneId, out var zone) && StoryWins(data) >= zone.RequiredStoryWins;

        public bool IsItemUnlocked(ProgressData data, string sku) =>
            sku != null && itemsBySku.TryGetValue(sku, out var item) && StoryWins(data) >= item.RequiredStoryWins;

        public bool TryBuy(ProgressData data, string sku) =>
            IsItemUnlocked(data, sku) && shop.TryBuy(data, sku);

        public ReefPlacement GetPlacementAt(WaterSortProgress state, string zoneId, string siteId) =>
            state.placements?.FirstOrDefault(placement =>
                placement != null && placement.zoneId == zoneId && placement.siteId == siteId);

        public bool TryPlace(ProgressData data, WaterSortProgress state, string sku, string zoneId, string siteId)
        {
            if (sku == null || !itemsBySku.ContainsKey(sku) || !data.owned.Contains(sku) ||
                !IsZoneUnlocked(data, zoneId) || !zonesById[zoneId].Sites.Any(site => site.Id == siteId) ||
                GetPlacementAt(state, zoneId, siteId) != null)
                return false;

            var placement = new ReefPlacement { sku = sku, zoneId = zoneId, siteId = siteId };
            state.placements = (state.placements ?? Array.Empty<ReefPlacement>())
                .Where(previous => previous != null && previous.sku != sku)
                .Append(placement).ToArray();
            GrantEarnedAchievements(data, state);
            return true;
        }

        public bool RemovePlacement(WaterSortProgress state, string sku)
        {
            var placements = state.placements ?? Array.Empty<ReefPlacement>();
            var remaining = placements.Where(placement => placement == null || placement.sku != sku).ToArray();
            if (remaining.Length == placements.Length)
                return false;

            state.placements = remaining;
            return true;
        }

        public int AchievementProgress(ProgressData data, WaterSortProgress state, WaterSortAchievement achievement)
        {
            switch (achievement.Measure)
            {
                case AchievementMeasure.StoryWins:
                    return StoryWins(data);
                case AchievementMeasure.DailyWins:
                    return DailyWins(data);
                case AchievementMeasure.PlacedPieces:
                    return state.placements?.Count(placement => placement != null) ?? 0;
                case AchievementMeasure.RestoredZones:
                    return Zones.Count(zone => zone.Sites.All(site => GetPlacementAt(state, zone.Id, site.Id) != null));
                default:
                    throw new ArgumentOutOfRangeException(nameof(achievement));
            }
        }

        public bool HasAchievement(ProgressData data, WaterSortAchievement achievement) =>
            data.rewards.Contains(AchievementRewardPrefix + achievement.Id);

        public int GrantEarnedAchievements(ProgressData data, WaterSortProgress state)
        {
            int earned = 0;
            foreach (var achievement in Achievements)
            {
                if (AchievementProgress(data, state, achievement) >= achievement.Target &&
                    Economy.Grant(data, AchievementRewardPrefix + achievement.Id, achievement.RewardCoins))
                    earned += achievement.RewardCoins;
            }
            return earned;
        }

        private bool TryGetStoryIndex(string reward, out int index)
        {
            index = -1;
            return reward.StartsWith(StoryRewardPrefix, StringComparison.Ordinal) &&
                storyIndices.TryGetValue(reward.Substring(StoryRewardPrefix.Length), out index);
        }

        private static ReefZone[] DefaultZones() => new[]
        {
            new ReefZone("shallows", "Glass Shallows", 0,
                new ReefSite("crest", "Sunlit Crest"), new ReefSite("bed", "Pebble Bed"),
                new ReefSite("hollow", "Tide Hollow")),
            new ReefZone("kelp_garden", "Kelp Garden", 5,
                new ReefSite("trail", "Kelp Trail"), new ReefSite("fan", "Open Current"),
                new ReefSite("shelter", "Grass Shelter")),
            new ReefZone("twilight", "Twilight Reef", 15,
                new ReefSite("arch", "Dusk Arch"), new ReefSite("ledge", "Quiet Ledge"),
                new ReefSite("cove", "Twilight Cove"))
        };

        private static ReefItem[] DefaultItems() => new[]
        {
            new ReefItem("coral", "Branch Coral", 20, 0), new ReefItem("kelp", "Ribbon Kelp", 20, 0),
            new ReefItem("shell", "Spiral Shell", 20, 0), new ReefItem("starfish", "Cushion Star", 25, 5),
            new ReefItem("sea_fan", "Sea Fan", 35, 5), new ReefItem("anemone", "Sea Anemone", 35, 5),
            new ReefItem("moon_jelly", "Moon Jelly", 45, 15), new ReefItem("seahorse", "Seahorse", 55, 15),
            new ReefItem("glass_sponge", "Glass Sponge", 50, 15)
        };

        private static WaterSortAchievement[] DefaultAchievements() => new[]
        {
            new WaterSortAchievement("story_five", "Clear Currents", "Complete five story puzzles.",
                AchievementMeasure.StoryWins, 5, 15),
            new WaterSortAchievement("story_twenty", "Reef Keeper", "Complete twenty story puzzles.",
                AchievementMeasure.StoryWins, 20, 35),
            new WaterSortAchievement("first_placement", "A Living Reef", "Place your first reef piece.",
                AchievementMeasure.PlacedPieces, 1, 5),
            new WaterSortAchievement("zone_complete", "Room to Grow", "Fill all sites in a reef zone.",
                AchievementMeasure.RestoredZones, 1, 20),
            new WaterSortAchievement("daily_three", "Gentle Rhythm", "Complete three daily puzzles at any pace.",
                AchievementMeasure.DailyWins, 3, 15),
            new WaterSortAchievement("daily_ten", "Tide Reader", "Complete ten daily puzzles at any pace.",
                AchievementMeasure.DailyWins, 10, 25)
        };
    }
}
