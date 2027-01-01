using UnityEngine;
using static UnityEngine.Mathf;

namespace PoseSmith
{
    // Coordinates are in metres in one shared frame. No scene or animation clock.
    public static class ArmMotion
    {
        public readonly struct Limits
        {
            public readonly float Upper, Lower, Near, Far;
            public Limits(float upper,float lower,float maxFlex=145,float minFlex=8)
            {
                if(!(upper>0 && lower>0 && maxFlex>minFlex && minFlex>0 && maxFlex<180 &&
                     float.IsFinite(upper+lower))) throw new System.ArgumentOutOfRangeException();
                Upper=upper;
                Lower=lower;
                float Span(float angle)=>Sqrt(upper*upper+lower*lower+2*upper*lower*Cos(angle*Deg2Rad));
                Near=Span(maxFlex);
                Far=Span(minFlex);
            }
        }
    }
}
