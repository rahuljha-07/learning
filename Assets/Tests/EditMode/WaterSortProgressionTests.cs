using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using NUnit.Framework;
using Statue.Core;
using Statue.WaterSort;
#if UNITY_EDITOR
using UnityEngine;
#else
using System.Text.Json;
#endif

public sealed class WaterSortProgressionTests
{
    private static readonly DateTimeOffset Epoch = WaterSortProgression.DailyEpoch;
    private static readonly string[] StoryIds = Enumerable.Range(1, 100)
        .Select(number => "v1-" + number.ToString("D4", CultureInfo.InvariantCulture)).ToArray();

    [Test]
    public void StoryWinsUnlockTheNextPuzzleAndAwardEachStableIdOnce()
    {
        var rules = new WaterSortProgression(StoryIds);
        var data = new ProgressData();
        var state = new WaterSortProgress();

        Assert.That(rules.CanPlayStory(data, 0, state), Is.True);
        Assert.That(rules.CanPlayStory(data, 1, state), Is.False);
        Assert.That(rules.CompleteStory(data, state, 1), Is.False);
        Assert.That(rules.CompleteStory(data, state, 0), Is.True);
        Assert.That(rules.CompleteStory(data, state, 0), Is.False);
        Assert.That(rules.CanPlayStory(data, 1, state), Is.True);
        Assert.That(rules.IsStoryCompleted(data, 0), Is.True);
        Assert.That(rules.StoryWins(data), Is.EqualTo(1));
        Assert.That(data.coins, Is.EqualTo(10));
        Assert.That(data.rewards, Is.EqualTo(new[] { "level:v1-0001" }));
    }

    [Test]
    public void LegacyStoryCursorKeepsItsUnlocksAfterReplayingAnEarlierPuzzle()
    {
        var rules = new WaterSortProgression(StoryIds);
        var data = new ProgressData { level = 8 };
        var state = new WaterSortProgress();

        rules.RememberStoryUnlocks(data, state);
        data.level = 1;

        Assert.That(rules.LastUnlockedStoryIndex(data, state), Is.EqualTo(8));
        Assert.That(rules.CanPlayStory(data, 8, state), Is.True);
        Assert.That(rules.CanPlayStory(data, 9, state), Is.False);
    }

    [Test]
    public void DailyArchiveUsesUtcAndRejectsFutureAndPreseasonDates()
    {
        var rules = new WaterSortProgression(StoryIds);
        var now = new DateTimeOffset(2026, 12, 10, 20, 15, 0, TimeSpan.FromHours(-5));

        Assert.That(rules.AvailableDailyDays(now), Is.EqualTo(5));
        Assert.That(rules.Daily(now).Day, Is.EqualTo("2026-12-11"));
        Assert.That(rules.Daily(now, 4).Day, Is.EqualTo("2026-12-07"));
        Assert.That(rules.Daily(now, 5), Is.Null);
        Assert.That(rules.Daily(Epoch.AddMinutes(-1)), Is.Null);
        Assert.That(rules.TryDaily("2026-12-12", now, out _), Is.False);
        Assert.That(rules.TryDaily("2026-12-06", now, out _), Is.False);
        Assert.That(rules.TryDaily("2026-2-03", now, out _), Is.False);
    }

    [Test]
    public void ExpandedOrReorderedStoryCatalogKeepsDailyAssignmentByStableId()
    {
        var original = new WaterSortProgression(StoryIds);
        var expanded = new WaterSortProgression(StoryIds.Reverse().Append("v1-0101"));

        var dayIds = new string[89];
        for (int day = 0; day < dayIds.Length; day++)
        {
            DateTimeOffset now = Epoch.AddDays(day);
            var expected = original.Daily(now);
            var actual = expanded.Daily(now);
            dayIds[day] = actual.LevelId;
            Assert.That(actual.LevelId, Is.EqualTo(expected.LevelId), expected.Day);
            Assert.That(actual.StoryIndex, Is.EqualTo(99 - expected.StoryIndex), expected.Day);
            Assert.That(actual.PuzzleVersion, Is.EqualTo(expected.PuzzleVersion), expected.Day);
        }

        Assert.That(dayIds.Distinct().Count(), Is.EqualTo(dayIds.Length));
        Assert.That(dayIds, Does.Not.Contain("v1-0026"));
    }

