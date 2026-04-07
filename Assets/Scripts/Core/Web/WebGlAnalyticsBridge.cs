using System.Runtime.InteropServices;

namespace Asteroids.Core.Web
{
    public static class WebGlAnalyticsBridge
    {
        public static void LogEvent(string eventName)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            LogFirebaseEvent(eventName);
#endif
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void LogFirebaseEvent(string eventName);
#endif
    }
}
