using UnityEngine;

namespace Statue.UI
{
    /// <summary>Fits a stable portrait layout into the display's usable area.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public sealed class PortraitStage : MonoBehaviour
    {
        private RectTransform canvasRect;
        private RectTransform stage;
        private Vector2 designSize;
        private Rect screenSafeArea;
        private Vector2 screenSize;
        private Vector2 canvasSize;

        public RectTransform Initialize(Vector2 referenceSize)
        {
            canvasRect = (RectTransform)transform;
            designSize = referenceSize;
            var node = new GameObject("Safe portrait stage", typeof(RectTransform));
            stage = (RectTransform)node.transform;
            stage.SetParent(canvasRect, false);
            stage.sizeDelta = referenceSize;
            Canvas.ForceUpdateCanvases();
            UpdateLayout();
            return stage;
        }

        private void LateUpdate() => UpdateLayout();

        private void UpdateLayout()
        {
            if (stage == null)
                return;

            var nextScreen = new Vector2(Screen.width, Screen.height);
            var nextSafe = Screen.safeArea;
            var nextCanvas = canvasRect.rect.size;
            if (nextScreen == screenSize && nextCanvas == canvasSize && nextSafe == screenSafeArea)
                return;

            screenSize = nextScreen;
            canvasSize = nextCanvas;
            screenSafeArea = nextSafe;
            if (screenSize.x <= 0 || screenSize.y <= 0 || canvasSize.x <= 0 || canvasSize.y <= 0)
                return;

            var area = PlaceInsideSafeArea(screenSafeArea, screenSize, designSize);
            var pixelToCanvas = new Vector2(canvasSize.x / screenSize.x, canvasSize.y / screenSize.y);
            stage.anchorMin = stage.anchorMax = new Vector2(.5f, .5f);
            stage.anchoredPosition = Vector2.Scale(area.center - screenSize * .5f, pixelToCanvas);
            stage.localScale = new Vector3(area.width / designSize.x * pixelToCanvas.x,
                area.height / designSize.y * pixelToCanvas.y, 1);
        }

        public static Rect PlaceInsideSafeArea(Rect safeArea, Vector2 displaySize, Vector2 referenceSize)
        {
            float left = Mathf.Clamp(safeArea.xMin, 0, displaySize.x);
            float right = Mathf.Clamp(safeArea.xMax, 0, displaySize.x);
            float bottom = Mathf.Clamp(safeArea.yMin, 0, displaySize.y);
            float top = Mathf.Clamp(safeArea.yMax, 0, displaySize.y);
            if (right <= left || top <= bottom)
            {
                left = bottom = 0;
                right = displaySize.x;
                top = displaySize.y;
            }

            float scale = Mathf.Min((right - left) / referenceSize.x, (top - bottom) / referenceSize.y);
            var size = referenceSize * scale;
            var center = new Vector2((left + right) * .5f, (bottom + top) * .5f);
            return new Rect(center - size * .5f, size);
        }
    }
}
