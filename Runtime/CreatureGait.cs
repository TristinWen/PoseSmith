using UnityEngine;

namespace PoseSmith
{
    // One channel per limb. A zero lift channel is in stance.
    public static class CreatureGait
    {
        public static float Lift(float cycle, float offset, float stance, float height)
        {
            if (!(stance>0 && stance<1 && height>=0) || !float.IsFinite(cycle+offset)
                || !float.IsFinite(height)) throw new System.ArgumentOutOfRangeException();
            float t=Mathf.Repeat(cycle+offset,1);
            if(t<=stance) return 0;
            float s=Mathf.Sin(Mathf.PI*(t-stance)/(1-stance));
            return height*s*s;
        }

        // Preserve the incoming load at a stop, then release it on the simulation clock.
        public static float Release(float previous, float requested, float dt, float seconds)
        {
            if (!(dt>=0 && seconds>0 && previous>=0 && previous<=1 && requested>=0 && requested<=1)
                || !float.IsFinite(dt+seconds)) throw new System.ArgumentOutOfRangeException();
            if(dt==0) return previous;
            return Mathf.Max(requested,previous-dt/seconds);
        }
    }
}
