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

        public readonly struct Chain
        {
            public readonly Vector3 Root, Joint, Tip;
            public Chain(Vector3 root,Vector3 joint,Vector3 tip)
            { Root=root; Joint=joint; Tip=tip; }
        }

        public static bool Solve(Limits rig,Chain fk,Vector3 target,Vector3 pole,float weight,out Chain pose)
        {
            pose=fk;
            var ray=Vector3.Lerp(fk.Tip,target,weight)-fk.Root;
            float d=ray.magnitude;
            if(!(d>1e-5f && float.IsFinite(d) && rig.Near>0)) return false;
            var axis=ray/d;
            var bend=Vector3.ProjectOnPlane(pole,axis);
            if(bend.sqrMagnitude<1e-7f) bend=Vector3.ProjectOnPlane(fk.Joint-fk.Root,axis);
            if(!(bend.sqrMagnitude>1e-7f && float.IsFinite(bend.sqrMagnitude))) return false;
            float span=Clamp(d,rig.Near,rig.Far);
            float x=(rig.Upper*rig.Upper-rig.Lower*rig.Lower+span*span)/(2*span);
            float radius=Sqrt(Max(0,rig.Upper*rig.Upper-x*x));
            pose=new Chain(fk.Root,fk.Root+axis*x+bend.normalized*radius,fk.Root+axis*span);
            return Abs(span-d)<1e-5f;
        }
    }
}
