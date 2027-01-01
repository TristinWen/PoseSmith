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
    }
}