    [Test]
    public void ArchivedDailyRewardsAndAchievementsAreIndependentOfStoryAndIdempotent()
    {
        var rules = new WaterSortProgression(StoryIds);
        var data = new ProgressData();
        var state = new WaterSortProgress();
        var now = Epoch.AddDays(16);
        foreach (int daysAgo in new[] { 15, 4, 0 })
        {
            var challenge = rules.Daily(now, daysAgo);
            Assert.That(rules.CompleteDaily(data, state, challenge), Is.True);
            Assert.That(rules.CompleteDaily(data, state, challenge), Is.False);
            Assert.That(rules.IsDailyCompleted(data, challenge.Day), Is.True);
        }

        var achievement = rules.Achievements.Single(item => item.Id == "daily_three");
        Assert.That(rules.DailyWins(data), Is.EqualTo(3));
        Assert.That(rules.StoryWins(data), Is.Zero);
        Assert.That(rules.AchievementProgress(data, state, achievement), Is.EqualTo(3));
        Assert.That(rules.HasAchievement(data, achievement), Is.True);
        Assert.That(rules.GrantEarnedAchievements(data, state), Is.Zero);
        Assert.That(data.coins, Is.EqualTo(3 * WaterSortProgression.DailyRewardCoins + achievement.RewardCoins));
    }

    [Test]
    public void RepeatedDailyBoardEarnsSeparatelyForEachDateInTheArchive()
    {
        var rules = new WaterSortProgression(StoryIds);
        var data = new ProgressData();
        var state = new WaterSortProgress();
        var now = Epoch.AddDays(89);
        var original = rules.Daily(now, daysAgo: 89);
        var recurring = rules.Daily(now);

        Assert.That(recurring.LevelId, Is.EqualTo(original.LevelId));
        Assert.That(recurring.Day, Is.Not.EqualTo(original.Day));
        Assert.That(rules.CompleteDaily(data, state, original), Is.True);
        Assert.That(rules.CompleteDaily(data, state, recurring), Is.True);
        Assert.That(rules.CompleteDaily(data, state, original), Is.False);
        Assert.That(rules.CompleteDaily(data, state, recurring), Is.False);
        Assert.That(rules.DailyWins(data), Is.EqualTo(2));
        Assert.That(data.coins, Is.EqualTo(2 * WaterSortProgression.DailyRewardCoins));
    }

    [Test]
    public void DailyAttemptsKeepIndependentBoardsAndCopyTheirMoves()
    {
        var rules = new WaterSortProgression(StoryIds);
        var state = new WaterSortProgress();
        var one = rules.Daily(Epoch);
        var two = rules.Daily(Epoch.AddDays(1));
        var initial = new Puzzle(2, new[] { new[] { 1, 2 }, new[] { 2, 1 }, Array.Empty<int>() });
        var firstBoard = new PuzzleSession(one.CreatePuzzle(initial));
        var firstHint = Solver.Solve(firstBoard.Current).Path[0];
        Assert.That(firstBoard.TryPour(firstHint.From, firstHint.To), Is.True);
        var first = SavedPuzzle.Capture(one.LevelId, one.PuzzleVersion, firstBoard);
        var second = SavedPuzzle.Capture(two.LevelId, two.PuzzleVersion,
            new PuzzleSession(two.CreatePuzzle(initial)));

        Assert.That(rules.SaveDailyAttempt(state, one.Day, second), Is.False);
        Assert.That(rules.SaveDailyAttempt(state, one.Day, first), Is.True);
        Assert.That(rules.SaveDailyAttempt(state, two.Day, second), Is.True);
        first.moves[0] = -1;
        var copy = state.Copy();
        rules.FindDailyAttempt(copy, one.Day).puzzle.moves[0] = -1;

        var saved = rules.FindDailyAttempt(state, one.Day).puzzle;
        var resumed = saved.Restore(one.CreatePuzzle(initial));
        Assert.That(resumed.Current.Key(), Is.EqualTo(firstBoard.Current.Key()));
        Assert.That(resumed.MoveCount, Is.EqualTo(1));
        Assert.That(rules.FindDailyAttempt(state, two.Day).puzzle.moves, Is.Empty);
    }

