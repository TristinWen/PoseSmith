namespace PoseSmith
{
    /// Schedule optional presentation only. Always advance gameplay separately.
    public struct MotionBudget
    {
        public float near, far, milliseconds;

        public bool Due(int tick, int actor, float distance, float spent, bool critical)
        {
            if (critical) return true;
            if (!(near >= 0 && far > near && milliseconds > 0 && distance >= 0 &&
                  spent >= 0 && float.IsFinite(far + milliseconds + distance + spent)))
                throw new System.ArgumentOutOfRangeException();
            int stride = distance < near ? 1 : distance < far ? 2 : 4;
            return spent < milliseconds && (unchecked(tick + actor) & (stride - 1)) == 0;
        }
    }
}
