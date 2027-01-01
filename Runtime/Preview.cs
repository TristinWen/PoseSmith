using System.Collections.Generic;
using UnityEngine;

namespace PoseSmith
{
    // Editor-session overrides only. Players always use authored values.
    public static class Preview
    {
        public static float Weight(string key, float authored = 1f)
        {
#if UNITY_EDITOR
            if (values.TryGetValue(key, out float value)) return value;
#endif
            return authored;
        }

#if UNITY_EDITOR
        static readonly Dictionary<string, float> values = new();
        public static int Revision { get; private set; }

        public static void Apply(int expected, IReadOnlyDictionary<string, float> patch)
        {
            if (expected != Revision) throw new System.InvalidOperationException("Stale preview");
            foreach (var pair in patch)
                if (string.IsNullOrWhiteSpace(pair.Key) || !float.IsFinite(pair.Value)
                    || pair.Value < 0 || pair.Value > 1)
                    throw new System.ArgumentException("Invalid weight");
            foreach (var pair in patch) values[pair.Key] = pair.Value;
            Revision++;
        }

        public static void Reset()
        {
            values.Clear();
            Revision++;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void BeginSession() => Reset();
#endif
    }
}
