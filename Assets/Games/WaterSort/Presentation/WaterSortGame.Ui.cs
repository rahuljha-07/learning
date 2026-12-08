using System;
using System.Collections.Generic;
using Statue.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Statue.WaterSort
{
    public sealed partial class WaterSortGame
    {
        private static readonly Color Foam = new Color32(232, 247, 243, 255);
        private static readonly Color Ink = new Color32(9, 32, 43, 255);
        private static readonly Color SeaGlass = new Color32(95, 224, 204, 255);
        private static readonly Color Mist = new Color32(170, 207, 211, 255);
        private static readonly Color Slate = new Color32(21, 62, 76, 255);
        private bool accessibilityLabels = true;
        private float uiTextScale = 1;
        private CanvasGroup screenFade;
        private Coroutine screenTransition;

        private void CreateCanvas()
        {
            var canvas = new GameObject("Statue Canvas", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(PortraitStage));
            canvas.transform.SetParent(transform, false);
            canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvas.GetComponent<CanvasScaler>();
            var referenceSize = new Vector2(720, 1280);
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = referenceSize;
            scaler.matchWidthOrHeight = .5f;

            var art = UiElements.Image("Open water", (RectTransform)canvas.transform,
                0, 0, 0, 0, Color.white, ReefArt.Background);
            art.rectTransform.anchorMin = Vector2.zero;
            art.rectTransform.anchorMax = Vector2.one;
            root = canvas.GetComponent<PortraitStage>().Initialize(referenceSize);
            screenFade = root.gameObject.AddComponent<CanvasGroup>();

            if (FindFirstObjectByType<EventSystem>() == null)
            {
                var input = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                input.transform.SetParent(transform, false);
            }
        }

        private void ClearScreen()
        {
            StopTubeSelection();
            StopScreenTransition();
            SetScreenInput(true);
            tubeViews = null;
            foreach (Transform child in root)
            {
                child.gameObject.SetActive(false);
                Destroy(child.gameObject);
            }
        }

        private void StopScreenTransition()
        {
            if (screenTransition != null)
                StopCoroutine(screenTransition);
            screenTransition = null;
            if (screenFade != null)
                screenFade.alpha = 1;
        }

        private void SetScreenInput(bool enabled)
        {
            if (screenFade == null)
                return;

            screenFade.interactable = enabled;
            screenFade.blocksRaycasts = enabled;
        }

        private void AnimateScreenEntry()
        {
            if (!reducedMotion)
                screenTransition = StartCoroutine(UiMotion.Tween(.18f, t => screenFade.alpha = Mathf.Lerp(.75f, 1, t)));
        }

        private RectTransform Panel(string name, float x, float y, float width, float height, Color color,
            RectTransform parent = null)
        {
            return UiElements.Image(name, parent ?? root, x, y, width, height, color).rectTransform;
        }

        private RectTransform Card(string name, float x, float y, float width, float height,
            Color? tint = null, RectTransform parent = null)
        {
            var border = UiElements.RoundedPanel(name, parent ?? root, x, y, width, height,
                new Color32(45, 94, 106, 255));
            UiElements.RoundedPanel("Card surface", border.rectTransform, 0, 0, width - 2, height - 2,
                tint ?? new Color32(12, 43, 56, 255));
            return border.rectTransform;
        }

        private static void Position(RectTransform rect, RectTransform parent, float x, float y,
            float width, float height)
        {
            UiElements.Place(rect, parent, x, y, width, height);
        }

        private Text Label(string value, float x, float y, float width, float height, int size = 28,
            RectTransform parent = null, TextAnchor alignment = TextAnchor.MiddleCenter,
            Color? color = null, string name = "Label")
        {
            int scaled = Mathf.RoundToInt(size * uiTextScale);
            return UiElements.Text(name, value, parent ?? root, x, y, width, height, font, scaled,
                color ?? Foam, alignment);
        }

        private Button Button(string value, float x, float y, float width, float height, Action action,
            bool primary = false, bool enabled = true, string name = null, RectTransform parent = null)
        {
            var surface = UiElements.RoundedPanel(name ?? value, parent ?? root, x, y, width, height,
                primary ? SeaGlass : new Color32(47, 99, 111, 255));
            var fill = primary ? surface : UiElements.RoundedPanel("Button surface", surface.rectTransform,
                0, 0, width - 2, height - 2, Slate);

            var button = MakeButton(surface.rectTransform, action);
            button.targetGraphic = fill;
            var shades = button.colors;
            shades.disabledColor = new Color(.69f, .74f, .76f);
            button.colors = shades;
            button.interactable = enabled;

            Label(value, 0, 0, width - 28, height - 10, 27, surface.rectTransform,
                color: primary ? Ink : Foam).fontStyle = primary ? FontStyle.Bold : FontStyle.Normal;
            return button;
        }

        private static Button MakeButton(RectTransform rect, Action action)
        {
            Button button = null;
            button = UiElements.Button(rect.GetComponent<Image>(), () =>
            {
                if (button.IsActive() && button.IsInteractable())
                    action();
            });
            return button;
        }

        private void DrawHeading(string title, string subtitle = null, float titleWidth = 652)
        {
            Label(title, -330 + titleWidth * .5f, 523, titleWidth, 85, 56,
                alignment: TextAnchor.MiddleLeft).fontStyle = FontStyle.Bold;
            if (!string.IsNullOrEmpty(subtitle))
                Label(subtitle, -4, 458, 652, 55, 27, alignment: TextAnchor.MiddleLeft, color: Mist);
        }

        private RectTransform ReefScene(float x, float y, float width, float height,
            IReadOnlyList<string> slots, Action<int> onSlot = null, int focusedSlot = -1, int zone = 0)
        {
            var stage = Card("Restoration habitat", x, y, width, height);
            var art = UiElements.Image("Habitat", stage, 0, 0, width - 8, height - 8, Color.white, ReefArt.Habitat(zone));
            art.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            int count = slots?.Count ?? 0;
            int columns = Mathf.Min(3, count);
            float cellWidth = Mathf.Min(210, (width - 36) / Mathf.Max(1, columns));
            float cellHeight = Mathf.Min(168, (height - 26) / Mathf.Max(1, Mathf.CeilToInt(count / (float)Mathf.Max(1, columns))));

            for (int i = 0; i < count; i++)
            {
                int slot = i;
                int row = i / columns;
                int rowCount = Mathf.Min(columns, count - row * columns);
                float slotX = (i % columns - (rowCount - 1) * .5f) * cellWidth;
                float slotY = count <= columns ? -height * .085f : (height - cellHeight) * .5f - 15 - row * cellHeight;
                float size = Mathf.Min(cellWidth - 8, cellHeight);
                string item = slots[i];
                bool empty = string.IsNullOrEmpty(item);
                var marker = UiElements.Image("Placement slot " + (i + 1), art.rectTransform, slotX, slotY,
                    Mathf.Max(size, 90), Mathf.Max(size, 90), Color.clear);
                Color inactive = empty ? new Color32(158, 228, 223, 157) : new Color32(98, 168, 174, 120);
                Color markerColor = focusedSlot == i ? SeaGlass : inactive;
                var ring = UiElements.Image("Placement ring", marker.rectTransform, 0, empty ? 0 : -size * .28f,
                    size * (empty ? .48f : .80f), size * (empty ? .48f : .23f), markerColor, ReefArt.PlacementRing);
                if (onSlot != null)
                    MakeButton(marker.rectTransform, () => onSlot(slot)).targetGraphic = ring;
                if (focusedSlot == i)
                    UiElements.Image("Selected site outline", marker.rectTransform, 0, ring.rectTransform.anchoredPosition.y,
                        ring.rectTransform.sizeDelta.x + 14, ring.rectTransform.sizeDelta.y + 14, SeaGlass, ReefArt.PlacementRing);
                if (empty)
                    Label("+", 0, 0, 45, 45, 30, marker.rectTransform, color: markerColor);
                else
                    UiElements.Image(item, marker.rectTransform, 0, 4, size, size, Color.white, ReefArt.Item(item));
            }

            return stage;
        }
    }
}
