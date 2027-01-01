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

        // Local X forward, Y up, side along Z. Elevation reduces the rear reach.
        public static Vector3 ShoulderGuide(Quaternion chest,Vector3 reach,int side)
        {
            if(side!=1 && side!=-1) throw new System.ArgumentOutOfRangeException();
            var local=Quaternion.Inverse(chest)*reach.normalized;
            float high=SmoothStep(0,1,Max(0,local.y));
            return chest*new Vector3(-.32f+.25f*high,-.86f,side*(.46f+.24f*high));
        }

        public static Vector3 ShoulderSwing(Quaternion chest,Vector3 direction,float rear=35)
        {
            var local=Quaternion.Inverse(chest)*direction.normalized;
            float angle=Clamp(rear-20*Max(0,local.y),0,85)*Deg2Rad;
            if(local.x>=-Sin(angle)) return direction;
            var plane=new Vector3(0,local.y,local.z);
            if(plane.sqrMagnitude<1e-6f) plane=Vector3.down;
            return chest*(plane.normalized*Cos(angle)-Vector3.right*Sin(angle))*direction.magnitude;
        }
    }
}
