using UnityEngine;

namespace PoseSmith
{
    // Closest shared reach point for two ball-shaped workspaces.
    public static class SharedContact
    {
        public static bool Plan(Vector3 a, float ra, Vector3 b, float rb,
            Vector3 preferred, out Vector3 result)
        {
            result=default;
            if (!(ra>0 && rb>0) || !float.IsFinite(ra+rb+a.sqrMagnitude+b.sqrMagnitude+preferred.sqrMagnitude))
                return false;
            var axis=b-a;
            float d=axis.magnitude;
            if (d>ra+rb) return false;
            var first=a+Vector3.ClampMagnitude(preferred-a,ra);
            if(Vector3.Distance(first,b)<=rb){result=first;return true;}
            var second=b+Vector3.ClampMagnitude(preferred-b,rb);
            if(Vector3.Distance(second,a)<=ra){result=second;return true;}
            if(d<1e-7f) return false;
            axis/=d;
            float along=(d*d+ra*ra-rb*rb)/(2*d);
            var center=a+along*axis;
            float radius=Mathf.Sqrt(Mathf.Max(0,ra*ra-along*along));
            var radial=Vector3.ProjectOnPlane(preferred-center,axis);
            result=center+Vector3.ClampMagnitude(radial,radius);
            return Vector3.Distance(result,a)<=ra+1e-5f && Vector3.Distance(result,b)<=rb+1e-5f;
        }
    }
}
