using UnityEngine;

namespace PoseSmith
{
    // Ankle-local box, with the origin at the ankle. +X is forward.
    public readonly struct Footprint
    {
        public readonly float heel, toe, halfWidth, height;

        public Footprint(float heel, float toe, float halfWidth, float height)
        {
            if (!float.IsFinite(heel+toe+halfWidth+height) ||
                heel < 0 || toe < 0 || halfWidth < 0 || height < 0)
                throw new System.ArgumentOutOfRangeException();
            this.heel = heel;
            this.toe = toe;
            this.halfWidth = halfWidth;
            this.height = height;
        }

        public static Footprint Measure(Bounds localBounds)
        {
            var lo = localBounds.min;
            var hi = localBounds.max;
            if (localBounds.size.sqrMagnitude <= 0 || lo.y >= 0)
                throw new System.ArgumentException("Missing sole below ankle");
            return new Footprint(Mathf.Max(0,-lo.x),Mathf.Max(0,hi.x),
                Mathf.Max(-lo.z,hi.z),-lo.y);
        }

        // Preserve the leading edge when the target shoe is longer.
        public float Setback(Footprint reference, Vector3 localUphill) =>
            Mathf.Max(0, Extent(localUphill)-reference.Extent(localUphill));

        public float Extent(Vector3 localDirection) =>
            Mathf.Max(-heel*localDirection.x, toe*localDirection.x)
            + halfWidth*Mathf.Abs(localDirection.z) - height*localDirection.y;

        // Vertical ankle correction for a plane. The caller bounds the reach.
        public float PlaneLift(Pose ankle, Vector3 point, Vector3 normal)
        {
            if (!(normal.y > 1e-5f) || !float.IsFinite(normal.sqrMagnitude))
                throw new System.ArgumentException("Expected upward surface");
            return (Vector3.Dot(point-ankle.position,normal)
                + Extent(Quaternion.Inverse(ankle.rotation)*-normal))/normal.y;
        }

        // Continuous conservative envelope approaching each riser.
        public static float Rise(float edge, float depth, float rise, int count, float margin)
        {
            if (!float.IsFinite(edge) || !float.IsFinite(depth+rise+margin)
                || depth <= 0 || rise < 0 || count < 1 || margin <= 0 || margin > depth)
                throw new System.ArgumentOutOfRangeException();
            float index = Mathf.Clamp(Mathf.Ceil(edge/depth),0,count);
            if (index >= count) return count*rise;
            return (index + Mathf.SmoothStep(0,1,1+(edge-index*depth)/margin))*rise;
        }
    }
}
