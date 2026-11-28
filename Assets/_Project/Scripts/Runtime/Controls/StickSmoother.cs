using UnityEngine;

namespace MautKaKuva.Controls
{
    public sealed class StickSmoother
    {
        private const float SnapDistanceSqr = 0.000001f;

        public Vector2 Value { get; private set; }

        public Vector2 Step(Vector2 target, float deltaTime, float attackTime, float releaseTime)
        {
            float time = PickTime(target, attackTime, releaseTime);

            if (time <= 0f || deltaTime <= 0f)
            {
                Value = target;
                return Value;
            }

            float blend = 1f - Mathf.Exp(-deltaTime / time);
            Value = Vector2.Lerp(Value, target, blend);
            SnapWhenClose(target);
            return Value;
        }

        public void Reset()
        {
            Value = Vector2.zero;
        }

        private float PickTime(Vector2 target, float attackTime, float releaseTime)
        {
            if (target.sqrMagnitude > Value.sqrMagnitude)
            {
                return attackTime;
            }

            return releaseTime;
        }

        private void SnapWhenClose(Vector2 target)
        {
            if ((target - Value).sqrMagnitude < SnapDistanceSqr)
            {
                Value = target;
            }
        }
    }
}
