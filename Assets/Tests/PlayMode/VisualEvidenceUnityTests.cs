using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Statue.Core;
using Statue.UI;
using Statue.WaterSort;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TestTools;
using UnityEngine.UI;

public sealed class VisualEvidenceUnityTests
{
    private const int Width = 450;
    private const int Height = 800;
    private static readonly (string Name, Vector2 Display, Rect SafeArea)[] SimulatedViewports =
    {
        ("compact", new Vector2(320, 568), new Rect(0, 10, 320, 538)),
        ("asymmetric cutout", new Vector2(1080, 2400), new Rect(26, 96, 1054, 2152)),
        ("tablet", new Vector2(768, 1024), new Rect(0, 24, 768, 976))
    };

    [Serializable] private sealed class Catalog { public Level[] levels; }
    [Serializable] private sealed class Level { public string id; public Pour[] solution; }
    [Serializable] private sealed class Pour { public int from; public int to; }

    [UnityTest]
    public IEnumerator PortraitScreensFollowTheOfflinePlayerJourney()
    {
        string directory = Path.Combine(Path.GetTempPath(), "statue-visual-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        int frameRate = Application.targetFrameRate;
        ScreenOrientation orientation = Screen.orientation;
        var player = CreateIsolatedPlayer(Path.Combine(directory, "progress.json"), out var game);
        try
        {
            Set(game, "utcNow", new Func<DateTimeOffset>(() => new DateTimeOffset(2026, 12, 8, 12, 0, 0, TimeSpan.Zero)));
            player.SetActive(true);
            yield return null;
            Set(game, "reducedMotion", true);
            Set(game, "uiTextScale", 1f);
            Mute(game);
            yield return new WaitForSecondsRealtime(.23f);

            var catalog = JsonUtility.FromJson<Catalog>(Resources.Load<TextAsset>("levels").text);
            var first = catalog.levels[0].solution[0];
            Click(game, "Tube " + (first.from + 1));
            HasText(game, "Tap an empty tube or one with the same top color.");
            var playArea = game.GetComponentsInChildren<RectTransform>().Single(node => node.name == "Puzzle play area");
            var prompt = game.GetComponentsInChildren<Text>().Single(label => label.name == "Puzzle prompt").rectTransform;
            Assert.That(Bottom(prompt), Is.GreaterThan(Bottom(playArea)));
            foreach (var name in new[] { "Tube 1", "Settings", "Undo", "Restart", "Hint", "Levels", "Daily", "Reef" })
                HasReferenceTouchTarget(game, name);
            AssertControlsFitSimulatedViewports(game, "Puzzle");
            Capture(game, "01-puzzle");
            Click(game, "Tube " + (first.from + 1));
            Set(game, "reducedMotion", false);
            Click(game, "Tube " + (first.from + 1));
            Click(game, "Tube " + (first.to + 1));
            var stream = game.GetComponentInChildren<PourStreamGraphic>();
            Assert.That(stream, Is.Not.Null);
            float deadline = Time.realtimeSinceStartup + 3;
            while (!stream.enabled && Time.realtimeSinceStartup < deadline)
                yield return null;
            Assert.That(stream.enabled, Is.True);
            yield return new WaitForSecondsRealtime(.16f);
            Capture(game, "02-pour", stream);
            game.SendMessage("OnApplicationPause", true);
            game.SendMessage("OnApplicationPause", false);
            Set(game, "reducedMotion", true);
            Solve(game, catalog.levels[0].solution.Skip(1));
            HasText(game, "Puzzle complete");
            var next = (RectTransform)FindButton(game, "Next level").transform;
            var daily = (RectTransform)FindButton(game, "Daily").transform;
            Assert.That(Bottom(next) - Top(daily), Is.GreaterThanOrEqualTo(16f), "Completion and navigation targets need a separate gap.");
            AssertControlsFitSimulatedViewports(game, "Completion");
            Capture(game, "03-complete");

            Click(game, "Next level");
            Solve(game, catalog.levels[1].solution);
            Click(game, "Reef");
            Click(game, "Reef shop");
            HasText(game, "Reef collection");
            AssertControlsFitSimulatedViewports(game, "Collection");
            Capture(game, "04-collection");
            Click(game, "coral — 20 coins");
            Click(game, "Back");
            Click(game, "Place at this site");
            HasText(game, "Sunlit Crest holds Branch Coral");
            HasReferenceTouchTarget(game, "Placement slot 2");
            var site = FindButton(game, "Placement slot 2");
            Assert.That(site.GetComponentsInChildren<Text>().Select(label => label.text), Does.Contain("Pebble Bed"));
            AssertControlsFitSimulatedViewports(game, "Reef");
            Capture(game, "05-reef");

            Click(game, "Back");
            Click(game, "Daily");
            HasText(game, "2026-12-08");
            HasReferenceTouchTarget(game, "Play daily 2026-12-08");
            HasReferenceTouchTarget(game, "Back");
            Capture(game, "06-daily");
            Click(game, "Back");
            Set(game, "utcNow", new Func<DateTimeOffset>(() => new DateTimeOffset(2026, 12, 18, 12, 0, 0, TimeSpan.Zero)));
            Click(game, "Daily");
            Assert.That(game.GetComponentsInChildren<Button>().Count(button =>
                button.name.StartsWith("Play daily ", StringComparison.Ordinal)), Is.EqualTo(6));
            AssertControlsFitSimulatedViewports(game, "Full Daily archive page");
            Click(game, "Back");

            Set(game, "uiTextScale", 1.2f);
            Click(game, "Settings");
            var largeText = FindButton(game, "largeText setting");
            Assert.That(largeText.GetComponentsInChildren<Text>().Select(label => label.text),
                Is.EquivalentTo(new[] { "Larger text", "On" }));
            Assert.That(largeText.transform.Find("Setting state"), Is.Not.Null);
            AssertControlsFitSimulatedViewports(game, "Larger text settings");
            Capture(game, "07-settings-large");
            Click(game, "Privacy");
            HasText(game, "Offline play");
            Capture(game, "08-privacy-large");
        }
        finally
        {
            UnityEngine.Object.Destroy(player);
            Application.targetFrameRate = frameRate;
            if (Screen.orientation != orientation)
                Screen.orientation = orientation;
            Directory.Delete(directory, recursive: true);
        }
    }

    [UnityTest]
    public IEnumerator RecreatingGameDuringWinningPourRestoresCompletedBoardAndReward()
    {
        string directory = Path.Combine(Path.GetTempPath(), "statue-winning-pour-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        string savePath = Path.Combine(directory, "progress.json");
        int frameRate = Application.targetFrameRate;
        ScreenOrientation orientation = Screen.orientation;
        var player = CreateIsolatedPlayer(savePath, out var game);
        try
        {
            player.SetActive(true);
            yield return null;
            Mute(game);
            Set(game, "reducedMotion", true);
            var catalog = JsonUtility.FromJson<Catalog>(Resources.Load<TextAsset>("levels").text);
            var first = catalog.levels[0];
            Solve(game, first.solution.Take(first.solution.Length - 1));
            Set(game, "reducedMotion", false);
            Solve(game, first.solution.Skip(first.solution.Length - 1));
            Assert.That(FindButton(game, "Restart").IsInteractable(), Is.False);
            Assert.That(game.GetComponentsInChildren<Text>().Any(label => label.text == "Puzzle complete"), Is.False);
            var committed = new LocalProgress(savePath).Load();
            Assert.That(committed.coins, Is.EqualTo(10));
            Assert.That(committed.rewards, Is.EqualTo(new[] { "level:" + first.id }));

            UnityEngine.Object.Destroy(player);
            yield return null;
            player = CreateIsolatedPlayer(savePath, out game);
            player.SetActive(true);
            yield return null;
            Mute(game);
            HasText(game, "Puzzle complete");
            HasText(game, "The reward for this puzzle has been collected.");
            Assert.That(FindButton(game, "Next level").IsInteractable(), Is.True);
            var restored = new LocalProgress(savePath).Load();
            Assert.That(restored.coins, Is.EqualTo(committed.coins));
            Assert.That(restored.rewards, Is.EqualTo(committed.rewards));
        }
        finally
        {
            UnityEngine.Object.Destroy(player);
            Application.targetFrameRate = frameRate;
            if (Screen.orientation != orientation)
                Screen.orientation = orientation;
            Directory.Delete(directory, recursive: true);
        }
    }

    private static GameObject CreateIsolatedPlayer(string savePath, out WaterSortGame game)
    {
        var player = new GameObject("Isolated Water Sort player");
        player.SetActive(false);
        game = player.AddComponent<WaterSortGame>();
        Set(game, "store", new LocalProgress(savePath));
        return player;
    }

    private static void Mute(WaterSortGame game)
    {
        var feedback = game.GetComponentInChildren<ReefFeedback>();
        feedback.SoundEnabled = false;
        feedback.HapticsEnabled = false;
        game.GetComponentInChildren<ReefMusic>().MusicEnabled = false;
    }

    private static void Set<T>(WaterSortGame game, string name, T value)
    {
        var field = typeof(WaterSortGame).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.That(field, Is.Not.Null);
        field.SetValue(game, value);
    }

    private static void Click(WaterSortGame game, string name)
    {
        var button = FindButton(game, name);
        Assert.That(button.IsInteractable(), Is.True, $"'{name}' is disabled.");
        button.onClick.Invoke();
    }

    private static Button FindButton(WaterSortGame game, string name)
    {
        var button = game.GetComponentsInChildren<Button>().SingleOrDefault(item => item.name == name);
        Assert.That(button, Is.Not.Null, $"Missing '{name}'.");
        return button;
    }

    private static void HasReferenceTouchTarget(WaterSortGame game, string name)
    {
        var size = ((RectTransform)FindButton(game, name).transform).rect.size;
        Assert.That(Mathf.Min(size.x, size.y), Is.GreaterThanOrEqualTo(96f), $"Small reference touch target '{name}'.");
    }

    private static float Bottom(RectTransform node) => node.anchoredPosition.y + node.rect.yMin;

    private static float Top(RectTransform node) => node.anchoredPosition.y + node.rect.yMax;

    private static void AssertControlsFitSimulatedViewports(WaterSortGame game, string screen)
    {
        Canvas.ForceUpdateCanvases();
        var stage = (RectTransform)game.GetComponentInChildren<PortraitStage>().transform.Find("Safe portrait stage");
        var controls = stage.GetComponentsInChildren<Button>();
        var corners = new Vector3[4];
        var stageBounds = stage.rect;

        foreach (var viewport in SimulatedViewports)
        {
            var fitted = PortraitStage.PlaceInsideSafeArea(viewport.SafeArea, viewport.Display, stageBounds.size);
            float scale = fitted.width / stageBounds.width;
            var placed = new (string Name, Rect Bounds)[controls.Length];
            for (int i = 0; i < controls.Length; i++)
            {
                var control = (RectTransform)controls[i].transform;
                control.GetWorldCorners(corners);
                var minimum = fitted.min + ((Vector2)stage.InverseTransformPoint(corners[0]) - stageBounds.min) * scale;
                var maximum = fitted.min + ((Vector2)stage.InverseTransformPoint(corners[2]) - stageBounds.min) * scale;
                var bounds = Rect.MinMaxRect(minimum.x, minimum.y, maximum.x, maximum.y);
                string context = $"{screen} in the {viewport.Name} viewport";
                Assert.That(bounds.xMin, Is.GreaterThanOrEqualTo(viewport.SafeArea.xMin - .1f), context + ": " + control.name);
                Assert.That(bounds.yMin, Is.GreaterThanOrEqualTo(viewport.SafeArea.yMin - .1f), context + ": " + control.name);
                Assert.That(bounds.xMax, Is.LessThanOrEqualTo(viewport.SafeArea.xMax + .1f), context + ": " + control.name);
                Assert.That(bounds.yMax, Is.LessThanOrEqualTo(viewport.SafeArea.yMax + .1f), context + ": " + control.name);
                for (int prior = 0; prior < i; prior++)
                    Assert.That(bounds.Overlaps(placed[prior].Bounds), Is.False,
                        $"{context}: '{control.name}' overlaps '{placed[prior].Name}'.");
                placed[i] = (control.name, bounds);
            }
        }
    }

    private static void Solve(WaterSortGame game, IEnumerable<Pour> recipe)
    {
        foreach (var move in recipe)
        {
            Click(game, "Tube " + (move.from + 1));
            Click(game, "Tube " + (move.to + 1));
        }
    }

    private static void HasText(WaterSortGame game, string text) =>
        Assert.That(game.GetComponentsInChildren<Text>().Select(item => item.text), Does.Contain(text));

    private static void Capture(WaterSortGame game, string file, Graphic visibleEffect = null)
    {
        if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
            return;

        var canvas = game.GetComponentInChildren<Canvas>();
        var rect = (RectTransform)canvas.transform;
        var stage = (RectTransform)rect.Find("Safe portrait stage");
        var scaler = canvas.GetComponent<CanvasScaler>();
        var originalArea = rect.sizeDelta;
        var originalStagePosition = stage.anchoredPosition;
        var originalStageScale = stage.localScale;

        var cameraObject = new GameObject("Visual evidence camera", typeof(Camera));
        var camera = cameraObject.GetComponent<Camera>();
        var target = RenderTexture.GetTemporary(Width, Height, 24, RenderTextureFormat.ARGB32);
        var texture = new Texture2D(Width, Height, TextureFormat.RGB24, false);
        var originalRenderTarget = RenderTexture.active;
        try
        {
            scaler.enabled = false;
            canvas.renderMode = RenderMode.WorldSpace;
            rect.sizeDelta = new Vector2(720, 1280);
            stage.anchoredPosition = Vector2.zero;
            stage.localScale = Vector3.one;
            Canvas.ForceUpdateCanvases();

            camera.enabled = false;
            camera.orthographic = true;
            camera.orthographicSize = 640;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            camera.transform.position = rect.position - Vector3.forward * 10;
            camera.targetTexture = target;
            camera.Render();

            RenderTexture.active = target;
            texture.ReadPixels(new Rect(0, 0, Width, Height), 0, 0, false);
            texture.Apply();
            Assert.That(texture.GetPixel(Width / 2, Height / 2), Is.Not.EqualTo(Color.black),
                "The game canvas did not render.");

            string output = Path.Combine(Application.dataPath, "../Builds/VisualEvidence");
            Directory.CreateDirectory(output);
            File.WriteAllBytes(Path.Combine(output, file + ".png"), texture.EncodeToPNG());
            if (visibleEffect != null)
                AssertEffectRenders(camera, texture, visibleEffect);
        }
        finally
        {
            RenderTexture.active = originalRenderTarget;
            camera.targetTexture = null;
            RenderTexture.ReleaseTemporary(target);
            UnityEngine.Object.Destroy(texture);
            UnityEngine.Object.Destroy(cameraObject);
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            rect.sizeDelta = originalArea;
            stage.anchoredPosition = originalStagePosition;
            stage.localScale = originalStageScale;
            scaler.enabled = true;
        }
    }

    private static void AssertEffectRenders(Camera camera, Texture2D texture, Graphic effect)
    {
        var withEffect = texture.GetPixels32();
        effect.enabled = false;
        try
        {
            Canvas.ForceUpdateCanvases();
            camera.Render();
            texture.ReadPixels(new Rect(0, 0, Width, Height), 0, 0, false);
            texture.Apply();
            var withoutEffect = texture.GetPixels32();
            int changed = 0;
            for (int i = 0; i < withEffect.Length; i++)
            {
                var a = withEffect[i];
                var b = withoutEffect[i];
                if (Math.Abs(a.r - b.r) + Math.Abs(a.g - b.g) + Math.Abs(a.b - b.b) > 35)
                    changed++;
            }
            Assert.That(changed, Is.GreaterThan(20), "The pour stream did not change the rendered frame.");
        }
        finally { effect.enabled = true; }
    }

}
