using System;
using UnityEngine;
using static UnityEngine.Mathf;

namespace PoseSmith
{
    public static class StrikePlan
    {
        // Neutral palm axis is rig calibrated. Pass a separate desired elbow pole for each side.
        public static bool Anatomical(ArmMotion.Limits rig, ArmMotion.Chain arm, Vector3 palm,
            Vector3 pole, float maxBend, float maxWrist)
        {
            var upper = arm.Joint-arm.Root;
            var lower = arm.Tip-arm.Joint;
            var reach = upper+lower;
            return rig.Near>0 && Abs(upper.magnitude-rig.Upper)<.0001f &&
                Abs(lower.magnitude-rig.Lower)<.0001f && reach.magnitude>=rig.Near-.0001f &&
                reach.magnitude<=rig.Far+.0001f && palm.sqrMagnitude>1e-8f &&
                Vector3.Angle(lower,palm)<=maxWrist &&
                Vector3.Dot(Vector3.ProjectOnPlane(upper,reach),pole)>0 &&
                Vector3.Angle(upper,lower)<=maxBend;
        }

        public enum Cut { Across, Rising, Falling, Thrust }

        // X forward. Side gives the signed travel across the victim, not handedness.
        public static Vector3 Direction(Cut cut,int side)
        {
            if(Abs(side)!=1) throw new ArgumentOutOfRangeException(nameof(side));
            var lateral=side*Vector3.forward;
            return cut switch {
                Cut.Across => lateral,
                Cut.Rising => (lateral+Vector3.up).normalized,
                Cut.Falling => (lateral-Vector3.up).normalized,
                Cut.Thrust => Vector3.right,
                _ => throw new ArgumentOutOfRangeException(nameof(cut))
            };
        }

        public static bool Aligned(Cut cut,int side,Vector3 before,Vector3 after,float tolerance=30)
        {
            var travel=after-before;
            return travel.sqrMagnitude>1e-8f && Vector3.Angle(travel,Direction(cut,side))<=tolerance;
        }

        public static bool Wind(ArmMotion.Limits rig,ArmMotion.Chain ready,Vector3 pole,
            Cut cut,int side,float depth,float width,out ArmMotion.Chain loaded)
        {
            loaded=ready;
            if(!(depth>0 && width>=0 && float.IsFinite(depth+width))) return false;
            var offset=-Vector3.right*depth-Direction(cut,side)*width;
            if(!ArmMotion.Solve(rig,ready,ready.Root+offset,pole,1,out var result)) return false;
            loaded=result;
            return true;
        }

        // Remap normalized time between full load and contact only. Derivative is one at both ends.
        public static float Lead(float phase,float load,float contact,float strength)
        {
            if(!(load>=0 && load<contact && contact<=1 && strength>=0 && strength<=1 &&
                 float.IsFinite(phase))) throw new ArgumentOutOfRangeException();
            float t=InverseLerp(load,contact,phase);
            return phase+(contact-load)*strength*2*t*t*(1-t)*(1-t);
        }

        public static Vector3 Drive(float phase,float load,float contact,float strength)
            => new Vector3(Lead(phase,load,contact,strength),Lead(phase,load,contact,strength*.55f),phase);

        // Grip sockets and measured hands are in the same frame. Supply the same pair twice for one hand.
        public static bool Held(Vector3 a,Vector3 b,Vector3 socketA,Vector3 socketB,float tolerance)
            => (a-socketA).magnitude<=tolerance && (b-socketB).magnitude<=tolerance;

        public static float BrakeTime(WeaponLoad weapon,float torque)
        {
            if(!(torque>0 && float.IsFinite(torque) && weapon.inertia>0 && weapon.angularSpeed>=0 &&
                float.IsFinite(weapon.inertia+weapon.angularSpeed))) throw new ArgumentOutOfRangeException();
            return weapon.inertia*weapon.angularSpeed/torque;
        }

        // Grounded samples only. Repeat a stance foot for single support.
        public static bool Supported(Balance mass,Vector3 velocity,float height,Vector3 footA,
            Vector3 footB,Vector3 anchorA,Vector3 anchorB,float radius,float slip)
        {
            return Held(footA,footB,anchorA,anchorB,slip) &&
                Balance.Outside(mass.Capture(velocity,height),footA,footB,radius)==0;
        }

        // Two cubic spans with shared velocity at contact. Endpoints are at rest.
        public static Vector3 Sweep(Vector3 wind,Vector3 hit,Vector3 follow,float t,float contact)
        {
            if(!(contact>0 && contact<1 && float.IsFinite(t))) throw new ArgumentOutOfRangeException();
            var incoming=(hit-wind)/contact;
            var outgoing=(follow-hit)/(1-contact);
            float speed=Min(incoming.magnitude,outgoing.magnitude);
            var velocity=(incoming.normalized+outgoing.normalized).normalized*speed;
            if(Vector3.Dot(incoming,outgoing)<=0) velocity=Vector3.zero;
            bool first=t<contact;
            float u=first ? Clamp01(t/contact) : Clamp01((t-contact)/(1-contact));
            float h=u*u*(3-2*u);
            return first ? Vector3.Lerp(wind,hit,h)+velocity*(contact*u*u*(u-1))
                         : Vector3.Lerp(hit,follow,h)+velocity*((1-contact)*u*(1-u)*(1-u));
        }

        // Offline search. The scorer must evaluate the whole motion on scratch data.
        // Negative or nonfinite cost vetoes a candidate. Ties keep the earlier option.
        public static bool Choose(Vector3 original,Vector3 rear,Vector3 lateral,float step,
            Func<Vector3,float> cost,out Vector3 result)
        {
            result=original;
            if(!(step>0 && float.IsFinite(step+original.sqrMagnitude+rear.sqrMagnitude+lateral.sqrMagnitude)))
                throw new ArgumentOutOfRangeException();
            float best=float.PositiveInfinity;
            for(int i=0;i<9;i++){
                int a=(i%3+1)%3-1, b=(i/3+1)%3-1;
                var wind=original+(a*rear+b*lateral)*step;
                float score=cost(wind);
                if(score>=0 && score<best){ best=score; result=wind; }
            }
            return float.IsFinite(best);
        }

        public static void Sequence(int frames,int hz,Action<int,float> sample,Action<int,int> render)
        {
            if(frames<1 || hz<1) throw new ArgumentOutOfRangeException();
            for(int i=0;i<frames;i++){
                sample(i,(float)i/hz);
                for(int view=0;view<4;view++) render(i,view);
            }
        }

        public static void Review(Camera camera,int frames,int hz,Func<float,Pose> sample,float radius,
            Action<int,int> capture)
        {
            var saved=new Pose(camera.transform.position,camera.transform.rotation);
            var active=RenderTexture.active;
            Pose actor=default;
            try {
                Sequence(frames,hz,(_,t)=>actor=sample(t),(frame,view)=>{
                    var pose=ArmMotion.View(actor.position,actor.rotation,radius,view);
                    camera.transform.SetPositionAndRotation(pose.position,pose.rotation);
                    camera.Render();
                    capture(frame,view);
                });
            } finally {
                camera.transform.SetPositionAndRotation(saved.position,saved.rotation);
                RenderTexture.active=active;
            }
        }
    }
}
