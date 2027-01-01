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

        // Carry the outgoing local wrist velocity as a bounded Hermite residual.
        // Sample incoming at elapsed time. All times are simulation seconds.
        public static Pose Carry(Pose incoming, Pose entry, Pose shown, Vector3 relativeVelocity,
            float elapsed, float window, float limit)
        {
            if (!float.IsFinite(elapsed) || !float.IsFinite(window) || !float.IsFinite(limit) ||
                limit < 0 || !float.IsFinite(relativeVelocity.sqrMagnitude))
                throw new System.ArgumentOutOfRangeException();
            if (window <= 0 || elapsed >= window) return incoming;
            float t = Mathf.Clamp01(elapsed/window);
            float u = 1-t;
            float weight = u*u*(1+2*t);
            incoming.position += weight*(shown.position-entry.position)
                + Vector3.ClampMagnitude(relativeVelocity*window,limit)*t*u*u;
            var delta = shown.rotation*Quaternion.Inverse(entry.rotation);
            incoming.rotation = Quaternion.Slerp(Quaternion.identity,delta,weight)*incoming.rotation;
            return incoming;
        }

        // Return to the live rest pose as the weapon retracts.
        public static Pose Recover(Pose rest, Pose ready, Pose low, float phase)
        {
            if (!float.IsFinite(phase)) throw new System.ArgumentOutOfRangeException(nameof(phase));
            float t = Mathf.Clamp01(phase);
            float k = Mathf.SmoothStep(0,1,t);
            float arc = 4*k*(1-k);
            return new Pose(Vector3.Lerp(ready.position,rest.position,k)
                + arc*(low.position-(ready.position+rest.position)*.5f),
                Quaternion.Slerp(Quaternion.Slerp(ready.rotation,rest.rotation,k),low.rotation,arc));
        }
    }
}
