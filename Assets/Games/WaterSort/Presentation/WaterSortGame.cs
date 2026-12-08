using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Statue.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Statue.WaterSort
{
    public sealed partial class WaterSortGame : MonoBehaviour
    {
        [Serializable] private sealed class Catalog { public int version; public Level[] levels; }
        [Serializable] private sealed class Level
        {
            public string id;
            public int capacity;
            public TubeData[] tubes;

            public Puzzle CreatePuzzle() => new Puzzle(capacity, tubes.Select(tube => tube.colors).ToArray());
        }
        [Serializable] private sealed class TubeData { public int[] colors; }

        private const string SelectPrompt = "Tap a tube, then its destination.";
        private static readonly Color[] Palette =
        {
            new Color(.96f, .35f, .38f), new Color(.22f, .75f, .85f), new Color(.97f, .75f, .27f),
            new Color(.55f, .43f, .88f), new Color(.26f, .78f, .48f), new Color(.95f, .51f, .22f)
        };
        private static readonly string[] ReefItems = { "coral", "kelp", "shell" };
        private static readonly EarnableCatalog Shop = new EarnableCatalog(new Dictionary<string, int>
        {
            ["coral"] = 20, ["kelp"] = 20, ["shell"] = 20
        });

        private Catalog catalog;
        private PuzzleSession session;
        private ProgressData progress;
        private IProgressStore store;
        private CancellationTokenSource hintRequest;
        private ReefFeedback feedback;
        private int selected = -1;
        private int index;
        private RectTransform root;
        private Font font;
        private string message = SelectPrompt;
        private bool shop;
        private bool settings;
        private bool reducedMotion;
        private bool confirmRestart;
        private bool redrawOnEnable;

        private void Start()
        {
            Application.targetFrameRate = 60;
            Screen.orientation = ScreenOrientation.Portrait;
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            CreateCanvas();
            var audio = new GameObject("Reef feedback");
            audio.transform.SetParent(transform, false);
            feedback = audio.AddComponent<ReefFeedback>();
            feedback.SoundEnabled = PlayerPrefs.GetInt("statue.sound", 1) != 0;
            feedback.HapticsEnabled = PlayerPrefs.GetInt("statue.haptics", 0) != 0;
            reducedMotion = PlayerPrefs.GetInt("statue.reducedMotion", 0) != 0;
            var asset = Resources.Load<TextAsset>("levels");
            if (asset == null)
            {
                message = "Puzzle content is unavailable.";
                Draw();
                return;
            }

            try { catalog = JsonUtility.FromJson<Catalog>(asset.text); }
            catch (ArgumentException) { }
            if (catalog?.levels == null || catalog.levels.Length == 0)
            {
                message = "Puzzle content could not be loaded.";
                Draw();
                return;
            }
            if (store == null)
                store = new LocalProgress(Path.Combine(Application.persistentDataPath, "progress.json"));
            try { LoadProgress(); }
            catch (NotSupportedException)
            {
                message = "This puzzle save needs a newer version of the game.";
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            {
                message = "Progress could not be opened. Reopen the game to try again.";
                Debug.LogWarning(error.GetType().Name);
            }
            Draw();
        }

        private void CreateCanvas()
        {
            var canvas = new GameObject("Statue Canvas", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas.transform.SetParent(transform, false);
            canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(720, 1280);
            scaler.matchWidthOrHeight = .5f;
            root = canvas.GetComponent<RectTransform>();
            if (FindFirstObjectByType<EventSystem>() == null)
            {
                var input = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                input.transform.SetParent(transform, false);
            }
        }

        private void LoadProgress()
        {
            progress = store.Load();
            index = Mathf.Clamp(progress.level, 0, catalog.levels.Length - 1);
            SavedPuzzle saved = null;
            if (!string.IsNullOrEmpty(progress.session))
            {
                try { saved = JsonUtility.FromJson<SavedPuzzle>(progress.session); }
                catch (ArgumentException) { }
                if (saved?.contentVersion > catalog.version)
                    throw new NotSupportedException();

                int restoredIndex = saved != null
                    ? Array.FindIndex(catalog.levels, level => level.id == saved.levelId)
                    : -1;
                if (restoredIndex >= 0)
                {
                    index = restoredIndex;
                    var restored = saved.contentVersion == catalog.version
                        ? saved.Restore(catalog.levels[index].CreatePuzzle())
                        : null;
                    if (restored != null)
                    {
                        session = restored;
                        if (session.Current.Solved)
                            message = "Level complete! Restore your reef with coins.";
                        return;
                    }
                }

                message = "The saved board could not be restored. Your coins and reef were kept.";
            }

            session = new PuzzleSession(catalog.levels[index].CreatePuzzle());
        }

        private bool Commit(ProgressData updated, int levelIndex, PuzzleSession updatedSession)
        {
            updated.level = levelIndex;
            updated.session = JsonUtility.ToJson(SavedPuzzle.Capture(catalog.levels[levelIndex].id,
                catalog.version, updatedSession));
            try { store.Save(updated); }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException ||
                error is NotSupportedException)
            {
                message = "Progress could not be saved. Try again or reopen the game.";
                Debug.LogWarning(error.GetType().Name);
                return false;
            }

            progress = updated;
            index = levelIndex;
            session = updatedSession;
            return true;
        }

        private void Tap(int tube)
        {
            if (session.Current.Solved || confirmRestart || displayedBoard != null)
                return;

            CancelHint();
            if (selected < 0)
            {
                if (session.Current.Tube(tube).Length > 0)
                {
                    selected = tube;
                    feedback.PlaySelection();
                }
            }
            else
            {
                int source = selected;
                selected = -1;
                if (source != tube)
                {
                    var previous = session.Current;
                    int amount = previous.PourAmount(source, tube);
                    if (session.TryPour(source, tube))
                    {
                        var updated = progress.Copy();
                        bool solved = session.Current.Solved;
                        if (solved)
                            Economy.Grant(updated, "level:" + catalog.levels[index].id, 10);
                        if (Commit(updated, index, session))
                        {
                            message = solved ? "Level complete! Restore your reef with coins." : "Nice pour!";
                            PlayPour(previous, source, tube, amount, solved);
                            return;
                        }
                        else
                            session.Undo();
                    }
                    else
                        message = "Match the top color or use an empty tube.";
                }
            }

            Draw();
        }

        private void Undo()
        {
            CancelHint();
            if (!session.Current.Solved && session.MoveCount > 0)
            {
                var last = session.LastMove;
                session.Undo();
                if (Commit(progress.Copy(), index, session))
                    message = SelectPrompt;
                else
                    session.TryPour(last.From, last.To);
            }
            selected = -1;
            Draw();
        }

        private void StartLevel(int nextIndex)
        {
            CancelHint();
            var next = new PuzzleSession(catalog.levels[nextIndex].CreatePuzzle());
            if (Commit(progress.Copy(), nextIndex, next))
                message = SelectPrompt;
            selected = -1;
            confirmRestart = false;
            Draw();
        }

        private void RestoreReefItem(string sku)
        {
            var updated = progress.Copy();
            if (!Shop.TryBuy(updated, sku))
                message = "Already owned or not enough coins.";
            else if (Commit(updated, index, session))
                message = "Reef piece restored!";
            Draw();
        }

        private async void RequestHint()
        {
            if (hintRequest != null || session.Current.Solved)
                return;

            var board = session.Current;
            var request = new CancellationTokenSource();
            hintRequest = request;
            message = "Finding a hint…";
            Draw();
            try
            {
                var hint = await Solver.SolveAsync(board, 5000, request.Token);
                if (hintRequest != request || session.Current != board)
                    return;

                message = hint.Status == SolveStatus.Solved && hint.Path.Count > 0
                    ? "Try tube " + (hint.Path[0].From + 1) + " → " + (hint.Path[0].To + 1)
                    : hint.Status == SolveStatus.Unsolvable
                        ? "This board has no solution. Try undo or restart."
                        : "No hint found within the search limit. Try undo or restart.";
            }
            catch (OperationCanceledException) { }
            catch (Exception error)
            {
                if (hintRequest == request)
                {
                    message = "A hint is unavailable. Try again.";
                    Debug.LogWarning(error.GetType().Name);
                }
            }
            finally
            {
                request.Dispose();
                if (hintRequest == request)
                {
                    hintRequest = null;
                    Draw();
                }
            }
        }

        private void CancelHint()
        {
            var request = hintRequest;
            hintRequest = null;
            if (request == null)
                return;
            request.Cancel();
            message = SelectPrompt;
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused && (hintRequest != null || displayedBoard != null))
            {
                CancelHint();
                StopPour();
                Draw();
            }
        }

        private void OnDisable()
        {
            redrawOnEnable = hintRequest != null || displayedBoard != null;
            CancelHint();
            StopPour();
        }

        private void OnEnable()
        {
            if (!redrawOnEnable)
                return;

            redrawOnEnable = false;
            Draw();
        }

        private RectTransform Panel(string name, float x, float y, float width, float height, Color color,
            RectTransform parent = null)
        {
            var node = new GameObject(name, typeof(RectTransform), typeof(Image));
            var rect = node.GetComponent<RectTransform>();
            Position(rect, parent, x, y, width, height);
            node.GetComponent<Image>().color = color;
            return rect;
        }

        private void Position(RectTransform rect, RectTransform parent, float x, float y, float width, float height)
        {
            rect.SetParent(parent ?? root, false);
            rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
            rect.sizeDelta = new Vector2(width, height);
            rect.anchoredPosition = new Vector2(x, y);
        }

        private void Label(string value, float x, float y, float width, float height, int size = 28,
            RectTransform parent = null)
        {
            var node = new GameObject("Label", typeof(RectTransform), typeof(Text));
            Position(node.GetComponent<RectTransform>(), parent, x, y, width, height);
            var text = node.GetComponent<Text>();
            text.font = font;
            text.text = value;
            text.fontSize = size;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.raycastTarget = false;
        }

        private void Button(string value, float x, float y, float width, float height, Action action)
        {
            var rect = Panel(value, x, y, width, height, new Color(.13f, .32f, .40f));
            MakeButton(rect, action);
            Label(value, 0, 0, width, height, 24, rect);
        }

        private static void MakeButton(RectTransform rect, Action action)
        {
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = rect.GetComponent<Image>();
            button.onClick.AddListener(() => action());
        }

        private void Draw()
        {
            foreach (Transform child in root)
            {
                child.gameObject.SetActive(false);
                Destroy(child.gameObject);
            }
            var background = Panel("Background", 0, 0, 1, 1, new Color(.035f, .11f, .16f));
            background.anchorMin = Vector2.zero;
            background.anchorMax = Vector2.one;
            background.sizeDelta = Vector2.zero;
            Label("REEF SORT  •  working title", 0, 480, 640, 60, 32);
            if (session == null)
            {
                Label(message, 0, 0, 650, 100);
                return;
            }

            Label("Level " + (index + 1) + "  |  Coins " + progress.coins + "  |  Reef pieces " + progress.owned.Count,
                0, 420, 660, 56, 26);
            if (displayedBoard != null)
            {
                DrawBoard(displayedBoard);
                return;
            }

            if (settings)
            {
                DrawSettings();
                return;
            }

            if (shop)
            {
                DrawShop();
                return;
            }

            if (confirmRestart)
            {
                Label("Restart this puzzle?", 0, 120, 600, 60, 34);
                Button("Keep playing", -145, 0, 240, 78, () => { confirmRestart = false; Draw(); });
                Button("Restart", 145, 0, 240, 78, () => StartLevel(index));
                return;
            }

            DrawBoard(session.Current);
            Label(message, 0, -300, 650, 88, 24);
            Button("Undo", -210, -395, 190, 70, Undo);
            Button("Restart", 0, -395, 190, 70, () => { CancelHint(); confirmRestart = true; Draw(); });
            Button("Hint", 210, -395, 190, 70, RequestHint);
            Button("Reef shop", -160, -485, 280, 70, () => { CancelHint(); shop = true; Draw(); });
            if (session.Current.Solved)
            {
                bool more = index + 1 < catalog.levels.Length;
                Button(more ? "Next level" : "Replay level", 160, -485, 280, 70,
                    () => StartLevel(more ? index + 1 : index));
            }
            Button("Settings", 240, 555, 180, 65, () => { CancelHint(); settings = true; Draw(); });
        }

        private void DrawSettings()
        {
            Label("Settings", 0, 255, 600, 60, 34);
            Button(feedback.SoundEnabled ? "Sound on" : "Sound off", 0, 135, 420, 78, () =>
            {
                feedback.SoundEnabled = !feedback.SoundEnabled;
                SaveSetting("statue.sound", feedback.SoundEnabled);
            });
            Button(feedback.HapticsEnabled ? "Haptics on" : "Haptics off", 0, 35, 420, 78, () =>
            {
                feedback.HapticsEnabled = !feedback.HapticsEnabled;
                SaveSetting("statue.haptics", feedback.HapticsEnabled);
            });
            Button(reducedMotion ? "Reduced motion on" : "Reduced motion off", 0, -65, 420, 78, () =>
            {
                reducedMotion = !reducedMotion;
                SaveSetting("statue.reducedMotion", reducedMotion);
            });
            Button("Back to puzzle", 0, -300, 400, 76, () => { settings = false; Draw(); });
        }

        private void SaveSetting(string key, bool value)
        {
            PlayerPrefs.SetInt(key, value ? 1 : 0);
            PlayerPrefs.Save();
            Draw();
        }

        private void DrawShop()
        {
            Label("Reef restoration", 0, 220, 600, 60, 34);
            for (int i = 0; i < ReefItems.Length; i++)
            {
                string sku = ReefItems[i];
                string label = progress.owned.Contains(sku) ? sku + " restored" : sku + " — " + Shop.Cost(sku) + " coins";
                Button(label, 0, 100 - i * 100, 430, 78, () => RestoreReefItem(sku));
            }
            Button("Back to puzzle", 0, -300, 400, 76, () => { shop = false; Draw(); });
            Label(message, 0, -420, 640, 100);
        }
    }
}
