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
            if (evaluating || expected != Revision) throw new System.InvalidOperationException("Stale preview");
            foreach (var pair in patch)
                if (string.IsNullOrWhiteSpace(pair.Key) || !float.IsFinite(pair.Value)
                    || pair.Value < 0 || pair.Value > 1)
                    throw new System.ArgumentException("Invalid weight");
            foreach (var pair in patch) values[pair.Key] = pair.Value;
            Revision++;
        }

        public static void Reset()
        {
            if (evaluating) throw new System.InvalidOperationException("Preview locked");
            values.Clear();
            Revision++;
        }

        static bool evaluating;

        // Lower is better. A null score rejects a take. The evaluator must
        // recreate its own scene state and must not write assets.
        public static float Search(int expected, string key, IReadOnlyList<float> candidates,
            System.Func<float?> evaluate, bool apply = false)
        {
            if (evaluating || expected != Revision)
                throw new System.InvalidOperationException("Stale preview");
            if (string.IsNullOrWhiteSpace(key) || candidates.Count == 0 || candidates.Count > 64)
                throw new System.ArgumentException("Invalid search");
            foreach (float v in candidates)
                if (!float.IsFinite(v) || v < 0 || v > 1)
                    throw new System.ArgumentOutOfRangeException();
            bool present = values.TryGetValue(key, out float original);
            float winner = Weight(key), best = float.PositiveInfinity;
            var trials = new List<float>(candidates.Count+1) { winner };
            foreach (float v in candidates)
                if (!trials.Contains(v)) trials.Add(v);
            evaluating = true;
            try
            {
                foreach (float value in trials)
                {
                    values[key] = value;
                    float score = evaluate() ?? float.PositiveInfinity;
                    if (float.IsFinite(score) && score < best)
                    {
                        best = score;
                        winner = value;
                    }
                }
            }
            finally
            {
                if (present) values[key] = original;
                else values.Remove(key);
                evaluating = false;
            }
            if (!float.IsFinite(best)) throw new System.InvalidOperationException("No feasible take");
            if (apply && Weight(key) != winner)
                Apply(expected, new Dictionary<string,float>{{key,winner}});
            return winner;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void BeginSession() => Reset();
#endif
    }
}
