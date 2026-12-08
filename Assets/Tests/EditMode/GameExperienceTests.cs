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
}
