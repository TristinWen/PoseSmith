using UnityEngine;

namespace PoseSmith
{
    public enum SweepResult { Miss, Hit, Uncertain }

    // World-space endpoints in metres. Interpolate linearly over one simulation tick.
    public struct BladeFrame
    {
        public Vector3 grip, tip, center;

        // Plan once at authored contact using the predicted center at that time.
        public bool TryAim(float maxDegrees, out Quaternion correction)
        {
            correction = Quaternion.identity;
            Vector3 blade = tip-grip, to = center-grip;
            if (!float.IsFinite(maxDegrees) || maxDegrees < 0 || maxDegrees >= 180 ||
                !float.IsFinite(blade.sqrMagnitude + to.sqrMagnitude) ||
                to.sqrMagnitude < 1e-8f || to.sqrMagnitude > blade.sqrMagnitude)
                return false;
            if (Vector3.Angle(blade,to) > maxDegrees) return false;
            correction = Quaternion.FromToRotation(blade.normalized,to.normalized);
            return true;
        }

        static float Distance(Vector3 a, Vector3 b)
        {
            Vector3 edge = b-a;
            float d = edge.sqrMagnitude;
            return d == 0 ? a.magnitude :
                (a + edge * Mathf.Clamp01(-Vector3.Dot(a,edge)/d)).magnitude;
        }

        public SweepResult Sweep(BladeFrame next, float radius, out float fraction)
        {
            fraction = float.NaN;
            Vector3 a = grip-center, b = tip-center;
            Vector3 c = next.grip-next.center, d = next.tip-next.center;
            float travel = Mathf.Max(Vector3.Distance(a,c), Vector3.Distance(b,d));
            if (!float.IsFinite(radius) || radius <= 0 || !float.IsFinite(travel) ||
                !float.IsFinite(a.sqrMagnitude+b.sqrMagnitude+c.sqrMagnitude+d.sqrMagnitude))
                throw new System.ArgumentOutOfRangeException();

            float initial = Distance(a,b);
            if (initial <= radius)
            {
                fraction = 0;
                return SweepResult.Hit;
            }
            // Every material point moves by at most travel over the tick.
            if (initial > radius + travel) return SweepResult.Miss;
            int steps = Mathf.CeilToInt(Mathf.Clamp(travel/(radius*.25f), 1, 64));
            float previous = initial;
            bool ambiguous = false;
            for (int i=1; i<=steps; i++)
            {
                float t = (float)i/steps;
                float current = Distance(Vector3.Lerp(a,c,t), Vector3.Lerp(b,d,t));
                if (current <= radius)
                {
                    fraction = t;
                    return SweepResult.Hit;
                }
                // Endpoint distance bounds must overlap for an intervening contact.
                if (previous + current <= 2*radius + travel/steps)
                    ambiguous = true;
                previous = current;
            }
            return ambiguous ? SweepResult.Uncertain : SweepResult.Miss;
        }
    }
}
