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
    }
}
