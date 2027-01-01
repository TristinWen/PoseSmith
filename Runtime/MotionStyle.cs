using UnityEngine;
namespace PoseSmith
{
    [System.Serializable]
    public struct MotionStyle
    {
        [Range(-1,1)] public float carriage;
        [Range(0,1)] public float swing;
        // Local additive shoulder layer. Supply an unmodified base each sample.
        public Quaternion Shoulder(Quaternion basis, float cycle, bool right, float fatigue, float weight)
        {
            if (!float.IsFinite(cycle + weight + swing + carriage + fatigue))
                throw new System.ArgumentOutOfRangeException();
            float tired = Mathf.Clamp01(fatigue);
            float phase = Mathf.Sin(2 * Mathf.PI * cycle) * (right ? -1 : 1);
            return basis * Quaternion.Euler(
                phase * 8 * Mathf.Clamp01(swing) * (1 - .5f * tired) * Mathf.Clamp01(weight),
                0, (right ? -1 : 1) * (4 * Mathf.Clamp(carriage,-1,1) - 3 * tired) * Mathf.Clamp01(weight));
        }
    }
}