    [Test]
    public void ReefPurchasesAndSitesFollowStoryUnlocksAndOwnedItems()
    {
        var rules = new WaterSortProgression(StoryIds);
        var data = new ProgressData();
        var state = new WaterSortProgress();

        Assert.That(rules.IsZoneUnlocked(data, "shallows"), Is.True);
        Assert.That(rules.IsZoneUnlocked(data, "kelp_garden"), Is.False);
        Assert.That(rules.TryBuy(data, "coral"), Is.False);
        Assert.That(rules.TryPlace(data, state, "coral", "shallows", "crest"), Is.False);
        for (int index = 0; index < 5; index++)
            Assert.That(rules.CompleteStory(data, state, index), Is.True);

        Assert.That(data.coins, Is.EqualTo(65));
        Assert.That(rules.IsZoneUnlocked(data, "kelp_garden"), Is.True);
        Assert.That(rules.IsZoneUnlocked(data, "twilight"), Is.False);
        Assert.That(rules.TryBuy(data, "coral"), Is.True);
        Assert.That(rules.TryBuy(data, "coral"), Is.False);
        Assert.That(rules.TryBuy(data, "starfish"), Is.True);
        Assert.That(rules.TryBuy(data, "moon_jelly"), Is.False);
        Assert.That(rules.TryPlace(data, state, "coral", "shallows", "crest"), Is.True);
        Assert.That(rules.TryPlace(data, state, "starfish", "shallows", "crest"), Is.False);
        Assert.That(rules.TryPlace(data, state, "coral", "twilight", "arch"), Is.False);
        Assert.That(rules.TryPlace(data, state, "coral", "kelp_garden", "trail"), Is.True);
        Assert.That(rules.GetPlacementAt(state, "shallows", "crest"), Is.Null);
        Assert.That(rules.GetPlacementAt(state, "kelp_garden", "trail").sku, Is.EqualTo("coral"));
        Assert.That(rules.RemovePlacement(state, "coral"), Is.True);
        Assert.That(rules.RemovePlacement(state, "coral"), Is.False);
        Assert.That(data.owned, Does.Contain("coral"));
        Assert.That(data.coins, Is.EqualTo(25));
        Assert.That(data.rewards.Count(id => id == "achievement:first_placement"), Is.EqualTo(1));
    }

    [Test]
    public void ConfigurableZoneAchievementSurvivesRelocatingRestoration()
    {
        var zones = new[]
        {
            new ReefZone("one", "One", 0, new ReefSite("first", "First")),
            new ReefZone("two", "Two", 0, new ReefSite("second", "Second"))
        };
        var achievement = new WaterSortAchievement("finished", "Finished", "Restore a zone.",
            AchievementMeasure.RestoredZones, 1, 7);
        var rules = new WaterSortProgression(StoryIds, zones,
            new[] { new ReefItem("sculpture", "Sculpture", 4, 0) }, new[] { achievement });
        var data = new ProgressData { coins = 4 };
        var state = new WaterSortProgress();

        Assert.That(rules.TryBuy(data, "sculpture"), Is.True);
        Assert.That(rules.TryPlace(data, state, "sculpture", "one", "first"), Is.True);
        Assert.That(rules.HasAchievement(data, achievement), Is.True);
        Assert.That(rules.TryPlace(data, state, "sculpture", "two", "second"), Is.True);
        Assert.That(rules.GetPlacementAt(state, "one", "first"), Is.Null);
        Assert.That(rules.AchievementProgress(data, state, achievement), Is.EqualTo(1));
        Assert.That(data.coins, Is.EqualTo(7));
    }

