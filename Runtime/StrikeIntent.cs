using UnityEngine;

namespace PoseSmith
{
    [System.Serializable]
    public struct StrikeIntent
    {
        public float windup, contact, release;
        public Vector3 localTip, target;

        // Shift only the wrist position. Reject unreachable contacts instead of
        // inventing locomotion or silently changing the authored timing.
        public bool TrySample(Pose wrist, Pose wristAtContact, Vector3 shoulderAtContact,
                              float reach, float time, out Pose result)
        {
            result = wrist;
            if (!(windup < contact && contact < release && reach > 0) ||
                !float.IsFinite(time) || !float.IsFinite(reach) ||
                !float.IsFinite(windup) || !float.IsFinite(contact) || !float.IsFinite(release))
                return false;
            Vector3 required = target - wristAtContact.rotation * localTip;
            if (!(Vector3.Distance(required, shoulderAtContact) <= reach)) return false;
            Vector3 delta = required - wristAtContact.position;
            if (!float.IsFinite(delta.sqrMagnitude)) return false;
            if (time <= windup || time >= release) return true;
            float t = time < contact ? Mathf.InverseLerp(windup,contact,time)
                                     : Mathf.InverseLerp(release,contact,time);
            result.position += delta * Mathf.SmoothStep(0,1,t);
            return true;
        }
    }
}
