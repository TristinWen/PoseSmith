using UnityEngine;

namespace PoseSmith
{
    public static class Stance
    {
        // Ground-plane projections in world metres. For a straight hip path
        // the intersection of the endpoint discs covers the entire segment.
        public static bool TryPlant(Vector2 preferred, Vector2 entry, Vector2 exit,
                                    float radius, out Vector2 anchor)
        {
            anchor = preferred;
            if (!(radius > 0) || !float.IsFinite(radius) ||
                !float.IsFinite(preferred.sqrMagnitude) ||
                !float.IsFinite(entry.sqrMagnitude) || !float.IsFinite(exit.sqrMagnitude))
                return false;
            Vector2 midpoint = (entry + exit) * .5f;
            if (Vector2.Distance(entry, midpoint) > radius) return false;
            var candidate = exit + Vector2.ClampMagnitude(preferred - exit, radius);
            if (Vector2.Distance(candidate, entry) > radius)
                candidate = entry + Vector2.ClampMagnitude(preferred - entry, radius);
            if (Vector2.Distance(candidate, exit) > radius ||
                Vector2.Distance(candidate, entry) > radius)
                candidate = midpoint;
            anchor = candidate;
            return true;
        }
    }
}
