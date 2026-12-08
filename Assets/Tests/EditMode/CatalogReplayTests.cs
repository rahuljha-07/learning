using System;
using System.Linq;
using NUnit.Framework;
using Statue.WaterSort;
#if UNITY_EDITOR
using UnityEngine;
#else
using System.IO;
using System.Text.Json;
#endif

public sealed class CatalogReplayTests
{
    [Serializable]
    private sealed class Catalog
    {
        public Level[] levels = Array.Empty<Level>();
    }

    [Serializable]
    private sealed class Level
    {
        public string id = "";
        public int capacity = 0;
        public Tube[] tubes = Array.Empty<Tube>();
        public Pour[] solution = Array.Empty<Pour>();
        public int minimum_pours = 0;

        public Puzzle ToPuzzle() => new Puzzle(capacity, tubes.Select(tube => tube.colors).ToArray());
    }

    [Serializable]
    private sealed class Tube
    {
        public int[] colors = Array.Empty<int>();
    }

    [Serializable]
    private sealed class Pour
    {
        public int from = -1;
        public int to = -1;
    }

    [Test]
    public void ReplaysEveryStoredPythonSolutionThroughCSharpSession()
    {
        foreach (var level in ReadLevels())
        {
            var session = new PuzzleSession(level.ToPuzzle());
            Assert.That(session.Current.Solved, Is.False, level.id);

            for (int step = 0; step < level.solution.Length; step++)
            {
                var pour = level.solution[step];
                Assert.That(session.TryPour(pour.from, pour.to), Is.True, $"{level.id} pour {step + 1}");
            }

            Assert.That(session.Current.Solved, Is.True, level.id);
            Assert.That(session.MoveCount, Is.EqualTo(level.minimum_pours), level.id);
        }
    }

    [Test]
    public void CSharpSolverFindsAndReplaysTheStoredMinimumLengthAcrossTheCatalog()
    {
        foreach (var level in ReadLevels())
        {
            var session = new PuzzleSession(level.ToPuzzle());
            var result = Solver.Solve(session.Current);
            Assert.That(result.Status, Is.EqualTo(SolveStatus.Solved), level.id);
            Assert.That(result.Path.Count, Is.EqualTo(level.minimum_pours), level.id);

            foreach (var move in result.Path)
                Assert.That(session.TryPour(move.From, move.To), Is.True, level.id);

            Assert.That(session.Current.Solved, Is.True, level.id);
        }
    }

    [Test]
    public void EveryDailyBoardInThePinnedRotationSolvesAtItsCatalogMinimum()
    {
        var levels = ReadLevels();
        var rules = new WaterSortProgression(levels.Select(level => level.id));
        for (int day = 0; day < 89; day++)
        {
            var challenge = rules.Daily(WaterSortProgression.DailyEpoch.AddDays(day));
            var original = levels[challenge.StoryIndex];
            var initial = challenge.CreatePuzzle(original.ToPuzzle());
            Assert.That(initial.Key(), Is.EqualTo(challenge.CreatePuzzle(original.ToPuzzle()).Key()), challenge.Day);
            var session = new PuzzleSession(initial);
            var result = Solver.Solve(session.Current);
            Assert.That(result.Status, Is.EqualTo(SolveStatus.Solved), challenge.Day);
            Assert.That(result.Path.Count, Is.EqualTo(original.minimum_pours), challenge.Day);
            foreach (var move in result.Path)
                Assert.That(session.TryPour(move.From, move.To), Is.True, challenge.Day);
            Assert.That(session.Current.Solved, Is.True, challenge.Day);
        }
    }

    private static Level[] ReadLevels()
    {
#if UNITY_EDITOR
        var asset = Resources.Load<TextAsset>("levels");
        Assert.That(asset, Is.Not.Null);
        var catalog = JsonUtility.FromJson<Catalog>(asset.text);
#else
        string json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "levels.json"));
        var catalog = JsonSerializer.Deserialize<Catalog>(json, new JsonSerializerOptions { IncludeFields = true });
#endif
        Assert.That(catalog, Is.Not.Null);
        Assert.That(catalog.levels, Has.Length.AtLeast(100));
        return catalog.levels;
    }
}
