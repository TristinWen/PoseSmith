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

        // Independent support and chest frames allow the ribs to lead the hand.
        public static Chain Counter(Limits rig,Vector3 socket,Quaternion pelvis,Quaternion chest,
            int side,float load,float follow)
        {
            var carry=Quaternion.Slerp(pelvis,chest,.78f);
            float drive=Clamp01(load)-Clamp01(follow);
            var upper=carry*Quaternion.Euler(-side*21,0,-12+19*drive)*Vector3.down;
            var lower=carry*Quaternion.Euler(-side*5,-side*9,74+24*drive)*Vector3.down;
            var elbow=socket+ShoulderSwing(chest,upper)*rig.Upper;
            return new Chain(socket,elbow,elbow+lower*rig.Lower);
        }

        public static Quaternion PelvicFollow(Quaternion pelvis,Quaternion chest,float freeAngle=40)
        {
            float excess=Max(0,Quaternion.Angle(pelvis,chest)-freeAngle);
            return Quaternion.RotateTowards(pelvis,chest,excess*excess/(excess+14));
        }

        public readonly struct Capsule
        {
            public readonly Vector3 A,B;
            public readonly float Radius;
            public Capsule(Vector3 a,Vector3 b,float radius)
            {
                if(!(radius>=0 && float.IsFinite(a.sqrMagnitude+b.sqrMagnitude+radius)))
                    throw new System.ArgumentOutOfRangeException();
                A=a; B=b; Radius=radius;
            }

            // Closest points on finite segments, including a zero-length sphere.
            public float Gap(Capsule other)
            {
                var u=B-A; var v=other.B-other.A; var w=A-other.A;
                float a=u.sqrMagnitude,b=Vector3.Dot(u,v),c=v.sqrMagnitude;
                float d=Vector3.Dot(u,w),e=Vector3.Dot(v,w);
                float den=a*c-b*b;
                float t=den>1e-8f*a*c ? Clamp01((a*e-b*d)/den) : 0;
                float s=a>0 ? Clamp01((b*t-d)/a) : 0;
                t=c>0 ? Clamp01((e+b*s)/c) : 0;
                s=a>0 ? Clamp01((b*t-d)/a) : 0;
                return (w+u*s-v*t).magnitude-Radius-other.Radius;
            }
        }

        [System.Flags]
        public enum Fault { None=0, Length=1, Flex=2, Behind=4, Reversed=8, Body=16, Weapon=32 }

        public static Fault Inspect(Limits rig,Chain arm,Quaternion chest,int side,Capsule body,Capsule blade)
        {
            var a=arm.Joint-arm.Root;
            var b=arm.Tip-arm.Joint;
            var reach=a+b;
            Fault result=Fault.None;
            if(!(Abs(a.magnitude-rig.Upper)<.0001f && Abs(b.magnitude-rig.Lower)<.0001f))
                return Fault.Length;
            if(reach.magnitude<rig.Near-.0001f || reach.magnitude>rig.Far+.0001f) result|=Fault.Flex;
            if(Vector3.Angle(a,ShoulderSwing(chest,a))>1 ||
                Vector3.Dot(chest*Vector3.right,reach)<-.15f*rig.Upper) result|=Fault.Behind;
            if(Vector3.Dot(Vector3.ProjectOnPlane(a,reach),ShoulderGuide(chest,reach,side))<-.001f)
                result|=Fault.Reversed;
            var cuff=new Capsule(arm.Joint,arm.Tip,.17f*rig.Upper);
            if(cuff.Gap(body)<0) result|=Fault.Body;
            if(cuff.Gap(blade)<0) result|=Fault.Weapon;
            return result;
        }

        // Evaluate in scratch space. A failed search never mutates the supplied pose.
        public static bool Repair(Limits rig,Chain original,Chain guide,Quaternion chest,int side,
            Capsule body,Capsule blade,out Chain accepted)
        {
            accepted=original;
            if(Inspect(rig,original,chest,side,body,blade)==Fault.None) return true;
            for(int i=0;i<5;i++){
                var outward=chest*Vector3.forward*(side*i*.12f*rig.Upper);
                var pole=guide.Joint-guide.Root+outward;
                if(!Solve(rig,original,guide.Tip+outward,pole,1,out var candidate)) continue;
                if(Inspect(rig,candidate,chest,side,body,blade)!=Fault.None) continue;
                accepted=candidate;
                return true;
            }
            return false;
        }

        public static Pose View(Vector3 focus,Quaternion facing,float radius,int view)
        {
            if(!(radius>0 && float.IsFinite(radius)) || view<0 || view>=4)
                throw new System.ArgumentOutOfRangeException();
            float yaw=view==3 ? 45 : view*90;
            var eye=facing*Quaternion.Euler(0,yaw,0)*Vector3.right*radius;
            return new Pose(focus+eye,Quaternion.LookRotation(-eye,facing*Vector3.up));
        }

        // Host callback reads its own render target. Never advance the simulation here.
        public static void Review(Camera camera,Vector3 focus,Quaternion facing,float radius,
            System.Action<int> capture)
        {
            var t=camera.transform;
            var saved=new Pose(t.position,t.rotation);
            var active=RenderTexture.active;
            try{
                for(int i=0;i<4;i++){
                    var pose=View(focus,facing,radius,i);
                    t.SetPositionAndRotation(pose.position,pose.rotation);
                    camera.Render();
                    capture(i);
                }
            }finally{
                t.SetPositionAndRotation(saved.position,saved.rotation);
                RenderTexture.active=active;
            }
        }
    }
}
