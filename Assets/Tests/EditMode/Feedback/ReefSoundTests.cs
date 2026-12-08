using System;
using System.Linq;
using NUnit.Framework;
using Statue.WaterSort;

public sealed class ReefSoundTests
{
    [TestCase(ReefCue.Selection, 0.09)]
    [TestCase(ReefCue.Pour, 0.34)]
    [TestCase(ReefCue.Completion, 0.52)]
    public void CueHasQuietEdgesAndBoundedAmplitude(ReefCue cue, double duration)
    {
        var samples = ReefSound.CreateSamples(cue);

        Assert.That(samples.Length, Is.EqualTo((int)Math.Round(duration * ReefSound.SampleRate)));
        Assert.That(samples[0], Is.Zero);
        Assert.That(samples[samples.Length - 1], Is.Zero);
        Assert.That(samples.All(sample => !float.IsNaN(sample) && !float.IsInfinity(sample)), Is.True);
        Assert.That(samples.Max(sample => Math.Abs(sample)), Is.InRange(0.02f, 0.35f));
    }

    [TestCase(ReefCue.Selection)]
    [TestCase(ReefCue.Pour)]
    [TestCase(ReefCue.Completion)]
    public void CueCanBeRecreatedWithoutExternalState(ReefCue cue)
    {
        var original = ReefSound.CreateSamples(cue);
        var repeated = ReefSound.CreateSamples(cue);

        Assert.That(repeated, Is.Not.SameAs(original));
        Assert.That(repeated, Is.EqualTo(original));
    }
}
