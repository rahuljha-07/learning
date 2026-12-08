using System;
using UnityEngine;
using UnityEngine.UI;

namespace Statue.UI
{
    public static class UiElements
    {
        private static Sprite rounded;

        public static RectTransform Place(RectTransform rect, RectTransform parent, float x, float y,
            float width, float height)
        {
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
            rect.sizeDelta = new Vector2(width, height);
            rect.anchoredPosition = new Vector2(x, y);
            return rect;
        }

        public static Image Image(string name, RectTransform parent, float x, float y,
            float width, float height, Color color, Sprite sprite = null)
        {
            var node = new GameObject(name, typeof(RectTransform), typeof(Image));
            var image = node.GetComponent<Image>();
            Place(image.rectTransform, parent, x, y, width, height);
            image.color = color;
            image.sprite = sprite;
            image.raycastTarget = false;
            return image;
        }

        public static Image RoundedPanel(string name, RectTransform parent, float x, float y,
            float width, float height, Color color)
        {
            if (rounded == null)
                rounded = CreateRoundedSprite();

            var image = Image(name, parent, x, y, width, height, color, rounded);
            image.type = UnityEngine.UI.Image.Type.Sliced;
            return image;
        }

        public static Text Text(string name, string value, RectTransform parent, float x, float y,
            float width, float height, Font font, int fontSize, Color color,
            TextAnchor alignment = TextAnchor.MiddleCenter)
        {
            var node = new GameObject(name, typeof(RectTransform), typeof(Text));
            var text = node.GetComponent<Text>();
            Place(text.rectTransform, parent, x, y, width, height);
            text.font = font;
            text.text = value;
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = alignment;
            text.raycastTarget = false;
            text.supportRichText = false;
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = Mathf.Min(fontSize, Mathf.Max(16, Mathf.RoundToInt(fontSize * .75f)));
            text.resizeTextMaxSize = fontSize;
            return text;
        }

        public static Button Button(Image target, Action action)
        {
            target.raycastTarget = true;
            var button = target.gameObject.AddComponent<Button>();
            button.targetGraphic = target;
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(.83f, .95f, .96f);
            colors.selectedColor = colors.highlightedColor;
            colors.pressedColor = new Color(.66f, .80f, .83f);
            colors.disabledColor = new Color(1, 1, 1, .48f);
            colors.fadeDuration = .08f;
            button.colors = colors;
            button.onClick.AddListener(() => action());
            return button;
        }

        private static Sprite CreateRoundedSprite()
        {
            const int size = 48;
            const float radius = 17;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "UI rounded corner",
                hideFlags = HideFlags.HideAndDontSave,
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = Mathf.Max(0, Mathf.Abs(x + .5f - size * .5f) - (size * .5f - radius));
                float dy = Mathf.Max(0, Mathf.Abs(y + .5f - size * .5f) - (size * .5f - radius));
                float distance = Mathf.Sqrt(dx * dx + dy * dy);
                byte alpha = (byte)Mathf.RoundToInt(255 * Mathf.Clamp01(radius - distance + .5f));
                pixels[y * size + x] = new Color32(255, 255, 255, alpha);
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            var sprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(.5f, .5f), 100,
                0, SpriteMeshType.FullRect, Vector4.one * 20);
            sprite.hideFlags = HideFlags.HideAndDontSave;
            return sprite;
        }
    }
}
