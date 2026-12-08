using Statue.Core;
using UnityEngine;

namespace Statue.UI
{
    public sealed class UnityGamePreferences : IGamePreferences
    {
        private readonly string prefix;

        public UnityGamePreferences(string prefix) => this.prefix = prefix;

        public bool Read(string key, bool fallback) => PlayerPrefs.GetInt(prefix + key, fallback ? 1 : 0) != 0;

        public void Write(string key, bool value)
        {
            PlayerPrefs.SetInt(prefix + key, value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }

    public sealed class MobileHaptics : IHaptics
    {
        public void Completion()
        {
#if !UNITY_EDITOR && (UNITY_ANDROID || UNITY_IOS)
            Handheld.Vibrate();
#endif
        }
    }
}