    [Test]
    public void StoryAloneCanFundAndRestoreEveryConfiguredZone()
    {
        var rules = new WaterSortProgression(StoryIds);
        var data = new ProgressData();
        var state = new WaterSortProgress();

        for (int index = 0; index < StoryIds.Length && data.owned.Count < rules.Items.Count; index++)
        {
            Assert.That(rules.CompleteStory(data, state, index), Is.True);
            foreach (var item in rules.Items.Where(item => !data.owned.Contains(item.Sku)))
                rules.TryBuy(data, item.Sku);
            Assert.That(data.coins, Is.GreaterThanOrEqualTo(0));
        }

        Assert.That(data.owned, Is.EquivalentTo(rules.Items.Select(item => item.Sku)));
        Assert.That(rules.DailyWins(data), Is.Zero);

        var items = new Queue<ReefItem>(rules.Items);
        foreach (var zone in rules.Zones)
        {
            Assert.That(rules.IsZoneUnlocked(data, zone.Id), Is.True);
            foreach (var site in zone.Sites)
            {
                var item = items.Dequeue();
                Assert.That(rules.TryPlace(data, state, item.Sku, zone.Id, site.Id), Is.True);
                Assert.That(rules.GetPlacementAt(state, zone.Id, site.Id).sku, Is.EqualTo(item.Sku));
            }
        }

        var restored = rules.Achievements.Single(achievement => achievement.Measure == AchievementMeasure.RestoredZones);
        Assert.That(rules.AchievementProgress(data, state, restored), Is.EqualTo(rules.Zones.Count));
        Assert.That(rules.HasAchievement(data, restored), Is.True);
        Assert.That(data.rewards.Count(reward => reward == "achievement:" + restored.Id), Is.EqualTo(1));
    }

    [Test]
    public void SaveKeepsLegacyStoryAndOpaqueProgressionPayloadInTheSameTransaction()
    {
        string directory = Path.Combine(Path.GetTempPath(), "statue-progression-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            var rules = new WaterSortProgression(StoryIds);
            string path = Path.Combine(directory, "progress.json");
            const string legacy = "{\"version\":1,\"coins\":20,\"level\":0,\"rewards\":[],\"owned\":[]}";
            File.WriteAllText(path, legacy);
            var store = new FileProgressStore(path, Decode<ProgressData>, Encode);
            var data = store.Load();
            Assert.That(data.extension, Is.Null.Or.Empty);
            var state = new WaterSortProgress { tutorialComplete = true };
            var initial = new Puzzle(2, new[] { new[] { 1, 2 }, new[] { 2, 1 }, Array.Empty<int>() });
            data.session = Encode(SavedPuzzle.Capture(StoryIds[0], 1, new PuzzleSession(initial)));
            var challenge = rules.Daily(Epoch);
            state.activeDaily = challenge.Day;
            var daily = new PuzzleSession(challenge.CreatePuzzle(initial));
            foreach (var move in Solver.Solve(daily.Current).Path)
                Assert.That(daily.TryPour(move.From, move.To), Is.True);
            Assert.That(rules.SaveDailyAttempt(state, challenge.Day,
                SavedPuzzle.Capture(challenge.LevelId, challenge.PuzzleVersion, daily)), Is.True);
            Assert.That(rules.CompleteDaily(data, state, challenge), Is.True);
            Assert.That(rules.TryBuy(data, "coral"), Is.True);
            Assert.That(rules.TryPlace(data, state, "coral", "shallows", "crest"), Is.True);
            data.extension = Encode(state);
            store.Save(data.Copy());

            var recovered = new FileProgressStore(path, Decode<ProgressData>, Encode).Load();
            var recoveredState = Decode<WaterSortProgress>(recovered.extension);
            Assert.That(File.ReadAllText(path), Is.EqualTo(legacy));
            Assert.That(recovered.coins, Is.EqualTo(17));
            Assert.That(recoveredState.tutorialComplete, Is.True);
            Assert.That(recoveredState.activeDaily, Is.EqualTo(challenge.Day));
            Assert.That(recoveredState.placements.Single().sku, Is.EqualTo("coral"));
            Assert.That(rules.IsDailyCompleted(recovered, challenge.Day), Is.True);
            Assert.That(rules.FindDailyAttempt(recoveredState, challenge.Day).puzzle
                .Restore(challenge.CreatePuzzle(initial)).Current.Solved, Is.True);
            Assert.That(Decode<SavedPuzzle>(recovered.session).Restore(initial).Current.Key(),
                Is.EqualTo(initial.Key()));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    private static string Encode<T>(T value) =>
#if UNITY_EDITOR
        JsonUtility.ToJson(value);
#else
        JsonSerializer.Serialize(value, new JsonSerializerOptions { IncludeFields = true });
#endif

    private static T Decode<T>(string json) =>
#if UNITY_EDITOR
        JsonUtility.FromJson<T>(json);
#else
        JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions { IncludeFields = true });
#endif
}
