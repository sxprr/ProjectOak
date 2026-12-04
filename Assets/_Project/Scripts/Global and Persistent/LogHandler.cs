using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;


public static class LogHandler
{
    private static readonly Dictionary<string, string> Tags = new Dictionary<string, string>();

    // Builds "[ClassName]" once per file and caches it. Color markup is Editor-only.
    private static string GetTag(string file)
    {
        lock (Tags) // Debug.Log is thread-safe, so the cache should be too
        {
            if (Tags.TryGetValue(file, out var cached)) return cached;

            var className = Path.GetFileNameWithoutExtension(file);

            uint hash = 2166136261;
            unchecked
            {
                foreach (char c in className)
                    hash = (hash ^ c) * 16777619;
            }

#if UNITY_EDITOR
            var hex = ColorUtility.ToHtmlStringRGB(
                Color.HSVToRGB(hash / (float)uint.MaxValue, 0.6f, 1f));
            var tag = $"<color=#{hex}><b>[{className}]</b></color>";
#else
            var tag = $"[{className}]";
#endif
            Tags[file] = tag;
            return tag;
        }
    }

    [System.Diagnostics.Conditional("UNITY_EDITOR"), HideInCallstack]
    public static void Log(object message, Object context = null, [CallerFilePath] string file = "")
        => Debug.Log($"{GetTag(file)} {message}", context);

    [HideInCallstack]
    public static void LogWarning(object message, Object context = null, [CallerFilePath] string file = "")
        => Debug.LogWarning($"{GetTag(file)} {message}", context);

    [HideInCallstack]
    public static void LogError(object message, Object context = null, [CallerFilePath] string file = "")
        => Debug.LogError($"{GetTag(file)} {message}", context);
}