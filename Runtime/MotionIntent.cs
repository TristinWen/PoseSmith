using UnityEngine;

namespace PoseSmith
{
    [System.Serializable]
    public struct MotionIntent
    {
        public float duration, impact, anticipation, follow;
        public Vector3 windOffset, exitOffset;

        // End effector points in a common frame. Preserve the scheduled contact.
        public Vector3 Sample(float seconds, Vector3 rest, Vector3 contact, Vector3 recovery)
        {
            if (!(0<anticipation && anticipation<impact && impact<follow && follow<duration)
                || !float.IsFinite(duration) || !float.IsFinite(seconds)
                || !float.IsFinite(rest.sqrMagnitude+contact.sqrMagnitude+recovery.sqrMagnitude
                    +windOffset.sqrMagnitude+exitOffset.sqrMagnitude))
                throw new System.ArgumentException("Invalid intent");
            Vector3 wind=rest+windOffset, exit=contact+exitOffset;
            if (seconds<=anticipation)
                return Vector3.Lerp(rest,wind,Mathf.SmoothStep(0,1,seconds/anticipation));
            if (seconds>=follow)
                return Vector3.Lerp(exit,recovery,Mathf.SmoothStep(0,1,(seconds-follow)/(duration-follow)));
            Vector3 velocity=(exit-wind)*(1.5f/(follow-anticipation));
            bool before=seconds<impact;
            float span=before?impact-anticipation:follow-impact;
            float t=before?(seconds-anticipation)/span:(seconds-impact)/span;
            float arc=before?t*t*(t-1):t*(1-t)*(1-t);
            return Vector3.Lerp(before?wind:contact,before?contact:exit,Mathf.SmoothStep(0,1,t))
                +velocity*(arc*span);
        }
    }
}
