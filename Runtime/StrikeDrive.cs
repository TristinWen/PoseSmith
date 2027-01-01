using UnityEngine;

namespace PoseSmith
{
    // Sample in simulation phase, including hit stops. All foot points are world-space.
    public struct StrikeDrive
    {
        public Vector3 lead, rear;
        public float load, drive, weight;

        // Local additive channels for a +X forward, Y up rig. Mirror yaw for
        // opposite cuts. Supply the measured contact correction in degrees.
        public void Power(bool reverse, float wristYaw, out Vector3 shift,
            out Quaternion pelvis, out Quaternion torso, out Quaternion wrist)
        {
            float sign = reverse ? -1 : 1;
            shift = new Vector3(.03f*drive-.05f*load, -.043f*load, -.034f*drive);
            pelvis = Quaternion.Euler(0, sign*(16*load-19*drive-13*followThrough), 0);
            torso = Quaternion.Euler(0, sign*(9*load-5*drive), 3*load);
            wrist = Quaternion.Euler(0, wristYaw*drive, 0);
        }

        public float followThrough;

        public static StrikeDrive Sample(float phase, float contact, Vector3 leadStart,
            Vector3 rearStart, Vector3 leadPlant, Vector3 rearPlant, float lift)
        {
            if (!(contact > 0 && contact < 1) || !float.IsFinite(phase)
                || !float.IsFinite(lift) || lift < 0)
                throw new System.ArgumentOutOfRangeException();
            float wind = Mathf.Clamp01(phase/contact);
            float follow = Mathf.Clamp01((phase-contact)/(1-contact));
            float leadTime = Mathf.Clamp01(wind/.70f);
            float rearTime = Mathf.Clamp01((wind + follow - .71f)/.34f);
            return new StrikeDrive {
                followThrough = Mathf.Sin(Mathf.PI*follow),
                lead = Step(leadStart, leadPlant, leadTime, lift),
                rear = Step(rearStart, rearPlant, rearTime, lift*.45f),
                load = Mathf.SmoothStep(0,1,wind/.48f)
                    * (1-Mathf.SmoothStep(0,1,(wind-.48f)/.52f)),
                drive = Mathf.SmoothStep(0,1,(wind-.37f)/.63f)
                    * (1-Mathf.SmoothStep(0,1,follow)),
                weight = Mathf.SmoothStep(0,1,wind/.65f)
                    * (1-Mathf.SmoothStep(0,1,(follow-.32f)/.68f))
            };
        }

        static Vector3 Step(Vector3 from, Vector3 to, float t, float height)
        {
            float arc = 4*t*(1-t);
            float scale = Mathf.Clamp01(Vector3.Distance(from,to)/.2f);
            return Vector3.Lerp(from,to,Mathf.SmoothStep(0,1,t))
                + Vector3.up*(height*scale*arc*arc);
        }
    }
}
