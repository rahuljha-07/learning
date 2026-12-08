using System;
using System.Collections;
using Statue.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Statue.WaterSort
{
    public sealed partial class WaterSortGame
    {
        private const float TubeHeight = 196;
        private const float TubeWidth = 114;
        private const float MaskOffset = -2;
        private const float SelectionLift = 13;
        private static readonly Color32[] WaterColors =
        {
            new Color32(255, 108, 128, 255), new Color32(66, 205, 235, 255),
            new Color32(253, 197, 72, 255), new Color32(183, 150, 255, 255),
            new Color32(82, 220, 145, 255), new Color32(252, 148, 83, 255),
            new Color32(113, 154, 251, 255), new Color32(246, 129, 204, 255)
        };

        private Coroutine pourAnimation;
        private Coroutine selectionAnimation;
        private Puzzle displayedBoard;
        private TubeView[] tubeViews;

        private sealed class TubeView
        {
            public RectTransform Frame;
            public Vector2 Rest;
            public Image Focus;
            public Image Completion;
            public RectTransform[] Layers;
            public Image[] Paint;
            public Text[] Digits;
            public Image[] Badges;
            public int[] DisplayedColors;
            public bool ShowDigits;
            public float Tilt;
            public float SurfaceHeight;
            public GameObject Number;
            public readonly TubeFillGeometry FillGeometry = new TubeFillGeometry();

            public void Pose(Vector2 position, float tilt)
            {
                Frame.anchoredPosition = position;
                if (tilt == Tilt)
                    return;

                Tilt = tilt;
                Frame.localRotation = Quaternion.Euler(0, 0, tilt);
                FillGeometry.Orient(tilt);
            }

            public void Fill(int[] contents, float volume, int incomingColor)
            {
                float lower = FillGeometry.HeightAt(0);
                var upright = Quaternion.Euler(0, 0, -Tilt);
                SurfaceHeight = lower + MaskOffset;
                for (int i = 0; i < Layers.Length; i++)
                {
                    var layer = Layers[i];
                    bool visible = volume - i > .003f;
                    if (layer.gameObject.activeSelf != visible)
                        layer.gameObject.SetActive(visible);
                    if (!visible)
                        continue;

                    float upper = FillGeometry.HeightAt(Mathf.Min(i + 1, volume) / Layers.Length);
                    float height = upper - lower;
                    int color = i < contents.Length ? contents[i] : incomingColor;
                    if (DisplayedColors[i] != color)
                    {
                        DisplayedColors[i] = color;
                        Paint[i].color = ColorFor(color);
                        Digits[i].text = color.ToString();
                    }
                    layer.sizeDelta = new Vector2(214, Mathf.Max(.3f, height - 1.45f));
                    layer.anchoredPosition = upright * new Vector2(0, (lower + upper) * .5f);
                    layer.localRotation = upright;
                    Badges[i].enabled = ShowDigits && height >= 22 && Mathf.Abs(Tilt) < 14;
                    Digits[i].enabled = Badges[i].enabled;
                    SurfaceHeight = upper + MaskOffset;
                    lower = upper;
                }
            }
        }

        private static Color ColorFor(int color) => WaterColors[(color - 1) % WaterColors.Length];

        private void DrawBoard(Puzzle state, float centerY = 90)
        {
            tubeViews = new TubeView[state.Count];
            int columns = state.Count <= 4 ? state.Count : Mathf.CeilToInt(state.Count / 2f);
            columns = Mathf.Clamp(columns, 1, 5);
            int rows = Mathf.CeilToInt(state.Count / (float)columns);
            float ySpacing = Mathf.Min(225, 434f / Mathf.Max(1, rows - 1));
            for (int i = 0; i < state.Count; i++)
            {
                int id = i;
                int row = i / columns;
                int rowSize = Mathf.Min(columns, state.Count - row * columns);
                float xSpacing = Mathf.Min(154, 550f / Mathf.Max(1, rowSize - 1));
                float x = (i % columns - (rowSize - 1) * .5f) * xSpacing;
                float y = centerY + ((rows - 1) * .5f - row) * ySpacing;
                var frame = Panel("Tube " + (i + 1), x, y, TubeWidth, TubeHeight, Color.clear);
                var halo = UiElements.Image("Tube focus", frame, 0, -99, 125, 34,
                    SeaGlass, ReefArt.PlacementRing);
                var glass = UiElements.Image("Glass silhouette", frame, 0, 0, TubeWidth, TubeHeight,
                    Color.white, ReefArt.Glass);
                if (displayedBoard == null && !state.Solved)
                    MakeButton(frame, () => Tap(id)).targetGraphic = glass;

                var mask = UiElements.Image("Liquid mask", frame, 0, MaskOffset, 92, 176, Color.white, ReefArt.TubeMask);
                mask.gameObject.AddComponent<Mask>().showMaskGraphic = false;
                var view = new TubeView
                {
                    Frame = frame,
                    Rest = new Vector2(x, y),
                    Focus = halo,
                    Layers = new RectTransform[state.Capacity],
                    Paint = new Image[state.Capacity],
                    Digits = new Text[state.Capacity],
                    Badges = new Image[state.Capacity],
                    DisplayedColors = new int[state.Capacity],
                    ShowDigits = accessibilityLabels
                };
                view.FillGeometry.Orient(0);
                for (int c = 0; c < view.Layers.Length; c++)
                {
                    var layer = UiElements.Image("Liquid", mask.rectTransform, 0, 0, 214, 40, Color.white, ReefArt.LiquidShade);
                    var badge = UiElements.RoundedPanel("Color marker", layer.rectTransform, 0, 0, 35, 29,
                        new Color32(15, 33, 51, 235));
                    view.Layers[c] = layer.rectTransform;
                    view.Paint[c] = layer;
                    view.Badges[c] = badge;
                    view.Digits[c] = Label("", 0, 0, 34, 29, 21, badge.rectTransform);
                    view.Digits[c].fontStyle = FontStyle.Bold;
                }

                var contents = state.Tube(i);
                view.Fill(contents, contents.Length, 1);
                UiElements.Image("Glass rim and highlights", frame, 0, 0, TubeWidth, TubeHeight,
                    Color.white, ReefArt.GlassRim);
                var done = UiElements.Image("Completion glow", frame, 0, -89, 113, 51,
                    new Color32(255, 220, 150, 0), ReefArt.PlacementRing);
                view.Completion = done;
                view.Number = Label((i + 1).ToString(), 0, -113, 80, 28, 21, frame, color: Mist,
                    name: "Tube number").gameObject;
                tubeViews[i] = view;
            }
            UpdateTubeSelection();
        }

        private void UpdateTubeSelection()
        {
            if (tubeViews == null)
                return;

            StopTubeSelection();
            for (int i = 0; i < tubeViews.Length; i++)
            {
                var tube = tubeViews[i];
                bool active = selected == i && displayedBoard == null;
                tube.Focus.enabled = active;
                if (!active || reducedMotion)
                    tube.Pose(tube.Rest, 0);
            }

            if (selected >= 0 && selected < tubeViews.Length && displayedBoard == null && !reducedMotion)
            {
                var tube = tubeViews[selected];
                var initial = tube.Frame.anchoredPosition;
                selectionAnimation = StartCoroutine(UiMotion.Tween(.12f,
                    t => tube.Pose(Vector2.Lerp(initial, tube.Rest + Vector2.up * SelectionLift, t), 0)));
            }
        }

        private void StopTubeSelection()
        {
            if (selectionAnimation != null)
                StopCoroutine(selectionAnimation);
            selectionAnimation = null;
        }

        private void RefreshBoard()
        {
            UpdateTubeSelection();
            for (int i = 0; i < tubeViews.Length; i++)
            {
                var contents = session.Current.Tube(i);
                tubeViews[i].Fill(contents, contents.Length, 1);
            }
            RefreshPuzzleHud();
        }

        private void PlayPour(Puzzle before, int from, int to, int amount, bool solved)
        {
            if (reducedMotion)
            {
                if (solved)
                    feedback.PlayCompletion();
                else
                    feedback.PlayPour();
                FinishPour(solved);
                return;
            }

            displayedBoard = before;
            StopTubeSelection();
            SetScreenInput(false);
            tubeViews[from].Focus.enabled = false;
            pourAnimation = StartCoroutine(AnimatePour(before, from, to, amount, solved));
        }

        private IEnumerator AnimatePour(Puzzle before, int from, int to, int amount, bool solved)
        {
            var source = tubeViews[from];
            var destination = tubeViews[to];
            var sourceContents = before.Tube(from);
            var destinationContents = before.Tube(to);
            int color = sourceContents[sourceContents.Length - 1];
            var start = source.Frame.anchoredPosition;
            var goal = destination.Frame.anchoredPosition;
            float side = goal.x < start.x ? 1 : -1;
            if (Mathf.Abs(goal.x + side * 151) > 345)
                side = -side;
            var approach = goal + new Vector2(92 * side, 151);
            float tilt = side * 59;

            var streamNode = new GameObject("Water stream", typeof(RectTransform), typeof(PourStreamGraphic));
            var stream = streamNode.GetComponent<PourStreamGraphic>();
            Position(stream.rectTransform, root, 0, 0, 720, 1280);
            stream.sprite = ReefArt.LiquidShade;
            stream.color = ColorFor(color);
            stream.maskable = false;
            stream.raycastTarget = false;
            stream.enabled = false;
            int sourceOrder = source.Frame.GetSiblingIndex();
            source.Frame.SetAsLastSibling();
            stream.transform.SetAsLastSibling();
            source.Number.SetActive(false);
            yield return UiMotion.Tween(.18f, t =>
                source.Pose(Vector2.Lerp(start, approach, t) + Vector2.up * (22 * Mathf.Sin(t * Mathf.PI)), 0));
            yield return UiMotion.Tween(.15f, t =>
            {
                source.Pose(approach, t * tilt);
                source.Fill(sourceContents, sourceContents.Length, color);
            });

            var lip = (Vector2)stream.rectTransform.InverseTransformPoint(
                source.Frame.TransformPoint(Vector3.up * 91));
            feedback.PlayPour();
            stream.enabled = true;
            yield return UiMotion.Tween(.24f + .07f * amount, t =>
            {
                float transferred = amount * t;
                source.Fill(sourceContents, sourceContents.Length - transferred, color);
                destination.Fill(destinationContents, destinationContents.Length + transferred, color);
                var surface = (Vector2)stream.rectTransform.InverseTransformPoint(root.TransformPoint(
                    goal + new Vector2(0, destination.SurfaceHeight)));
                float strength = Mathf.Min(Mathf.Clamp01(t * 12), Mathf.Clamp01((1 - t) * 12));
                stream.Flow(lip, surface, strength, t);
            });
            stream.enabled = false;
            Destroy(streamNode);

            yield return UiMotion.Tween(.18f, t =>
            {
                source.Pose(Vector2.Lerp(approach, source.Rest, t), tilt * (1 - t));
                source.Fill(sourceContents, sourceContents.Length - amount, color);
            });
            source.Frame.SetSiblingIndex(sourceOrder);
            source.Number.SetActive(true);
            if (solved)
            {
                feedback.PlayCompletion();
                yield return UiMotion.Tween(.35f, t =>
                {
                    float glow = Mathf.Sin(t * Mathf.PI);
                    for (int i = 0; i < tubeViews.Length; i++)
                    {
                        var tube = tubeViews[i];
                        var paint = new Color(1, .86f, .56f, glow * .88f);
                        tube.Completion.color = paint;
                        tube.Completion.rectTransform.localScale = Vector3.one * (.72f + t * .5f);
                    }
                });
            }
            FinishPour(solved);
        }

        private void FinishPour(bool solved)
        {
            pourAnimation = null;
            displayedBoard = null;
            if (solved)
                Draw();
            else
            {
                SetScreenInput(true);
                RefreshBoard();
            }
        }

        private void StopPour()
        {
            if (pourAnimation != null)
                StopCoroutine(pourAnimation);
            pourAnimation = null;
            displayedBoard = null;
        }
    }
}
