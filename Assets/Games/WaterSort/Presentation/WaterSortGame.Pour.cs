using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Statue.WaterSort
{
    public sealed partial class WaterSortGame
    {
        private const float TubeHeight = 190;
        private const float LayerHeight = 43;
        private const float LayerSpacing = 46;
        private const float FirstLayerBottom = -90.5f;
        private Coroutine pourAnimation;
        private Puzzle displayedBoard;
        private TubeView[] tubeViews;

        private sealed class TubeView
        {
            public RectTransform Frame;
            public RectTransform[] Layers;
            public Image[] Colors;
            public Text[] Digits;
            public int[] DisplayedColors;

            public void Pose(Vector2 position, float tilt)
            {
                Frame.anchoredPosition = position;
                Frame.localRotation = Quaternion.Euler(0, 0, tilt);
                foreach (var layer in Layers)
                    layer.localRotation = Quaternion.Euler(0, 0, -tilt);
            }

            public void Fill(int[] contents, float volume, int incomingColor)
            {
                for (int i = 0; i < Layers.Length; i++)
                {
                    var layer = Layers[i];
                    float height = Mathf.Clamp01(volume - i) * LayerHeight;
                    bool visible = height > .1f;
                    if (layer.gameObject.activeSelf != visible)
                        layer.gameObject.SetActive(visible);
                    if (!visible)
                        continue;

                    int color = i < contents.Length ? contents[i] : incomingColor;
                    if (DisplayedColors[i] != color)
                    {
                        DisplayedColors[i] = color;
                        var paint = ColorFor(color);
                        Colors[i].color = paint;
                        Digits[i].text = color.ToString();
                        Digits[i].color = paint.grayscale > .55f ? new Color(.035f, .11f, .16f) : Color.white;
                    }
                    layer.sizeDelta = new Vector2(82, height);
                    layer.anchoredPosition = new Vector2(0, FirstLayerBottom + i * LayerSpacing + height / 2);
                    Digits[i].enabled = height >= 29;
                }
            }
        }

        private static Color ColorFor(int color) => Palette[(color - 1) % Palette.Length];

        private void DrawBoard(Puzzle state)
        {
            tubeViews = new TubeView[state.Count];
            int columns = Math.Min(4, state.Count);
            for (int i = 0; i < state.Count; i++)
            {
                int id = i;
                float x = (i % columns - (columns - 1) / 2f) * 144;
                float y = 180 - (i / columns) * 220;
                bool lifted = selected == i && displayedBoard == null;
                var frame = Panel("Tube " + (i + 1), x, y + (lifted && !reducedMotion ? 12 : 0), 104, TubeHeight,
                    lifted ? new Color(.30f, .64f, .68f) : new Color(.15f, .26f, .32f));
                if (displayedBoard == null)
                    MakeButton(frame, () => Tap(id));

                var mask = Panel("Liquid mask", 0, 0, 88, 184, Color.white, frame);
                mask.GetComponent<Image>().raycastTarget = false;
                mask.gameObject.AddComponent<Mask>().showMaskGraphic = false;
                var view = new TubeView
                {
                    Frame = frame,
                    Layers = new RectTransform[state.Capacity],
                    Colors = new Image[state.Capacity],
                    Digits = new Text[state.Capacity],
                    DisplayedColors = new int[state.Capacity]
                };
                for (int c = 0; c < view.Layers.Length; c++)
                {
                    var layer = Panel("Liquid", 0, 0, 82, LayerHeight, Color.white, mask);
                    Label("", 0, 0, 82, LayerHeight, 20, layer);
                    view.Layers[c] = layer;
                    view.Colors[c] = layer.GetComponent<Image>();
                    view.Colors[c].raycastTarget = false;
                    view.Digits[c] = layer.GetComponentInChildren<Text>();
                }

                var contents = state.Tube(i);
                view.Fill(contents, contents.Length, 1);
                Label((i + 1).ToString(), 0, -115, 100, 28, 20, frame);
                tubeViews[i] = view;
            }
        }

        private void PlayPour(Puzzle before, int from, int to, int amount, bool solved)
        {
            if (reducedMotion)
            {
                if (solved)
                    feedback.PlayCompletion();
                else
                    feedback.PlayPour();
                Draw();
                return;
            }

            displayedBoard = before;
            Draw();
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
            var approach = goal + new Vector2(91 * side, 157);
            float tilt = side * 58;

            var stream = Panel("Pour stream", 0, 0, 6, 0, ColorFor(color));
            stream.GetComponent<Image>().raycastTarget = false;
            source.Frame.SetAsLastSibling();
            yield return Tween(.18f, t => source.Pose(Vector2.Lerp(start, approach, t), 0));
            yield return Tween(.15f, t => source.Pose(approach, t * tilt));

            var lip = (Vector2)root.InverseTransformPoint(source.Frame.TransformPoint(Vector3.up * (TubeHeight / 2)));
            feedback.PlayPour();
            yield return Tween(.24f + .07f * amount, t =>
            {
                float transferred = amount * t;
                source.Fill(sourceContents, sourceContents.Length - transferred, color);
                destination.Fill(destinationContents, destinationContents.Length + transferred, color);
                var surface = goal + Vector2.up * (FirstLayerBottom + LayerSpacing * (destinationContents.Length + transferred));
                var span = surface - lip;
                stream.anchoredPosition = lip + span * .5f;
                stream.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(span.y, span.x) * Mathf.Rad2Deg - 90);
                stream.sizeDelta = new Vector2(6, span.magnitude);
            });

            stream.gameObject.SetActive(false);
            yield return Tween(.18f, t => source.Pose(Vector2.Lerp(approach, start, t), tilt * (1 - t)));
            pourAnimation = null;
            displayedBoard = null;
            if (solved)
                feedback.PlayCompletion();
            Draw();
        }

        private static IEnumerator Tween(float duration, Action<float> update)
        {
            for (float elapsed = 0; elapsed < duration; elapsed += Time.unscaledDeltaTime)
            {
                update(Mathf.SmoothStep(0, 1, elapsed / duration));
                yield return null;
            }
            update(1);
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
