using UnityEngine;

namespace PoseSmith
{
    public readonly struct LoadChain
    {
        public readonly float compression, pelvis, ribs, hand;

        // Angles in radians. Absolute phase supports rewind and hit stop.
        public LoadChain(float phase, float lag, float loadOffset)
        {
            if (!float.IsFinite(phase) || !float.IsFinite(lag) || !float.IsFinite(loadOffset)
                || lag < 0 || lag > Mathf.PI*.5f)
                throw new System.ArgumentOutOfRangeException();
            compression = .5f + .5f*Mathf.Cos(2*(phase+loadOffset));
            pelvis = Mathf.Sin(phase);
            ribs = Mathf.Sin(phase-lag*.5f);
            hand = Mathf.Sin(phase-lag);
        }

        // Proximal-to-distal drive. All layers crest at the authored contact.
        public static float Pulse(float phase, float contact, float start, float end)
        {
            if (!float.IsFinite(phase) || !(0 <= start && start < contact && contact < end && end <= 1))
                throw new System.ArgumentOutOfRangeException();
            return phase < contact ? Mathf.SmoothStep(0,1,(phase-start)/(contact-start))
                : Mathf.SmoothStep(1,0,(phase-contact)/(end-contact));
        }
    }
}
