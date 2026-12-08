using UnityEngine;

namespace Statue.Core
{
    public sealed class LocalAnalytics : IAnalytics
    {
        public void Track(string eventName, string detail = "")
        {
            if (Debug.isDebugBuild)
                Debug.Log("Statue event: " + eventName + " " + detail);
        }
    }
}
