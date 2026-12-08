using System;
using System.Linq;
using System.Threading;
using NUnit.Framework;
using Statue.WaterSort;

public sealed class ReefMusicScoreTests
{
    [Test]
    public void OriginalAmbienceLoopsWithoutASeamAndStaysWithinMixHeadroom()
    {
        var samples = ReefMusicScore.CreateSamples();
        Assert.That(samples.Length, Is.EqualTo(ReefMusicScore.SampleRate * ReefMusicScore.Duration));
        Assert.That(samples.All(sample => !float.IsNaN(sample) && !float.IsInfinity(sample)), Is.True);
        Assert.That(samples.Max(sample => Math.Abs(sample)), Is.InRange(.045f, .23f));
        Assert.That(Math.Abs(samples[0] - samples[samples.Length - 1]), Is.LessThan(.025f));
    }

    [Test]
    public void MusicSynthesisCanBeCanceled()
    {
        var canceled = new CancellationToken(canceled: true);
        Assert.Throws<OperationCanceledException>(() => ReefMusicScore.CreateSamples(canceled));
    }
}
