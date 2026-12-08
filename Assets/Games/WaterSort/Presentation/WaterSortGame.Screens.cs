using System;
using System.Linq;
using Statue.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Statue.WaterSort
{
    public sealed partial class WaterSortGame
    {
        private int levelPage;
        private int dailyPage;
        private int shopPage;
        private int achievementPage;
        private int reefZone;
        private int reefSite;
        private int reefItem;
        private Button undoButton;
        private Button hintButton;

        private void Draw()
        {
            ClearScreen();
            puzzleNotice = null;
            undoButton = null;
            hintButton = null;
            if (session == null)
            {
                DrawHeading("Project Statue");
                Card("Recovery", 0, 80, 640, 290);
                Label(message, 0, 130, 560, 110, 32);
                Button(T("common.retry", "Try again"), 0, 0, 315, 94, OpenProgress, primary: true);
                return;
            }

            switch (navigation.Current)
            {
                case ScreenPage.Puzzle: DrawPuzzle(); break;
                case ScreenPage.Levels: DrawLevels(); break;
                case ScreenPage.Daily: DrawDaily(); break;
                case ScreenPage.Reef: DrawReef(); break;
                case ScreenPage.Shop: DrawShop(); break;
                case ScreenPage.Achievements: DrawAchievements(); break;
                case ScreenPage.Settings: DrawSettings(); break;
                case ScreenPage.Help: DrawHelp(); break;
                case ScreenPage.Privacy: DrawPrivacy(); break;
                case ScreenPage.Credits: DrawCredits(); break;
                case ScreenPage.Diagnostics: DrawDiagnostics(); break;
            }
        }

        private string Wallet() => T("wallet.coins", "{0} coins", progress.coins);
        private void BackButton() => Button(T("common.back", "Back"), -208, -550, 236, 100, Back, name: "Back");

        private void DrawPuzzle()
        {
            DrawHeading(activeDay == null ? "Project Statue" : T("daily.title", "Daily puzzle"),
                activeDay == null
                    ? T("puzzle.summary", "Level {0}  |  Coins {1}  |  Reef pieces {2}", index + 1, progress.coins, progress.owned.Count)
                    : T("daily.summary", "{0} UTC  |  {1}", activeDay.Day, Wallet()), titleWidth: 440);
            if (displayedBoard != null)
            {
                DrawBoard(displayedBoard);
                return;
            }
            Button(T("settings.title", "Settings"), 228, 525, 198, 100, () => Navigate(ScreenPage.Settings), name: "Settings");
            if (confirmRestart)
            {
                Card("Restart confirmation", 0, 50, 640, 310);
                Label(T("puzzle.restart_confirm", "Restart this puzzle?"), 0, 110, 564, 70, 42);
                Label(T("puzzle.restart_preserves", "Your collected rewards are kept."), 0, 40, 540, 50, 27, color: Mist);
                Button(T("puzzle.keep_playing", "Keep playing"), -148, -58, 270, 100, Back, name: "Keep playing");
                Button(T("puzzle.restart", "Restart"), 148, -58, 240, 100, RestartBoard, primary: true, name: "Restart");
                return;
            }

            bool solved = session.Current.Solved;
            bool twoRows = session.Current.Count > 4;
            DrawPlayArea(solved, twoRows);
            if (solved)
            {
                Card("Completion", 0, 340, 610, 130);
                Label(T("puzzle.complete", "Puzzle complete"), 0, 366, 555, 50, 35, color: SeaGlass).fontStyle = FontStyle.Bold;
                Label(message, 0, 318, 565, 47, 25);
            }
            else
            {
                puzzleNotice = Label(message, 0, twoRows ? -222 : -156, 590, 66, 28, color: Foam, name: "Puzzle prompt");
            }
            DrawBoard(session.Current, solved ? 43 : twoRows ? 95 : 55);
            undoButton = Button(T("puzzle.undo", "Undo"), -211, -341, 196, 102, Undo,
                enabled: !solved && session.MoveCount > 0, name: "Undo");
            Button(T("puzzle.restart", "Restart"), 0, -341, 196, 102, () =>
            {
                CancelHint();
                confirmRestart = true;
                Draw();
            }, name: "Restart");
            hintButton = Button(T("puzzle.hint", "Hint"), 211, -341, 196, 102, RequestHint,
                enabled: !solved && hintRequest == null, name: "Hint");
            if (solved && activeDay == null)
            {
                bool finalLevel = index + 1 == catalog.levels.Length;
                Button(finalLevel ? T("puzzle.replay", "Replay level") : T("puzzle.next", "Next level"), 0, -451, 375, 102,
                    () => StartStory(finalLevel ? index : index + 1), primary: true, name: finalLevel ? "Replay level" : "Next level");
            }
            else if (activeDay != null)
            {
                Button(T("daily.back_story", "Resume story"), 0, -451, 375, 102, ReturnToStory,
                    primary: true, name: "Resume story");
            }

            Button(T("levels.title", "Levels"), -215, -572, 192, 102, () =>
            {
                levelPage = progress.level / 20;
                Navigate(ScreenPage.Levels);
            }, name: "Levels");
            Button(T("daily.tab", "Daily"), 0, -572, 192, 102, () =>
            {
                dailyPage = 0;
                Navigate(ScreenPage.Daily);
            }, name: "Daily");
            Button(T("reef.tab", "Reef"), 215, -572, 192, 102, () => Navigate(ScreenPage.Reef), name: "Reef");
        }

        private void RefreshPuzzleHud()
        {
            if (puzzleNotice != null)
                puzzleNotice.text = message;
            if (undoButton != null)
                undoButton.interactable = !session.Current.Solved && session.MoveCount > 0;
            if (hintButton != null)
                hintButton.interactable = !session.Current.Solved && hintRequest == null;
        }

        private void Navigate(ScreenPage page)
        {
            Open(page);
            AnimateScreenEntry();
        }

        private void DrawLevels()
        {
            DrawHeading(T("levels.title", "Levels"), T("levels.wins", "{0} of {1} completed", progression.StoryWins(progress), catalog.levels.Length));
            const int pageSize = 20;
            int pages = (catalog.levels.Length + pageSize - 1) / pageSize;
            levelPage = Mathf.Clamp(levelPage, 0, pages - 1);
            int start = levelPage * pageSize;
            int limit = Math.Min(pageSize, catalog.levels.Length - start);
            int unlocked = progression.LastUnlockedStoryIndex(progress, state);
            for (int offset = 0; offset < limit; offset++)
            {
                int level = start + offset;
                bool done = progression.IsStoryCompleted(progress, level);
                string name = (level + 1).ToString();
                string label = level > unlocked ? T("levels.locked", "{0}\nLocked", name) :
                    done ? T("levels.done", "{0}\nSolved", name) : name;
                Button(label, (offset % 5 - 2) * 125, 362 - offset / 5 * 139, 111, 115,
                    () => StartStory(level), primary: level == progress.level, enabled: level <= unlocked,
                    name: "Play level " + name);
            }
            Pager(levelPage, pages, -321, delta => levelPage += delta);
            if (!string.IsNullOrEmpty(message))
                Label(message, 0, -425, 632, 84, 25, color: Mist);
            BackButton();
        }

        private void DrawDaily()
        {
            DrawHeading(T("daily.archive_title", "Daily archive"), T("daily.archive_intro", "Pick any available day. Puzzles stay open."));
            const int pageSize = 6;
            var now = utcNow();
            int days = progression.AvailableDailyDays(now);
            int pages = Math.Max(1, (days + pageSize - 1) / pageSize);
            dailyPage = Mathf.Clamp(dailyPage, 0, pages - 1);
            if (days == 0)
                Label(T("daily.not_yet", "Daily puzzles begin on December 7, 2026 UTC."), 0, 163, 580, 120, 32);
            for (int row = 0; row < pageSize; row++)
            {
                var challenge = progression.Daily(now, row + dailyPage * pageSize);
                if (challenge == null)
                    break;
                bool complete = progression.IsDailyCompleted(progress, challenge.Day);
                var attempt = progression.FindDailyAttempt(state, challenge.Day);
                string action = complete ? T("daily.replay", "Replay") : attempt == null ? T("daily.play", "Play") : T("daily.resume", "Resume");
                float y = 337 - row * 111;
                Card("Day " + challenge.Day, 0, y, 635, 106);
                Label(challenge.Day, -144, y + 14, 295, 42, 31, alignment: TextAnchor.MiddleLeft);
                Label(complete ? T("daily.solved", "Solved") : T("daily.coins", "{0} coins", WaterSortProgression.DailyRewardCoins),
                    -144, y - 20, 295, 35, 23, alignment: TextAnchor.MiddleLeft, color: Mist);
                Button(action, 196, y, 215, 98, () => StartDaily(challenge), primary: !complete, name: "Play daily " + challenge.Day);
            }
            Pager(dailyPage, pages, -326, delta => dailyPage += delta);
            if (!string.IsNullOrEmpty(message))
                Label(message, 0, -435, 620, 76, 25, color: Mist);
            BackButton();
        }

        private void DrawReef()
        {
            reefZone = Mathf.Clamp(reefZone, 0, progression.Zones.Count - 1);
            var zone = progression.Zones[reefZone];
            reefSite = Mathf.Clamp(reefSite, 0, zone.Sites.Count - 1);
            var site = zone.Sites[reefSite];
            bool available = progression.IsZoneUnlocked(progress, zone.Id);
            var collection = progression.Items.Where(item => progress.owned.Contains(item.Sku)).ToArray();
            reefItem = Mathf.Clamp(reefItem, 0, Math.Max(0, collection.Length - 1));
            var selectedItem = collection.Length == 0 ? null : collection[reefItem];
            var existing = progression.GetPlacementAt(state, zone.Id, site.Id);
            string[] slots = zone.Sites.Select(value => progression.GetPlacementAt(state, zone.Id, value.Id)?.sku).ToArray();

            DrawHeading(T("reef.title", "Restore the reef"), T("reef.summary", "{0}  |  {1} of {2} sites planted", Wallet(),
                slots.Count(value => value != null), slots.Length));
            Label(zone.Title, 0, 370, 335, 64, 31);
            Button(T("reef.previous_zone", "Previous"), -238, 370, 151, 98, () => SwitchZone(-1),
                enabled: reefZone > 0, name: "Previous zone");
            Button(T("reef.next_zone", "Next"), 238, 370, 151, 98, () => SwitchZone(1),
                enabled: reefZone + 1 < progression.Zones.Count, name: "Next zone");
            ReefScene(0, 108, 637, 410, slots, available ? slot => { reefSite = slot; message = ""; Draw(); } : null,
                available ? reefSite : -1, reefZone, zone.Sites.Select(value => value.Title).ToArray());

            if (!available)
            {
                Label(T("reef.unlock", "Complete {0} story puzzles to open this zone.", zone.RequiredStoryWins), 0, -176, 620, 95, 29);
            }
            else if (selectedItem == null)
            {
                Label(T("reef.no_collection", "Earn coins by solving puzzles, then choose your first piece from the shop."),
                    0, -162, 600, 108, 29);
            }
            else
            {
                string siteText = existing == null ? T("reef.open_site", "{0} is open", site.Title) :
                    T("reef.filled_site", "{0} holds {1}", site.Title, progression.Items.First(value => value.Sku == existing.sku).Title);
                Label(siteText, 0, -132, 630, 60, 27, color: Mist);
                Button(T("common.previous", "Previous"), -236, -228, 152, 98, () => CycleReefItem(-1), enabled: reefItem > 0,
                    name: "Previous owned piece");
                Label(selectedItem.Title, 0, -228, 300, 60, 32);
                Button(T("common.next", "Next"), 236, -228, 152, 98, () => CycleReefItem(1),
                    enabled: reefItem + 1 < collection.Length, name: "Next owned piece");
                if (existing == null)
                    Button(T("reef.place", "Place at this site"), 0, -341, 420, 98,
                        () => PlaceReefItem(selectedItem.Sku, zone.Id, site.Id), primary: true, name: "Place at this site");
                else
                    Button(T("reef.remove", "Return piece to inventory"), 0, -341, 472, 98,
                        () => RemoveReefItem(existing.sku), name: "Return piece to inventory");
            }

            if (!string.IsNullOrEmpty(message))
                Label(message, 0, -436, 620, 66, 25, color: Mist);
            BackButton();
            Button(T("shop.tab", "Reef shop"), 7, -550, 178, 100, () => Navigate(ScreenPage.Shop), primary: true, name: "Reef shop");
            Button(T("achievements.tab", "Milestones"), 222, -550, 190, 100, () => Navigate(ScreenPage.Achievements), name: "Milestones");
        }

        private void SwitchZone(int offset)
        {
            reefZone += offset;
            reefSite = 0;
            message = "";
            Draw();
        }

        private void CycleReefItem(int offset)
        {
            reefItem += offset;
            message = "";
            Draw();
        }

        private void PlaceReefItem(string sku, string zone, string site)
        {
            var wallet = progress.Copy();
            var draft = state.Copy();
            if (!progression.TryPlace(wallet, draft, sku, zone, site))
                message = T("reef.place_error", "Choose an open site and a piece you own.");
            else if (WriteProgress(wallet, draft))
            {
                diagnostics.Track("reef_placement");
                message = T("reef.placed", "Your new placement was saved.");
            }
            Draw();
        }

        private void RemoveReefItem(string sku)
        {
            var draft = state.Copy();
            if (progression.RemovePlacement(draft, sku) && WriteProgress(progress.Copy(), draft))
                message = T("reef.removed", "Piece returned to your inventory.");
            Draw();
        }

        private void DrawShop()
        {
            DrawHeading(T("shop.title", "Reef collection"), Wallet());
            const int pageSize = 4;
            int pages = (progression.Items.Count + pageSize - 1) / pageSize;
            shopPage = Mathf.Clamp(shopPage, 0, pages - 1);
            var items = progression.Items.Skip(shopPage * pageSize).Take(pageSize).ToArray();
            for (int row = 0; row < items.Length; row++)
            {
                var item = items[row];
                bool owned = progress.owned.Contains(item.Sku);
                bool unlocked = progression.IsItemUnlocked(progress, item.Sku);
                bool afford = progress.coins >= item.Cost;
                float y = 310 - row * 151;
                var card = Card("Collection " + item.Sku, 0, y, 636, 133);
                UiElements.Image(item.Sku + " preview", card, -249, 0, 106, 106, Color.white, ReefArt.Item(item.Sku));
                Label(item.Title, -66, 23, 253, 51, 31, card, alignment: TextAnchor.MiddleLeft);
                string detail = owned ? T("shop.in_inventory", "In inventory") : unlocked
                    ? T("shop.cost", "{0} coins", item.Cost) : T("shop.unlock", "Unlock after {0} story wins", item.RequiredStoryWins);
                Label(detail, -64, -23, 255, 43, 21, card, alignment: TextAnchor.MiddleLeft, color: Mist);
                string action = owned ? T("shop.owned", "Owned") : unlocked
                    ? afford ? T("shop.buy", "Unlock") : T("shop.insufficient", "Need coins") : T("shop.locked", "Locked");
                Button(action, 201, 0, 193, 98, () => BuyReefItem(item.Sku), primary: !owned && unlocked && afford,
                    enabled: !owned && unlocked && afford, name: owned ? item.Sku + " restored" : item.Sku + " — " + item.Cost + " coins", parent: card);
            }
            Pager(shopPage, pages, -283, delta => shopPage += delta);
            if (!string.IsNullOrEmpty(message))
                Label(message, 0, -404, 630, 74, 25, color: Mist);
            BackButton();
        }

        private void BuyReefItem(string sku)
        {
            var wallet = progress.Copy();
            if (!progression.TryBuy(wallet, sku))
                message = T("shop.buy_error", "That piece is owned, locked, or costs more coins than you have.");
            else if (WriteProgress(wallet, state.Copy()))
            {
                message = T("shop.added", "Added to your inventory. Place it at an open reef site.");
                diagnostics.Track("coin_spend", "reef_item");
            }
            Draw();
        }

        private void DrawAchievements()
        {
            DrawHeading(T("achievements.title", "Milestones"), T("achievements.intro", "Earn coins as your reef and puzzle skills grow."));
            const int pageSize = 4;
            int pages = (progression.Achievements.Count + pageSize - 1) / pageSize;
            achievementPage = Mathf.Clamp(achievementPage, 0, pages - 1);
            var entries = progression.Achievements.Skip(achievementPage * pageSize).Take(pageSize).ToArray();
            for (int row = 0; row < entries.Length; row++)
            {
                var entry = entries[row];
                bool earned = progression.HasAchievement(progress, entry);
                int count = Math.Min(entry.Target, progression.AchievementProgress(progress, state, entry));
                float y = 328 - row * 150;
                Card("Milestone " + entry.Id, 0, y, 636, 136);
                Label(entry.Title, -74, y + 39, 438, 42, 31, alignment: TextAnchor.MiddleLeft, color: earned ? SeaGlass : Foam);
                Label(entry.Description, -49, y - 2, 487, 50, 23, alignment: TextAnchor.MiddleLeft, color: Mist);
                Label(earned ? T("achievements.earned", "Earned") : T("achievements.count", "{0}/{1}", count, entry.Target),
                    220, y + 28, 141, 42, 24, color: earned ? SeaGlass : Foam);
                Label(T("achievements.coins", "+{0} coins", entry.RewardCoins), -74, y - 45, 438, 32, 21,
                    alignment: TextAnchor.MiddleLeft, color: Mist);
            }
            Pager(achievementPage, pages, -282, delta => achievementPage += delta);
            BackButton();
        }

        private void Pager(int page, int pages, float y, Action<int> change)
        {
            if (pages <= 1)
                return;
            Button(T("common.previous", "Previous"), -222, y, 190, 98, () => { change(-1); Draw(); }, enabled: page > 0, name: "Previous page");
            Label(T("common.page", "{0} / {1}", page + 1, pages), 0, y, 192, 70, 27);
            Button(T("common.next", "Next"), 222, y, 190, 98, () => { change(1); Draw(); }, enabled: page + 1 < pages, name: "Next page");
        }

        private void DrawSettings()
        {
            DrawHeading(T("settings.title", "Settings"));
            Toggle(T("settings.sound", "Sound effects"), "sound", feedback.SoundEnabled, -160, 333,
                value => feedback.SoundEnabled = value);
            Toggle(T("settings.music", "Music"), "music", music.MusicEnabled, 160, 333,
                value => music.MusicEnabled = value);
            Toggle(T("settings.haptics", "Haptics"), "haptics", feedback.HapticsEnabled, -160, 218,
                value => feedback.HapticsEnabled = value);
            Toggle(T("settings.motion", "Reduced motion"), "reducedMotion", reducedMotion, 160, 218,
                value => reducedMotion = value);
            Toggle(T("settings.labels", "Liquid numbers"), "liquidNumbers", accessibilityLabels, -160, 103,
                value => accessibilityLabels = value);
            Toggle(T("settings.large_text", "Larger text"), "largeText", uiTextScale > 1, 160, 103,
                value => uiTextScale = value ? 1.2f : 1);

            Button(T("help.title", "Help"), -160, -94, 296, 100, () => Navigate(ScreenPage.Help), name: "Help");
            Button(T("privacy.title", "Privacy"), 160, -94, 296, 100, () => Navigate(ScreenPage.Privacy), name: "Privacy");
            Button(T("credits.title", "Credits"), -160, -211, 296, 100, () => Navigate(ScreenPage.Credits), name: "Credits");
            Button(T("diagnostics.title", "Diagnostics"), 160, -211, 296, 100, () => Navigate(ScreenPage.Diagnostics), name: "Diagnostics");
            BackButton();
        }

        private void Toggle(string title, string key, bool current, float x, float y, Action<bool> set)
        {
            string value = current ? T("common.on", "On") : T("common.off", "Off");
            var control = Button(null, x, y, 296, 100, () =>
            {
                set(!current);
                preferences.Write(key, !current);
                Draw();
            }, name: key + " setting");
            var parent = (RectTransform)control.transform;
            Label(title, -40, 0, 180, 82, 27, parent, alignment: TextAnchor.MiddleLeft);
            Color statusTint = current ? SeaGlass : (Color)new Color32(47, 86, 99, 255);
            var status = UiElements.RoundedPanel("Setting state", parent, 95, 0, 75, 43, statusTint);
            Label(value, 0, 0, 68, 40, 23, status.rectTransform, color: current ? Ink : Foam).fontStyle = FontStyle.Bold;
        }

        private void DrawHelp() => Information(T("help.title", "Help"),
            (T("help.pour", "How to pour"), T("help.pour_body", "Tap a tube, then an empty tube or one with the same top color. Fill each tube with one color.")),
            (T("help.stuck", "When you get stuck"), T("help.stuck_body", "Undo a move, try a hint, or restart the puzzle. These actions are free. Your collected coins and reef pieces stay.")),
            (T("help.support", "If something goes wrong"), T("help.support_body", "Reopen the game to recover your most recent save. For tester feedback, include the version shown in Diagnostics and what you did before the issue.")));

        private void DrawPrivacy() => Information(T("privacy.title", "Privacy"),
            (T("privacy.local", "Saved on this device"), T("privacy.local_body", "The game stores puzzle progress, rewards, reef placement and settings on this device.")),
            (T("privacy.network", "Offline play"), T("privacy.network_body", "Puzzles, the reef and daily challenges work offline. The game has no accounts, ads, real-money purchases or remote analytics integration.")),
            (T("privacy.diagnostics", "Diagnostics"), T("privacy.diagnostics_body", "Recent feature and error events are held in memory while you play. The diagnostics screen does not send them anywhere.")));

        private void DrawCredits() => Information(T("credits.title", "Credits"),
            ("Project Statue", T("credits.original", "Original game logic, puzzle layouts, reef illustrations, sound cues and ambient score developed for this project.")),
            ("Unity", T("credits.engine", "Built with Unity, Unity UI and the Unity Test Framework. Dependency attributions and asset origins are recorded in the project license inventory.")));

        private void Information(string heading, params (string Title, string Body)[] sections)
        {
            DrawHeading(heading);
            for (int i = 0; i < sections.Length; i++)
            {
                float y = 300 - i * 231;
                Card("Information", 0, y, 636, 205);
                Label(sections[i].Title, -5, y + 66, 552, 54, 32, alignment: TextAnchor.MiddleLeft);
                Label(sections[i].Body, -5, y - 22, 552, 112, 25, alignment: TextAnchor.UpperLeft, color: Mist);
            }
            BackButton();
        }

        private void DrawDiagnostics()
        {
            DrawHeading(T("diagnostics.title", "Diagnostics"), T("diagnostics.version", "Version {0}  |  Catalog {1}",
                Application.version, catalog.version));
            Label(T("diagnostics.local", "Recent local events from this play session"), 0, 359, 620, 56, 27, color: Mist);
            var recent = diagnostics.Snapshot().Reverse().Take(10).ToArray();
            for (int i = 0; i < recent.Length; i++)
            {
                var item = recent[i];
                Label(string.IsNullOrEmpty(item.Detail) ? item.Name : item.Name + "  ·  " + item.Detail,
                    0, 296 - i * 68, 587, 55, 25, alignment: TextAnchor.MiddleLeft);
            }
            BackButton();
        }
    }
}
