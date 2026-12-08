using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Statue.Core;
using Statue.WaterSort;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;

public sealed class WaterSortPlayModeUnityTests
{
    [Serializable] private sealed class Catalog { public Level[] levels; }
    [Serializable] private sealed class Level { public string id; public Pour[] solution; }
    [Serializable] private sealed class Pour { public int from; public int to; }

    private string directory;
    private string savePath;
    private WaterSortGame game;
    private int previousFrameRate;
    private ScreenOrientation previousOrientation;

    [UnitySetUp]
    public IEnumerator SetUp()
    {
        previousFrameRate = Application.targetFrameRate;
        previousOrientation = Screen.orientation;
        directory = Path.Combine(Path.GetTempPath(), "statue-play-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        savePath = Path.Combine(directory, "progress.json");
        yield return LaunchGame();
    }

    [UnityTearDown]
    public IEnumerator TearDown()
    {
        if (game != null)
            UnityEngine.Object.Destroy(game.gameObject);
        yield return null;
        Application.targetFrameRate = previousFrameRate;
        if (Screen.orientation != previousOrientation)
            Screen.orientation = previousOrientation;
        Directory.Delete(directory, recursive: true);
    }

    [UnityTest]
    public IEnumerator InvalidPourLeavesBoardAndLegalPourCanBeUndoneAfterReopen()
    {
        Assert.That(Texts(), Does.Contain("Level 1  |  Coins 0  |  Reef pieces 0"));
        Assert.That(Colors(0), Is.EqualTo(new[] { "1", "1", "2", "2" }));
        Assert.That(Colors(2), Is.Empty);

        Click("Tube 1");
        Click("Tube 2");
        Assert.That(Texts(), Does.Contain("Match the top color or use an empty tube."));
        Assert.That(Colors(0), Is.EqualTo(new[] { "1", "1", "2", "2" }));
        Assert.That(File.Exists(savePath), Is.False);

        Click("Tube 1");
        Click("Tube 3");
        Assert.That(Colors(0), Is.EqualTo(new[] { "1", "1" }));
        Assert.That(Colors(2), Is.EqualTo(new[] { "2", "2" }));

        yield return ReopenGame();
        Assert.That(Colors(0), Is.EqualTo(new[] { "1", "1" }));
        Assert.That(Colors(2), Is.EqualTo(new[] { "2", "2" }));
        Click("Undo");
        Assert.That(Colors(0), Is.EqualTo(new[] { "1", "1", "2", "2" }));
        Assert.That(Colors(2), Is.Empty);
    }

    [UnityTest]
    public IEnumerator ReopenedSolvedBoardKeepsExactlyOneRewardWhenReplayed()
    {
        var asset = Resources.Load<TextAsset>("levels");
        Assert.That(asset, Is.Not.Null);
        var level = JsonUtility.FromJson<Catalog>(asset.text).levels[0];

        Solve(level);
        Assert.That(ButtonNamed("Next level"), Is.Not.Null);
        Assert.That(Texts(), Does.Contain("Level 1  |  Coins 10  |  Reef pieces 0"));

        yield return ReopenGame();
        Assert.That(ButtonNamed("Next level"), Is.Not.Null);
        Assert.That(Texts(), Does.Contain("Level 1  |  Coins 10  |  Reef pieces 0"));

        Click("Restart");
        Assert.That(Texts(), Does.Contain("Restart this puzzle?"));
        Click("Keep playing");
        Assert.That(ButtonNamed("Next level"), Is.Not.Null);
        Click("Restart");
        Click("Restart");
        Assert.That(ButtonNamed("Next level"), Is.Null);

        Solve(level);
        Assert.That(ButtonNamed("Next level"), Is.Not.Null);
        var saved = new LocalProgress(savePath).Load();
        Assert.That(saved.coins, Is.EqualTo(10));
        Assert.That(saved.rewards, Is.EqualTo(new[] { "level:" + level.id }));
    }

    [UnityTest]
    public IEnumerator HintReportsAMoveWithoutChangingTheBoard()
    {
        var before = Colors(0);
        var firstTube = ButtonNamed("Tube 1");
        var hintControl = ButtonNamed("Hint");
        Click("Hint");
        float deadline = Time.realtimeSinceStartup + 5;
        while (!HasHint() && Time.realtimeSinceStartup < deadline)
            yield return null;

        Assert.That(HasHint(), Is.True, "No hint was displayed within five seconds.");
        Assert.That(Colors(0), Is.EqualTo(before));
        Assert.That(ButtonNamed("Tube 1"), Is.SameAs(firstTube));
        Assert.That(ButtonNamed("Hint"), Is.SameAs(hintControl));
        Assert.That(hintControl.IsInteractable(), Is.True);
        Assert.That(File.Exists(savePath), Is.False);
    }

    [UnityTest]
    public IEnumerator RaycastClicksReachTubeAndUndoButNotLockedPourControls()
    {
        SetGameField("reducedMotion", false);
        yield return null;
        PointAt("Tube 1", dispatch: true);
        PointAt("Tube 3", dispatch: true);
        Assert.That(File.Exists(savePath), Is.True);
        Assert.That(PointAt("Restart", dispatch: false), Is.Null,
            "A pointer over Restart must not reach it during a pour.");

        game.SendMessage("OnApplicationPause", true);
        game.SendMessage("OnApplicationPause", false);
        yield return null;
        PointAt("Undo", dispatch: true);
        Assert.That(Colors(0), Is.EqualTo(new[] { "1", "1", "2", "2" }));
        Assert.That(Colors(2), Is.Empty);
    }

    [UnityTest]
    public IEnumerator ReducedMotionPourAndUndoReuseThePuzzleWidgets()
    {
        var firstTube = ButtonNamed("Tube 1");
        var undoControl = ButtonNamed("Undo");
        Assert.That(undoControl.IsInteractable(), Is.False);

        Click("Tube 1");
        Click("Tube 3");
        Assert.That(ButtonNamed("Tube 1"), Is.SameAs(firstTube));
        Assert.That(ButtonNamed("Undo"), Is.SameAs(undoControl));
        Assert.That(undoControl.IsInteractable(), Is.True);
        Assert.That(Colors(0), Is.EqualTo(new[] { "1", "1" }));

        Click("Undo");
        Assert.That(ButtonNamed("Tube 1"), Is.SameAs(firstTube));
        Assert.That(ButtonNamed("Undo"), Is.SameAs(undoControl));
        Assert.That(undoControl.IsInteractable(), Is.False);
        Assert.That(Colors(0), Is.EqualTo(new[] { "1", "1", "2", "2" }));
        yield return null;
    }

    [UnityTest]
    public IEnumerator EarnedReefItemAndItsCoinCostSurviveReopen()
    {
        var asset = Resources.Load<TextAsset>("levels");
        Assert.That(asset, Is.Not.Null);
        var levels = JsonUtility.FromJson<Catalog>(asset.text).levels;
        Solve(levels[0]);
        Click("Next level");
        Solve(levels[1]);
        Click("Reef");
        Click("Reef shop");
        Click("coral — 20 coins");
        Click("coral restored");
        Assert.That(Texts(), Does.Contain("0 coins"));
        Click("Back");
        Click("Place at this site");
        Assert.That(Texts(), Does.Contain("Your new placement was saved."));
        Assert.That(new LocalProgress(savePath).Load().coins, Is.EqualTo(5));

        yield return ReopenGame();
        Click("Reef");
        Assert.That(Texts(), Does.Contain("Sunlit Crest holds Branch Coral"));
        Click("Reef shop");
        Assert.That(ButtonNamed("coral restored"), Is.Not.Null);
        Assert.That(Texts(), Does.Contain("5 coins"));
    }

    [UnityTest]
    public IEnumerator DailyBoardAndStoryBoardResumeIndependently()
    {
        Click("Tube 1");
        Click("Tube 3");
        var storyBoard = Board().Current.Key();
        Click("Daily");
        Click("Play daily 2026-12-08");
        var solution = Solver.Solve(Board().Current);
        Assert.That(solution.Status, Is.EqualTo(SolveStatus.Solved));
        var first = solution.Path[0];
        Click("Tube " + (first.From + 1));
        Click("Tube " + (first.To + 1));
        var dailyBoard = Board().Current.Key();
        Assert.That(dailyBoard, Is.Not.EqualTo(storyBoard));

        yield return ReopenGame();
        Assert.That(Board().Current.Key(), Is.EqualTo(dailyBoard));
        Click("Resume story");
        Assert.That(Board().Current.Key(), Is.EqualTo(storyBoard));
        Click("Daily");
        Click("Play daily 2026-12-08");
        Assert.That(Board().Current.Key(), Is.EqualTo(dailyBoard));
    }

    [UnityTest]
    public IEnumerator AnimatedPourLocksControlsAndPauseShowsTheCommittedBoard()
    {
        SetGameField("reducedMotion", false);
        Click("Tube 1");
        Click("Tube 3");

        Assert.That(ButtonNamed("Tube 1").IsInteractable(), Is.False);
        Assert.That(ButtonNamed("Restart").IsInteractable(), Is.False);
        Click("Restart");
        Assert.That(Texts(), Does.Not.Contain("Restart this puzzle?"));
        Assert.That(File.Exists(savePath), Is.True);

        game.SendMessage("OnApplicationPause", true);
        yield return null;

        Assert.That(ButtonNamed("Restart").IsInteractable(), Is.True);
        Assert.That(Colors(0), Is.EqualTo(new[] { "1", "1" }));
        Assert.That(Colors(2), Is.EqualTo(new[] { "2", "2" }));
    }

    [UnityTest]
    public IEnumerator CompletedAnimationUnlocksTheSameControls()
    {
        SetGameField("reducedMotion", false);
        var firstTube = ButtonNamed("Tube 1");
        var undoControl = ButtonNamed("Undo");
        Click("Tube 1");
        Click("Tube 3");

        Assert.That(firstTube.IsInteractable(), Is.False);
        float deadline = Time.realtimeSinceStartup + 5;
        while (!firstTube.IsInteractable() && Time.realtimeSinceStartup < deadline)
            yield return null;

        Assert.That(firstTube.IsInteractable(), Is.True);
        Assert.That(ButtonNamed("Tube 1"), Is.SameAs(firstTube));
        Assert.That(ButtonNamed("Undo"), Is.SameAs(undoControl));
        Assert.That(undoControl.IsInteractable(), Is.True);
        Assert.That(Colors(0), Is.EqualTo(new[] { "1", "1" }));
        Assert.That(Colors(2), Is.EqualTo(new[] { "2", "2" }));
    }

    private IEnumerator ReopenGame()
    {
        UnityEngine.Object.Destroy(game.gameObject);
        yield return null;
        yield return LaunchGame();
    }

    private IEnumerator LaunchGame()
    {
        var root = new GameObject("Water Sort test instance");
        root.SetActive(false);
        game = root.AddComponent<WaterSortGame>();
        SetGameField("store", new LocalProgress(savePath));
        SetGameField("utcNow", new Func<DateTimeOffset>(() => new DateTimeOffset(2026, 12, 8, 14, 0, 0, TimeSpan.Zero)));
        root.SetActive(true);
        yield return null;
        SetGameField("reducedMotion", true);
        var feedback = game.GetComponentInChildren<ReefFeedback>();
        feedback.SoundEnabled = false;
        feedback.HapticsEnabled = false;
        game.GetComponentInChildren<ReefMusic>().MusicEnabled = false;
    }

    private void SetGameField(string name, object value)
    {
        var field = typeof(WaterSortGame).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.That(field, Is.Not.Null, $"Expected the {name} field for the isolated game instance.");
        field.SetValue(game, value);
    }

    private void Solve(Level level)
    {
        foreach (var step in level.solution)
        {
            Click("Tube " + (step.from + 1));
            Click("Tube " + (step.to + 1));
        }
    }

    private Button ButtonNamed(string name) =>
        game.GetComponentsInChildren<Button>().SingleOrDefault(button => button.name == name);

    private void Click(string name)
    {
        var button = ButtonNamed(name);
        Assert.That(button, Is.Not.Null, $"Expected the {name} button.");
        button.onClick.Invoke();
    }

    private GameObject PointAt(string name, bool dispatch)
    {
        var button = ButtonNamed(name);
        Assert.That(button, Is.Not.Null, $"Expected the {name} control.");
        var rect = (RectTransform)button.transform;
        var system = EventSystem.current;
        var pointer = new PointerEventData(system)
        {
            position = RectTransformUtility.WorldToScreenPoint(null, rect.TransformPoint(rect.rect.center)),
            button = PointerEventData.InputButton.Left,
            pointerId = 0
        };
        Canvas.ForceUpdateCanvases();
        var hits = new List<RaycastResult>();
        system.RaycastAll(pointer, hits);
        var target = hits.Count == 0 ? null : ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject);
        if (dispatch)
        {
            Assert.That(target, Is.SameAs(button.gameObject), $"No pointer hit reached {name}.");
            Assert.That(ExecuteEvents.Execute(target, pointer, ExecuteEvents.pointerClickHandler), Is.True);
        }
        return target;
    }

    private string[] Colors(int tube)
    {
        var button = ButtonNamed("Tube " + (tube + 1));
        Assert.That(button, Is.Not.Null);
        return button.GetComponentsInChildren<Transform>()
            .Where(child => child.name == "Liquid")
            .Select(child => child.GetComponentInChildren<Text>().text)
            .ToArray();
    }

    private string[] Texts() => game.GetComponentsInChildren<Text>().Select(text => text.text).ToArray();

    private bool HasHint() => Texts().Any(text => text.StartsWith("Try tube ", StringComparison.Ordinal));

    private PuzzleSession Board() => (PuzzleSession)typeof(WaterSortGame)
        .GetField("session", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(game);
}
