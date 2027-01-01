using UnityEngine;

namespace PoseSmith
{
    // Accumulate required vertical lift over a sampled path (metres).
    public struct ClearanceArc
    {
        public float Height { get; private set; }
        public int Samples { get; private set; }
        public bool Blocked { get; private set; }

        static float Shape(float t)
        {
            float a=4*t*(1-t);
            return a*a;
        }

        public void Observe(float phase, float lowestPoint, float surface)
        {
            if (!(phase>=0 && phase<=1) || !float.IsFinite(surface-lowestPoint))
                throw new System.ArgumentException("Invalid probe");
            Samples++;
            float gap=surface-lowestPoint;
            if(gap<=0) return;
            float shape=Shape(phase);
            if(shape<1e-6f) Blocked=true;
            else Height=Mathf.Max(Height,gap/shape);
        }

        public bool TryOffset(float phase, float budget, out float lift)
        {
            lift=0;
            if(Samples==0 || Blocked || !(phase>=0 && phase<=1)
                || !float.IsFinite(budget) || Height>budget) return false;
            lift=Height*Shape(phase);
            return true;
        }
    }
}
