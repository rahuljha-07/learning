using System;
using System.Collections;
using UnityEngine;

namespace Statue.UI
{
    public static class UiMotion
    {
        public static IEnumerator Tween(float duration, Action<float> update)
        {
            for (float elapsed = 0; elapsed < duration; elapsed += Time.unscaledDeltaTime)
            {
                update(Mathf.SmoothStep(0, 1, elapsed / duration));
                yield return null;
            }
            update(1);
        }
    }
}
