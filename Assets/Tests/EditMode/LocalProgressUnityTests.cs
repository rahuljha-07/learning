using System;
using System.IO;
using NUnit.Framework;
using Statue.Core;
using UnityEngine;
using UnityEngine.TestTools;

public sealed class LocalProgressUnityTests
{
    private const string LegacySave =
        "{\"version\":1,\"coins\":25,\"level\":3,\"rewards\":[\"level:v1-0003\"],\"owned\":[\"coral\"]}";

    private string directory;
    private string path;

    [SetUp]
    public void CreateSaveDirectory()
    {
        directory = Path.Combine(Path.GetTempPath(), "statue-progress-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        path = Path.Combine(directory, "progress.json");
    }

    [TearDown]
    public void RemoveSaveDirectory() => Directory.Delete(directory, recursive: true);

    [Test]
    public void LegacySaveMigratesAndReopensThroughTheUnityCodec()
    {
        File.WriteAllText(path, LegacySave);
        var store = new LocalProgress(path);
        var progress = store.Load();

        AssertLegacyValues(progress);
        progress.session = "saved puzzle";
        store.Save(progress);

        var reopened = new LocalProgress(path).Load();
        AssertLegacyValues(reopened);
        Assert.That(reopened.session, Is.EqualTo("saved puzzle"));
    }

    [Test]
    public void LegacyPrimaryMissingRequiredDataRecoversBackup()
    {
        File.WriteAllText(path, "{\"version\":1,\"level\":3,\"rewards\":[],\"owned\":[]}");
        File.WriteAllText(path + ".bak", LegacySave);

        LogAssert.Expect(LogType.Warning, "Recovered a valid progress save.");
        AssertLegacyValues(new LocalProgress(path).Load());
    }

    private static void AssertLegacyValues(ProgressData progress)
    {
        Assert.That(progress.version, Is.EqualTo(ProgressData.CurrentVersion));
        Assert.That(progress.coins, Is.EqualTo(25));
        Assert.That(progress.level, Is.EqualTo(3));
        Assert.That(progress.rewards, Is.EqualTo(new[] { "level:v1-0003" }));
        Assert.That(progress.owned, Is.EqualTo(new[] { "coral" }));
    }
}
