using UnityEngine;

namespace PoseSmith
{
    // Supply final IK results in world metres. One audit per take and support foot.
    [System.Serializable]
    public struct MotionAudit
    {
        public int frames, supportSamples, contacts, invalid;
        public float maxSlip, maxTipError, maxTimingError, peakWristSpeed;
        Vector3 anchor, previous;
        float lastTime;
        bool planted;

        public void Frame(float seconds, Vector3 wrist, Vector3 sole, bool supported)
        {
            if (!float.IsFinite(seconds) || !float.IsFinite(wrist.sqrMagnitude) ||
                !float.IsFinite(sole.sqrMagnitude) || (frames > 0 && seconds <= lastTime))
            {
                invalid++;
                return;
            }
            if (frames > 0)
                peakWristSpeed = Mathf.Max(peakWristSpeed, Vector3.Distance(wrist,previous)/(seconds-lastTime));
            if (supported)
            {
                if (!planted) anchor = sole;
                else
                {
                    supportSamples++;
                    maxSlip = Mathf.Max(maxSlip, Vector3.Distance(anchor,sole));
                }
            }
            previous = wrist;
            lastTime = seconds;
            planted = supported;
            frames++;
        }

        public void Contact(Vector3 tip, Vector3 target, float observed, float scheduled)
        {
            float error = Vector3.Distance(tip,target);
            float timing = Mathf.Abs(observed-scheduled);
            if (!float.IsFinite(error) || !float.IsFinite(timing)) { invalid++; return; }
            maxTipError = Mathf.Max(maxTipError,error);
            maxTimingError = Mathf.Max(maxTimingError,timing);
            contacts++;
        }

        public bool Passes(int expectedContacts, float slip, float miss, float timing) =>
            invalid == 0 && supportSamples > 0 && expectedContacts > 0 && contacts == expectedContacts &&
            maxSlip <= slip && maxTipError <= miss && maxTimingError <= timing;
    }
}
