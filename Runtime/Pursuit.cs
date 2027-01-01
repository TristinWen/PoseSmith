using UnityEngine;

namespace PoseSmith
{
    public static class Pursuit
    {
        // Snapshot at swing entry. Predict only horizontal travel and never
        // move the simulation root. The foot solver owns reach and lift.
        public static Vector3 Plan(Vector3 root, Vector3 target, Vector3 velocity,
            float horizon, float spacing, float travel, float predictionLimit)
        {
            if (!float.IsFinite(horizon + spacing + travel + predictionLimit) ||
                horizon < 0 || spacing < 0 || travel < 0 || predictionLimit < 0 ||
                !float.IsFinite(root.sqrMagnitude + target.sqrMagnitude + velocity.sqrMagnitude))
                throw new System.ArgumentOutOfRangeException();
            velocity.y = 0;
            target.y = root.y;
            Vector3 offset = target-root + Vector3.ClampMagnitude(velocity*horizon,predictionLimit);
            return root + offset.normalized * Mathf.Clamp(offset.magnitude-spacing,0,travel);
        }

        public static int Lead(Vector3 first, Vector3 second, Vector3 forward) =>
            Vector3.Dot(second-first,forward)>0 ? 1 : 0;

        // Replace only the current sample after IK. Never drag earlier trail points.
        public static bool SyncTrail(float clock, float sampleTime, Vector3 grip,
            Vector3 tip, float fraction, ref Vector3 point, ref Vector3 width)
        {
            if (!float.IsFinite(clock) || clock != sampleTime ||
                !(fraction >= 0 && fraction <= 1) ||
                !float.IsFinite(grip.sqrMagnitude + tip.sqrMagnitude)) return false;
            point = tip;
            width = (grip-tip)*fraction;
            return true;
        }
    }
}
