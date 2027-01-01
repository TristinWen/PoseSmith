using UnityEngine;

namespace PoseSmith
{
    // Weighted point masses. Inertia is the scalar second moment about the centroid.
    public struct Balance
    {
        public float Mass { get; private set; }
        public Vector3 Center { get; private set; }
        public float Inertia { get; private set; }

        public void Add(Vector3 point, float mass)
        {
            if (!(mass>0) || !float.IsFinite(Mass+mass) || !float.IsFinite(point.sqrMagnitude))
                throw new System.ArgumentOutOfRangeException();
            var d=point-Center;
            float fraction=mass/(Mass+mass);
            Inertia+=Mass*fraction*d.sqrMagnitude;
            Center+=fraction*d;
            Mass+=mass;
        }

        // Linear inverted pendulum approximation on level ground.
        public Vector3 Capture(Vector3 velocity, float height, float gravity=9.81f)
        {
            if (Mass<=0 || !(height>0 && gravity>0) || !float.IsFinite(height+gravity)
                || !float.IsFinite(velocity.sqrMagnitude)) throw new System.ArgumentOutOfRangeException();
            return Center+new Vector3(velocity.x,0,velocity.z)*Mathf.Sqrt(height/gravity);
        }

        public static float Outside(Vector3 point, Vector3 a, Vector3 b, float radius)
        {
            if (!(radius>=0) || !float.IsFinite(radius)) throw new System.ArgumentOutOfRangeException();
            Vector3 v=b-a, d=point-a;
            v.y=d.y=0;
            float t=Mathf.Clamp01(Vector3.Dot(d,v)/Mathf.Max(1e-10f,v.sqrMagnitude));
            return Mathf.Max(0,(d-v*t).magnitude-radius);
        }
    }
}
