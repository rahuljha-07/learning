using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Statue.WaterSort;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public sealed class LevelCatalogBuildValidator : IPreprocessBuildWithReport
{
    private const string CatalogPath = "Assets/Games/WaterSort/Resources/levels.json";
    private const int AcceptedLevelCount = 100;

    [Serializable]
    private sealed class Catalog
    {
        public int version = 0;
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

    public int callbackOrder => -10;

    public void OnPreprocessBuild(BuildReport report) => Validate();

    [MenuItem("Statue/Validate puzzle catalog")]
    public static void Validate()
    {
        var asset = AssetDatabase.LoadAssetAtPath<TextAsset>(CatalogPath);
        if (asset == null)
            throw new BuildFailedException("The Water Sort catalog is missing.");

        var catalog = JsonUtility.FromJson<Catalog>(asset.text);
        if (catalog?.version != 1 || catalog.levels == null || catalog.levels.Length < AcceptedLevelCount)
            throw new BuildFailedException("The Water Sort catalog needs schema 1 and the accepted story levels.");

        var ids = new HashSet<string>(StringComparer.Ordinal);
        var layouts = new HashSet<string>(StringComparer.Ordinal);
        for (int index = 0; index < catalog.levels.Length; index++)
        {
            var level = catalog.levels[index];
            if (level == null || string.IsNullOrWhiteSpace(level.id) || !ids.Add(level.id))
                throw new BuildFailedException($"Catalog slot {index + 1} needs a unique level ID.");
            if (index < AcceptedLevelCount &&
                level.id != "v1-" + (index + 1).ToString("D4", CultureInfo.InvariantCulture))
                throw new BuildFailedException($"Accepted level IDs must stay in their original slots. Check {level.id}.");

            try
            {
                VerifyLevel(level, layouts);
            }
            catch (ArgumentException error)
            {
                throw new BuildFailedException($"{level.id}: {error.Message}");
            }
        }

        Debug.Log($"PASS: Replayed {ids.Count} Water Sort levels through C# rules.");
    }

    private static void VerifyLevel(Level level, HashSet<string> layouts)
    {
        if (level.capacity != 4 || level.tubes == null ||
            level.tubes.Any(tube => tube?.colors == null ||
                (tube.colors.Length != 0 && tube.colors.Length != level.capacity)) ||
            level.tubes.Count(tube => tube.colors.Length == 0) != 2)
            throw new ArgumentException("Expected full tubes and two empty tubes at capacity four.");

        var initial = new Puzzle(level.capacity, level.tubes.Select(tube => tube.colors).ToArray());
        if (initial.Solved || !layouts.Add(initial.Key(canonical: true)))
            throw new ArgumentException("The opening board is solved or duplicates an existing layout.");
        if (level.solution == null || level.solution.Length == 0 || level.minimum_pours != level.solution.Length)
            throw new ArgumentException("The stored solution length is missing or invalid.");

        var session = new PuzzleSession(initial);
        for (int step = 0; step < level.solution.Length; step++)
        {
            var pour = level.solution[step];
            if (pour == null || !session.TryPour(pour.from, pour.to))
                throw new ArgumentException($"Stored solution step {step + 1} is illegal.");
        }
        if (!session.Current.Solved)
            throw new ArgumentException("The stored solution does not solve the board.");
    }
}
