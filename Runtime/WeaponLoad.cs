using UnityEngine;
namespace PoseSmith
{
    public struct WeaponLoad
    {
        public float inertia, tipSpeed, angularSpeed;
        public float StopTorque(float seconds)
        {
            if (!(seconds > 0 && float.IsFinite(seconds))) throw new System.ArgumentOutOfRangeException();
            return inertia * angularSpeed / seconds;
        }

        // Rod approximation around a moving grip. Does not measure axial roll.
        public static WeaponLoad Sample(Vector3 previous, Vector3 current, float kg, float centerFraction, float dt)
        {
            float length = current.magnitude;
            if (!(kg > 0 && dt > 0 && centerFraction >= 0 && centerFraction <= 1 &&
                  length > .0001f && previous.magnitude > .0001f &&
                  float.IsFinite(length + previous.magnitude + kg + dt)))
                throw new System.ArgumentOutOfRangeException();
            return new WeaponLoad {
                inertia = kg * length * length * (1f / 12 + centerFraction * centerFraction),
                tipSpeed = (current - previous).magnitude / dt,
                angularSpeed = Vector3.Angle(previous, current) * Mathf.Deg2Rad / dt
            };
        }
    }
}
