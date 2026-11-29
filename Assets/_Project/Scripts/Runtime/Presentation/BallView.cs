using MautKaKuva.Simulation;
using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Presentation
{
    public sealed class BallView : MonoBehaviour
    {
        private const float TeleportDistance = 5f;

        [SerializeField] private Transform body;
        [SerializeField] private TrailRenderer trail;
        [SerializeField] private float trailSpeed = 12f;

        private BallState state;
        private Quaternion roll = Quaternion.identity;
        private Vector3 lastWorld;

        public void Bind(BallState ball)
        {
            state = ball;
            lastWorld = WorldAt(1f);
            transform.position = lastWorld;
            trail.Clear();
        }

        public void Render(float alpha)
        {
            Vector3 world = WorldAt(alpha);
            Vector3 delta = world - lastWorld;

            if (delta.magnitude > TeleportDistance)
            {
                trail.Clear();
            }
            else
            {
                Roll(delta);
            }

            lastWorld = world;
            transform.position = world;
            body.rotation = roll;
            trail.emitting = state.Velocity.magnitude > trailSpeed;
        }

        private Vector3 WorldAt(float alpha)
        {
            Vector2 flat = Vector2.Lerp(state.PreviousPosition, state.Position, alpha);
            return MathUtil.ToWorld(flat) + Vector3.up * state.Radius;
        }

        private void Roll(Vector3 delta)
        {
            if (delta.sqrMagnitude < 0.00001f)
            {
                return;
            }

            Vector3 axis = Vector3.Cross(Vector3.up, delta.normalized);
            float degrees = delta.magnitude / state.Radius * Mathf.Rad2Deg;
            roll = Quaternion.AngleAxis(degrees, axis) * roll;
        }
    }
}
