using System;
using System.Collections.Generic;
using System.Globalization;
using NUnit.Framework;
using Statue.Core;

public sealed class GameExperienceTests
{
    private enum Screen { Puzzle, Library, Details }

    [Test]
    public void NavigationReturnsFromDetailsThroughTheLibrary()
    {
        var screens = new Navigation<Screen>(Screen.Puzzle);
        screens.Open(Screen.Library);
        screens.Open(Screen.Library);
        screens.Open(Screen.Details);
        Assert.That(screens.Back(), Is.True);
        Assert.That(screens.Current, Is.EqualTo(Screen.Library));
        Assert.That(screens.Back(), Is.True);
        Assert.That(screens.Current, Is.EqualTo(Screen.Puzzle));
        Assert.That(screens.Back(), Is.False);
    }

    [Test]
    public void LocalizationUsesTranslationWithStableFallback()
    {
        var text = new LocalText(CultureInfo.InvariantCulture, new Dictionary<string, string>
        {
            ["reward"] = "{0} monedas",
            ["unusable"] = "{2}"
        });
        Assert.That(text.Get("reward", "{0} coins", 20), Is.EqualTo("20 monedas"));
        Assert.That(text.Get("other", "Settings"), Is.EqualTo("Settings"));
        Assert.That(text.Get("unusable", "{0} coins", 10), Is.EqualTo("10 coins"));
    }

    [Test]
    public void LocalEventHistoryBoundsAndDefensivelySnapshotsItsEvents()
    {
        var history = new LocalEventHistory(2);
        history.Track("start");
        history.Track("complete", "daily");
        history.Track("closed");
        var events = history.Snapshot();
        Assert.That(events.Length, Is.EqualTo(2));
        Assert.That(events[0].Detail, Is.EqualTo("daily"));
        events[0] = default;
        Assert.That(history.Snapshot()[0].Name, Is.EqualTo("complete"));
    }

    [TestCase(1, int.MinValue)]
    [TestCase(6, 6)]
    public void DailyScheduleRotatesEveryChoiceBeforeReturningToTheFirst(int choices, int seed)
    {
        var epoch = new DateTimeOffset(2027, 1, 25, 0, 0, 0, TimeSpan.Zero);
        var schedule = new DailySchedule(epoch, choices, seed);
        var seen = new HashSet<int>();
        for (int offset = 0; offset < choices; offset++)
        {
            var date = epoch.AddDays(offset);
            Assert.That(schedule.TryGetIndex(schedule.DayAt(date), date, out int assigned), Is.True);
            Assert.That(assigned, Is.InRange(0, choices - 1));
            Assert.That(seen.Add(assigned), Is.True);
        }

        var first = schedule.DayAt(epoch);
        var nextRotation = epoch.AddDays(choices);
        Assert.That(schedule.TryGetIndex(first, nextRotation, out int original), Is.True);
        Assert.That(schedule.TryGetIndex(schedule.DayAt(nextRotation), nextRotation, out int wrapped), Is.True);
        Assert.That(wrapped, Is.EqualTo(original));
    }
}
