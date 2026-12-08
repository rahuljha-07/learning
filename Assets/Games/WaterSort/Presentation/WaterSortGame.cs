using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using Statue.Core;
using Statue.UI;
using UnityEngine;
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
        [Serializable] private sealed class Locale { public LocaleEntry[] entries; }
        [Serializable] private sealed class LocaleEntry { public string key; public string value; }

        private enum ScreenPage { Puzzle, Levels, Daily, Reef, Shop, Achievements, Settings, Help, Privacy, Credits, Diagnostics }

        private static readonly Color[] Palette =
        {
            new Color(.96f, .35f, .38f), new Color(.22f, .75f, .85f), new Color(.97f, .75f, .27f),
            new Color(.55f, .43f, .88f), new Color(.26f, .78f, .48f), new Color(.95f, .51f, .22f)
        };

        private readonly Navigation<ScreenPage> navigation = new Navigation<ScreenPage>(ScreenPage.Puzzle);
        private readonly LocalEventHistory diagnostics = new LocalEventHistory(24);
        private readonly IGamePreferences preferences = new UnityGamePreferences("statue.");
        private Func<DateTimeOffset> utcNow = () => DateTimeOffset.UtcNow;
        private LocalText text = new LocalText(CultureInfo.GetCultureInfo("en"));
        private Catalog catalog;
        private WaterSortProgression progression;
        private WaterSortProgress state;
        private DailyChallenge activeDay;
        private PuzzleSession session;
        private ProgressData progress;
        private IProgressStore store;
        private CancellationTokenSource hintRequest;
        private ReefFeedback feedback;
        private ReefMusic music;
        private int selected = -1;
        private int index;
        private int latestReward;
        private RectTransform root;
        private Text puzzleNotice;
        private Font font;
        private string message = "";
        private bool reducedMotion;
        private bool confirmRestart;
        private bool redrawOnEnable;
        private bool started;

        private string T(string key, string english, params object[] values) => text.Get(key, english, values);
        private string SelectPrompt => T("puzzle.select", "Tap a tube, then its destination.");

        private void Start()
        {
            Application.targetFrameRate = 60;
            Screen.orientation = ScreenOrientation.Portrait;
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            LoadText();
            CreateCanvas();
            var audio = new GameObject("Reef feedback");
            audio.transform.SetParent(transform, false);
            feedback = audio.AddComponent<ReefFeedback>();
            feedback.SoundEnabled = preferences.Read("sound", true);
            var score = new GameObject("Ambient score");
            score.transform.SetParent(transform, false);
            music = score.AddComponent<ReefMusic>();
            music.MusicEnabled = preferences.Read("music", true);
            feedback.HapticsEnabled = preferences.Read("haptics", false);
            reducedMotion = preferences.Read("reducedMotion", false);
            accessibilityLabels = preferences.Read("liquidNumbers", true);
            uiTextScale = preferences.Read("largeText", false) ? 1.2f : 1;
            store ??= new LocalProgress(Path.Combine(Application.persistentDataPath, "progress.json"));
            started = true;
            diagnostics.Track("session_start");
            OpenProgress();
        }

        private void LoadText()
        {
            string language = Application.systemLanguage.ToString().ToLowerInvariant();
            var translated = Resources.Load<TextAsset>("localization/" + language);
            if (translated == null)
                return;
            try
            {
                var entries = JsonUtility.FromJson<Locale>(translated.text)?.entries;
                if (entries != null)
                    text = new LocalText(CultureInfo.CurrentCulture, entries.ToDictionary(entry => entry.key, entry => entry.value));
            }
            catch (ArgumentException) { diagnostics.Track("localization_fallback"); }
        }

        private void OpenProgress()
        {
            session = null;
            try
            {
                var asset = Resources.Load<TextAsset>("levels");
                catalog = asset == null ? null : JsonUtility.FromJson<Catalog>(asset.text);
                if (catalog?.levels == null || catalog.levels.Length == 0)
                    throw new ArgumentException("Puzzle catalog unavailable.");
                progression = new WaterSortProgression(catalog.levels.Select(level => level.id));
                LoadProgress();
            }
            catch (NotSupportedException)
            {
                message = T("save.newer", "This save needs a newer version of the game.");
                diagnostics.Track("save_error", "unsupported_version");
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is ArgumentException)
            {
                message = T("save.open_failed", "The puzzle or its progress could not be opened. Try again.");
                diagnostics.Track("save_error", error.GetType().Name);
            }
            Draw();
        }

        private void LoadProgress()
        {
            progress = store.Load();
            string recovery = null;
            try
            {
                state = string.IsNullOrEmpty(progress.extension) ? new WaterSortProgress() :
                    JsonUtility.FromJson<WaterSortProgress>(progress.extension);
            }
            catch (ArgumentException) { state = null; }
            if (state?.version > WaterSortProgress.CurrentVersion)
                throw new NotSupportedException();
            if (state == null || state.version != WaterSortProgress.CurrentVersion)
            {
                state = new WaterSortProgress();
                recovery = T("save.recovered", "Some progress could not be restored. Your coins and collection were kept.");
                diagnostics.Track("save_recovery", "extension");
            }
            progression.RememberStoryUnlocks(progress, state);
            state.tutorialComplete |= progression.IsStoryCompleted(progress, 0);

            if (progression.TryDaily(state.activeDaily, utcNow(), out var daily))
            {
                activeDay = daily;
                index = daily.StoryIndex;
                session = RestoreDaily(daily);
            }
            else
            {
                activeDay = null;
                session = RestoreStory(out index, out var boardRecovered);
                if (boardRecovered)
                {
                    recovery = T("save.board_recovered", "The saved board could not be restored. Your coins and reef were kept.");
                    diagnostics.Track("save_recovery", "board");
                }
            }
            diagnostics.Track("puzzle_start", activeDay == null ? "story" : "daily");
            message = recovery ?? BoardPrompt();
        }

        private PuzzleSession RestoreStory(out int storyIndex, out bool recovered)
        {
            storyIndex = Mathf.Clamp(progress.level, 0, catalog.levels.Length - 1);
            recovered = false;
            if (!string.IsNullOrEmpty(progress.session))
            {
                SavedPuzzle saved = null;
                try { saved = JsonUtility.FromJson<SavedPuzzle>(progress.session); }
                catch (ArgumentException) { }
                if (saved?.contentVersion > catalog.version)
                    throw new NotSupportedException();
                int savedIndex = saved == null ? -1 : Array.FindIndex(catalog.levels, level => level.id == saved.levelId);
                if (savedIndex >= 0 && saved.contentVersion == catalog.version)
                {
                    storyIndex = savedIndex;
                    var restored = saved.Restore(catalog.levels[storyIndex].CreatePuzzle());
                    if (restored != null)
                        return restored;
                }
                recovered = true;
            }
            return new PuzzleSession(catalog.levels[storyIndex].CreatePuzzle());
        }

        private Puzzle InitialPuzzle(int levelIndex, DailyChallenge day) => day == null ?
            catalog.levels[levelIndex].CreatePuzzle() : day.CreatePuzzle(catalog.levels[day.StoryIndex].CreatePuzzle());

        private PuzzleSession RestoreDaily(DailyChallenge day)
        {
            var initial = InitialPuzzle(day.StoryIndex, day);
            var stored = progression.FindDailyAttempt(state, day.Day)?.puzzle;
            if (stored?.contentVersion > day.PuzzleVersion)
                throw new NotSupportedException();
            return stored?.levelId == day.LevelId && stored.contentVersion == day.PuzzleVersion
                ? stored.Restore(initial) ?? new PuzzleSession(initial)
                : new PuzzleSession(initial);
        }

        private bool WriteProgress(ProgressData updated, WaterSortProgress updatedState)
        {
            updated.extension = JsonUtility.ToJson(updatedState);
            try { store.Save(updated); }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is NotSupportedException)
            {
                message = T("save.write_failed", "Progress could not be saved. Try again or reopen the game.");
                diagnostics.Track("save_error", error.GetType().Name);
                return false;
            }
            progress = updated;
            state = updatedState;
            return true;
        }

        private bool CommitBoard(ProgressData updated, WaterSortProgress draft, int levelIndex,
            PuzzleSession board, DailyChallenge day)
        {
            draft.activeDaily = day?.Day;
            if (day != null)
            {
                var snapshot = SavedPuzzle.Capture(day.LevelId, day.PuzzleVersion, board);
                if (!progression.SaveDailyAttempt(draft, day.Day, snapshot))
                {
                    message = T("daily.save_failed", "This daily puzzle could not be saved. Open it from the archive.");
                    return false;
                }
            }
            else
            {
                progression.RememberStoryUnlocks(updated, draft);
                updated.level = levelIndex;
                updated.session = JsonUtility.ToJson(SavedPuzzle.Capture(catalog.levels[levelIndex].id, catalog.version, board));
            }
            if (!WriteProgress(updated, draft))
                return false;
            index = levelIndex;
            session = board;
            activeDay = day;
            return true;
        }

        private void Tap(int tube)
        {
            if (session.Current.Solved || confirmRestart || displayedBoard != null)
                return;

            bool clearedHint = hintRequest != null;
            CancelHint();
            if (selected < 0 || selected == tube)
            {
                bool deselected = selected == tube;
                selected = selected == tube || session.Current.Tube(tube).Length == 0 ? -1 : tube;
                if (selected >= 0)
                    feedback.PlaySelection();
                if (clearedHint || selected >= 0 || deselected)
                    message = BoardPrompt();
                UpdateTubeSelection();
                RefreshPuzzleHud();
                return;
            }

            int source = selected;
            selected = -1;
            var before = session.Current;
            int amount = before.PourAmount(source, tube);
            if (!session.TryPour(source, tube))
            {
                message = T("puzzle.invalid", "Match the top color or use an empty tube.");
                UpdateTubeSelection();
                RefreshPuzzleHud();
                return;
            }

            var updated = progress.Copy();
            var draft = state.Copy();
            bool solved = session.Current.Solved;
            int previousCoins = progress.coins;
            if (solved)
            {
                if (activeDay == null)
                {
                    progression.CompleteStory(updated, draft, index);
                    draft.tutorialComplete |= index == 0;
                }
                else
                    progression.CompleteDaily(updated, draft, activeDay);
            }
            if (!CommitBoard(updated, draft, index, session, activeDay))
            {
                session.Undo();
                UpdateTubeSelection();
                RefreshPuzzleHud();
                return;
            }

            if (solved)
            {
                latestReward = progress.coins - previousCoins;
                diagnostics.Track("puzzle_complete", activeDay == null ? "story" : "daily");
            }
            message = BoardPrompt();
            PlayPour(before, source, tube, amount, solved);
        }

        private string BoardPrompt()
        {
            if (session.Current.Solved)
                return latestReward > 0 ? T("puzzle.earned", "You earned {0} coins.", latestReward) :
                    T("puzzle.reward_collected", "The reward for this puzzle has been collected.");
            if (activeDay == null && index == 0 && !state.tutorialComplete && session.MoveCount > 0)
                return T("tutorial.goal", "Fill each tube with one color. Undo is always free.");
            if (activeDay == null && index == 0 && !state.tutorialComplete && selected >= 0)
                return T("tutorial.destination", "Tap an empty tube or one with the same top color.");
            return SelectPrompt;
        }

        private void Undo()
        {
            CancelHint();
            selected = -1;
            if (!session.Current.Solved && session.MoveCount > 0)
            {
                var last = session.LastMove;
                session.Undo();
                if (CommitBoard(progress.Copy(), state.Copy(), index, session, activeDay))
                    message = BoardPrompt();
                else
                    session.TryPour(last.From, last.To);
            }
            RefreshBoard();
        }

        private void StartStory(int nextIndex)
        {
            if (progression.CanPlayStory(progress, nextIndex, state))
                OpenBoard(nextIndex, null, new PuzzleSession(InitialPuzzle(nextIndex, null)));
        }

        private void ReturnToStory()
        {
            try
            {
                var story = RestoreStory(out int storyIndex, out _);
                OpenBoard(storyIndex, null, story);
            }
            catch (NotSupportedException)
            {
                message = T("save.newer", "This save needs a newer version of the game.");
                Draw();
            }
        }

        private void StartDaily(DailyChallenge day)
        {
            try
            {
                var board = RestoreDaily(day);
                OpenBoard(day.StoryIndex, day, board.Current.Solved
                    ? new PuzzleSession(InitialPuzzle(day.StoryIndex, day)) : board);
            }
            catch (NotSupportedException)
            {
                message = T("save.newer", "This save needs a newer version of the game.");
                Draw();
            }
        }

        private void RestartBoard() => OpenBoard(index, activeDay, new PuzzleSession(InitialPuzzle(index, activeDay)));

        private void OpenBoard(int nextIndex, DailyChallenge day, PuzzleSession board)
        {
            CancelHint();
            if (CommitBoard(progress.Copy(), state.Copy(), nextIndex, board, day))
            {
                navigation.Reset(ScreenPage.Puzzle);
                latestReward = 0;
                message = BoardPrompt();
                diagnostics.Track("puzzle_start", day == null ? "story" : "daily");
            }
            selected = -1;
            confirmRestart = false;
            Draw();
        }

        private async void RequestHint()
        {
            if (hintRequest != null || session.Current.Solved)
                return;

            var board = session.Current;
            var request = new CancellationTokenSource();
            hintRequest = request;
            diagnostics.Track("hint_requested");
            message = T("hint.finding", "Finding a hint…");
            RefreshPuzzleHud();
            try
            {
                var hint = await Solver.SolveAsync(board, 5000, request.Token);
                if (hintRequest != request || session.Current != board)
                    return;

                message = hint.Status == SolveStatus.Solved && hint.Path.Count > 0
                    ? T("hint.move", "Try tube {0} → {1}", hint.Path[0].From + 1, hint.Path[0].To + 1)
                    : hint.Status == SolveStatus.Unsolvable
                        ? T("hint.unsolvable", "This board has no solution. Try undo or restart.")
                        : T("hint.limit", "No hint found within the search limit. Try undo or restart.");
                diagnostics.Track("hint_result", hint.Status.ToString());
            }
            catch (OperationCanceledException) { }
            catch (Exception error)
            {
                if (hintRequest == request)
                {
                    message = T("hint.error", "A hint is unavailable. Try again.");
                    diagnostics.Track("hint_error", error.GetType().Name);
                }
            }
            finally
            {
                request.Dispose();
                if (hintRequest == request)
                {
                    hintRequest = null;
                    RefreshPuzzleHud();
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
            message = navigation.Current == ScreenPage.Puzzle ? BoardPrompt() : "";
        }

        private void Open(ScreenPage page)
        {
            if (displayedBoard != null)
                return;
            selected = -1;
            CancelHint();
            confirmRestart = false;
            message = "";
            navigation.Open(page);
            diagnostics.Track("screen", page.ToString());
            Draw();
        }

        private void Back()
        {
            if (displayedBoard != null)
                return;
            CancelHint();
            if (confirmRestart)
                confirmRestart = false;
            else if (!navigation.Back())
                return;
            message = navigation.Current == ScreenPage.Puzzle ? BoardPrompt() : "";
            Draw();
        }

        private void Update()
        {
            if (started && session != null && Input.GetKeyDown(KeyCode.Escape))
                Back();
        }

        private void OnApplicationPause(bool paused)
        {
            if (started)
                diagnostics.Track(paused ? "session_pause" : "session_resume");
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
            StopTubeSelection();
            StopScreenTransition();
            SetScreenInput(false);
        }

        private void OnEnable()
        {
            if (redrawOnEnable)
            {
                redrawOnEnable = false;
                Draw();
            }
            else if (started)
            {
                SetScreenInput(true);
                UpdateTubeSelection();
            }
        }
    }
}
