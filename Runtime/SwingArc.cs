using UnityEngine;

namespace PoseSmith
{
    public static class SwingArc
    {
        // Model-space offset. Use the swing leg's outward axis, never the planted leg.
        public static Vector3 Offset(float phase, Vector3 outward, float width, float lift)
        {
            if (!float.IsFinite(phase) || !float.IsFinite(width) || !float.IsFinite(lift)
                || width < 0 || lift < 0 || !float.IsFinite(outward.sqrMagnitude))
                throw new System.ArgumentOutOfRangeException();
            outward.y = 0;
            if (width > 0 && outward.magnitude <= 1e-5f)
                throw new System.ArgumentException("Missing lateral direction", nameof(outward));
            if (phase <= 0 || phase >= 1) return Vector3.zero;
            float envelope = 4 * phase * (1 - phase);
            return (outward.normalized * width + Vector3.up * lift)
                * (envelope * envelope * envelope);
        }
    }
}
