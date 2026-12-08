using System;
using System.IO;
using NUnit.Framework;
using Statue.Core;
using Statue.WaterSort;
#if UNITY_EDITOR
using UnityEngine;
#else
using System.Text.Json;
#endif

public class ProgressStoreTests
{
    private string directory;
    private string PathToSave => Path.Combine(directory, "progress.json");

    [SetUp]
    public void CreateDirectory()
    {
        directory = Path.Combine(Path.GetTempPath(), "statue-save-tests-" + Guid.NewGuid());
        Directory.CreateDirectory(directory);
    }

    [TearDown]
    public void DeleteDirectory() => Directory.Delete(directory, recursive: true);

    private FileProgressStore Store() => new FileProgressStore(PathToSave, Decode<ProgressData>, Encode);

    private static string Encode<T>(T data)
    {
#if UNITY_EDITOR
        return JsonUtility.ToJson(data);
#else
        return JsonSerializer.Serialize(data, new JsonSerializerOptions { IncludeFields = true });
#endif
    }

    private static T Decode<T>(string json)
    {
#if UNITY_EDITOR
        return JsonUtility.FromJson<T>(json);
#else
        try { return JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions { IncludeFields = true }); }
        catch (JsonException error) { throw new ArgumentException("Malformed JSON.", error); }
#endif
    }

    private static Puzzle Sample() => new Puzzle(2, new[] { new[] { 1, 2 }, new[] { 2, 1 }, Array.Empty<int>() });

    [Test]
    public void LegacyProgressMigratesAndPreservesRewardIdsAndOwnership()
    {
        const string legacy = "{\"version\":1,\"coins\":12,\"level\":4,\"rewards\":[\"level:one\"],\"owned\":[\"kelp\"]}";
        File.WriteAllText(PathToSave, legacy);
        var store = Store();
        var progress = store.Load();
        Assert.AreEqual(ProgressData.CurrentVersion, progress.version);
        Assert.AreEqual(4, progress.level);
        Assert.IsFalse(Economy.Grant(progress, "level:one", 10));
        Assert.IsTrue(Economy.Grant(progress, "level:two", 10));
        store.Save(progress);
        Assert.AreEqual(legacy, File.ReadAllText(PathToSave));
        var reopened = Store().Load();
        Assert.AreEqual(22, reopened.coins);
        CollectionAssert.AreEqual(new[] { "level:one", "level:two" }, reopened.rewards);
        CollectionAssert.AreEqual(new[] { "kelp" }, reopened.owned);
    }

    [Test]
    public void CorruptNewestProgressRecoversAndKeepsLastValidSlotDuringNextWrite()
    {
        var store = Store();
        var progress = store.Load();
        progress.coins = 10;
        store.Save(progress);
        var knownGood = File.ReadAllText(PathToSave);
        progress.coins = 20;
        store.Save(progress);
        File.AppendAllText(PathToSave + ".bak", "corruption");

        var reopened = Store();
        progress = reopened.Load();
        Assert.AreEqual(10, progress.coins);
        progress.coins = 30;
        reopened.Save(progress);
        Assert.AreEqual(knownGood, File.ReadAllText(PathToSave));
        Assert.AreEqual(30, Store().Load().coins);
    }

    [TestCase("StatueSave/")]
    [TestCase("StatueSave/1")]
    [TestCase("StatueSave/garbled ")]
    public void DamagedFormatHeaderDoesNotBlockTheOtherSlot(string damagedHeader)
    {
        var store = Store();
        var progress = store.Load();
        progress.coins = 10;
        store.Save(progress);
        string knownGood = File.ReadAllText(PathToSave);

        progress.coins = 20;
        store.Save(progress);
        File.WriteAllText(PathToSave + ".bak", damagedHeader);

        var reopened = Store();
        var recovered = reopened.Load();
        Assert.That(recovered.coins, Is.EqualTo(10));
        recovered.coins += 5;
        reopened.Save(recovered);

        Assert.That(File.ReadAllText(PathToSave), Is.EqualTo(knownGood));
        Assert.That(Store().Load().coins, Is.EqualTo(15));
    }

    [TestCase(false)]
    [TestCase(true)]
    public void UnpublishedWriteDoesNotChangeCommittedProgress(bool fullyWritten)
    {
        var store = Store();
        var progress = store.Load();
        progress.coins = 10;
        store.Save(progress);
        progress.coins = 20;
        store.Save(progress);
        string next = File.ReadAllText(PathToSave + ".bak");
        File.Move(PathToSave + ".bak", PathToSave + ".tmp");
        if (!fullyWritten)
            File.WriteAllText(PathToSave + ".tmp", next.Substring(0, 12));

        var reopened = Store();
        var recovered = reopened.Load();
        Assert.AreEqual(10, recovered.coins);
        recovered.coins += 5;
        reopened.Save(recovered);
        Assert.AreEqual(15, Store().Load().coins);
    }

    [Test]
    public void FailedTempWriteKeepsOldSaveAvailable()
    {
        var store = Store();
        var progress = store.Load();
        progress.coins = 10;
        store.Save(progress);
        Directory.CreateDirectory(PathToSave + ".tmp");
        progress.coins = 20;
        var error = Assert.Catch(() => store.Save(progress));
        Assert.That(error, Is.InstanceOf<IOException>().Or.InstanceOf<UnauthorizedAccessException>());
        Assert.AreEqual(10, Store().Load().coins);
    }

    [Test]
    public void StaleWriterCannotLoseAnotherWritersProgress()
    {
        var first = Store();
        var second = Store();
        var firstProgress = first.Load();
        var secondProgress = second.Load();
        firstProgress.coins = 50;
        first.Save(firstProgress);
        secondProgress.coins = 25;
        Assert.Throws<IOException>(() => second.Save(secondProgress));
        Assert.AreEqual(50, Store().Load().coins);
    }

    [TestCase("{\"version\":99,\"coins\":45,\"level\":4,\"rewards\":[],\"owned\":[]}")]
    [TestCase("StatueSave/99 ABC\n2\n{}")]
    [TestCase("StatueSave/99")]
    public void UnknownVersionPreservesBothSlots(string future)
    {
        var store = Store();
        var progress = store.Load();
        store.Save(progress);
        var previous = File.ReadAllText(PathToSave);
        File.WriteAllText(PathToSave + ".bak", future);
        Assert.Throws<NotSupportedException>(() => Store().Load());
        Assert.Throws<NotSupportedException>(() => store.Save(progress));
        Assert.AreEqual(previous, File.ReadAllText(PathToSave));
        Assert.AreEqual(future, File.ReadAllText(PathToSave + ".bak"));
    }

    [Test]
    public void SessionCompletionAndItsRewardReopenAsOneCommit()
    {
        var store = Store();
        var progress = store.Load();
        var initial = Sample();
        var session = new PuzzleSession(initial);
        Assert.IsTrue(session.TryPour(0, 2));
        progress.session = Encode(SavedPuzzle.Capture("v1-one", 1, session));
        store.Save(progress);
        store = Store();
        progress = store.Load();
        var saved = Decode<SavedPuzzle>(progress.session);
        Assert.AreEqual("v1-one", saved.levelId);
        Assert.AreEqual(1, saved.contentVersion);
        var resumed = saved.Restore(initial);
        Assert.AreEqual(session.Current.Key(), resumed.Current.Key());
        Assert.AreEqual(1, resumed.MoveCount);
        Assert.IsTrue(resumed.Undo());
        Assert.AreEqual(initial.Key(), resumed.Current.Key());

        foreach (var move in Solver.Solve(resumed.Current).Path)
            Assert.IsTrue(resumed.TryPour(move.From, move.To));
        Assert.IsTrue(resumed.Current.Solved);
        Assert.IsTrue(Economy.Grant(progress, "level:v1-one", 10));
        progress.session = Encode(SavedPuzzle.Capture("v1-one", 1, resumed));
        store.Save(progress);

        var reopened = Store().Load();
        Assert.IsTrue(Decode<SavedPuzzle>(reopened.session).Restore(initial).Current.Solved);
        Assert.IsFalse(Economy.Grant(reopened, "level:v1-one", 10));
        Assert.AreEqual(10, reopened.coins);
        File.Delete(PathToSave + ".bak");
        var previous = Store().Load();
        Assert.IsFalse(Decode<SavedPuzzle>(previous.session).Restore(initial).Current.Solved);
        Assert.AreEqual(0, previous.coins);
        Assert.IsEmpty(previous.rewards);
    }

    [TestCase(new[] { 0 })]
    [TestCase(new[] { 0, 1 })]
    [TestCase(new[] { -1, 2 })]
    public void MalformedOrIllegalSessionRefusesReplay(int[] moves)
    {
        Assert.IsNull(new SavedPuzzle { moves = moves }.Restore(Sample()));
    }
}
