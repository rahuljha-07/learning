using System;
using System.Collections.Generic;
using System.Linq;

namespace Statue.WaterSort
{
    public sealed class ReefSite
    {
        public string Id { get; }
        public string Title { get; }

        public ReefSite(string id, string title)
        {
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Each reef site needs an ID and title.");

            Id = id;
            Title = title;
        }
    }

    public sealed class ReefZone
    {
        public string Id { get; }
        public string Title { get; }
        public int RequiredStoryWins { get; }
        public IReadOnlyList<ReefSite> Sites { get; }

        public ReefZone(string id, string title, int requiredStoryWins, params ReefSite[] sites)
        {
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(title) || requiredStoryWins < 0 ||
                sites == null || sites.Length == 0 || sites.Any(site => site == null) ||
                sites.Select(site => site.Id).Distinct(StringComparer.Ordinal).Count() != sites.Length)
                throw new ArgumentException("Each reef zone needs an ID, title, nonnegative threshold and unique sites.");

            Id = id;
            Title = title;
            RequiredStoryWins = requiredStoryWins;
            Sites = Array.AsReadOnly((ReefSite[])sites.Clone());
        }
    }

    public sealed class ReefItem
    {
        public string Sku { get; }
        public string Title { get; }
        public int Cost { get; }
        public int RequiredStoryWins { get; }

        public ReefItem(string sku, string title, int cost, int requiredStoryWins)
        {
            if (string.IsNullOrWhiteSpace(sku) || string.IsNullOrWhiteSpace(title) || cost <= 0 ||
                requiredStoryWins < 0)
                throw new ArgumentException("Each reef item needs a SKU, title, positive cost and nonnegative threshold.");

            Sku = sku;
            Title = title;
            Cost = cost;
            RequiredStoryWins = requiredStoryWins;
        }
    }

    public enum AchievementMeasure
    {
        StoryWins,
        DailyWins,
        PlacedPieces,
        RestoredZones
    }

    public sealed class WaterSortAchievement
    {
        public string Id { get; }
        public string Title { get; }
        public string Description { get; }
        public int RewardCoins { get; }
        public int Target { get; }
        public AchievementMeasure Measure { get; }

        public WaterSortAchievement(string id, string title, string description, AchievementMeasure measure,
            int target, int rewardCoins)
        {
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(description) || !Enum.IsDefined(typeof(AchievementMeasure), measure) ||
                target <= 0 || rewardCoins <= 0)
                throw new ArgumentException("Each achievement needs an ID, text, a known measure and positive limits.");

            Id = id;
            Title = title;
            Description = description;
            Measure = measure;
            Target = target;
            RewardCoins = rewardCoins;
        }
    }
}
