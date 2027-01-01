using UnityEngine;

namespace PoseSmith
{
    // One value per animated target. Sample in a single consistent space before IK.
    public struct Transition
    {
        public const float RunToIdle = .16f;
        public const float RunToStrike = .15f;
        public const float StrikeToStrike = .09f;

        Vector3 offset, rate;
        Quaternion rotation;
        float duration;

        public void Begin(Pose previous, Pose displayed, Pose incoming, Vector3 incomingVelocity,
                          float sampleInterval, float window, float secondsToContact)
        {
            duration = Mathf.Max(0, Mathf.Min(window, secondsToContact));
            offset = displayed.position - incoming.position;
            rotation = displayed.rotation * Quaternion.Inverse(incoming.rotation);
            rate = sampleInterval > 0
                ? (displayed.position - previous.position) / sampleInterval - incomingVelocity
                : Vector3.zero;
        }

        public Pose Sample(Pose target, float elapsed)
        {
            if (elapsed >= duration || duration <= 0) return target;
            float t = Mathf.Max(0, elapsed) / duration;
            var delta = new Vector3(Decay(offset.x, rate.x, t), Decay(offset.y, rate.y, t),
                                    Decay(offset.z, rate.z, t));
            float weight = 1 - t*t*t*(10 + t*(-15 + 6*t));
            return new Pose(target.position + delta,
                Quaternion.Slerp(Quaternion.identity, rotation, weight) * target.rotation);
        }

        // Normalized, factored adaptation of portalmk2/InertializationForUnity
        // InertiaAlgorithm.Inertialize (BSD-3-Clause, see THIRD-PARTY-LICENSE.txt).
        // Bound initial velocity to keep each residual monotone without shortening contact time.
        float Decay(float x, float velocity, float t)
        {
            if (x == 0) return 0;
            float slope = Mathf.Clamp(velocity * duration / x, -5, 0);
            float u = 1 - t;
            // Use zero initial acceleration when the original curve would kick away.
            float quadratic = Mathf.Max(-4 - slope, 6 + 3*slope);
            return x * u*u*u * (1 + (3 + slope)*t + quadratic*t*t);
        }
    }
}
