using UnityEngine;

namespace PoseSmith
{
    // Smooth only the visual pelvis. Re-solve both legs to their original targets.
    public struct PelvisHeight
    {
        bool ready;
        float height, velocity;

        // All heights are in the same space. ceiling is the highest reachable
        // pelvis for the active supports, computed by the caller's leg solver.
        public float Sample(float desired, float ceiling, float dt, float smoothTime)
        {
            if (!float.IsFinite(desired) || float.IsNaN(ceiling) ||
                float.IsNegativeInfinity(ceiling) || !float.IsFinite(dt) ||
                !float.IsFinite(smoothTime) || dt < 0 || smoothTime < 0)
                throw new System.ArgumentOutOfRangeException();

            if (!ready || smoothTime == 0)
            {
                ready = true;
                height = desired;
                velocity = 0;
            }
            else if (dt > 0)
                height = Mathf.SmoothDamp(height, desired, ref velocity, smoothTime,
                                          Mathf.Infinity, dt);
            if (height > ceiling)
            {
                height = ceiling;
                velocity = Mathf.Min(0, velocity);
            }
            return height;
        }
    }
}
