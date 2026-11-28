using MautKaKuva.Data;
using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Presentation
{
    public sealed class CameraRig : MonoBehaviour
    {
        [SerializeField] private Camera controlledCamera;
        [SerializeField] private CameraProfileData[] profiles;
        [SerializeField] private CameraFeelData feel;
        [SerializeField] private int startProfileIndex = 2;

        private readonly CameraShake shake = new CameraShake();
        private readonly HitStop hitStop = new HitStop();

        private Transform target;
        private int profileIndex;
        private Vector3 smoothedPosition;
        private Vector3 lastTargetPosition;
        private Vector3 velocity;
        private Vector3 lookAhead;
        private float speed01;
        private float fovPunch;

        private CameraProfileData Profile => profiles[profileIndex];

        public CameraFeelData Feel => feel;

        private void Awake()
        {
            profileIndex = Mathf.Clamp(startProfileIndex, 0, profiles.Length - 1);
        }

        private void OnDisable()
        {
            Time.timeScale = 1f;
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
            SnapToTarget();
        }

        public void CycleProfile()
        {
            profileIndex = (profileIndex + 1) % profiles.Length;
            SnapToTarget();
        }

        public void Impact(float trauma, float fovPunchAmount)
        {
            shake.Add(trauma);
            fovPunch = Mathf.Max(fovPunch, fovPunchAmount);
        }

        public void HitStop(float seconds)
        {
            hitStop.Trigger(seconds, feel.HitStopTimeScale);
        }

        public void CancelHitStop()
        {
            hitStop.Cancel();
            Time.timeScale = 1f;
        }

        private void LateUpdate()
        {
            StepHitStop();

            if (target == null)
            {
                return;
            }

            float dt = Time.unscaledDeltaTime;
            UpdateVelocity();
            UpdateSpeedFeel(dt);
            smoothedPosition = Vector3.Lerp(smoothedPosition, DesiredPosition(), Blend(Profile.FollowSharpness, Time.deltaTime));
            shake.Step(dt, feel.TraumaDecayPerSecond);
            fovPunch = MathUtil.ExpApproach(fovPunch, 0f, feel.PunchSharpness, dt);
            ApplyPose();
        }

        private void StepHitStop()
        {
            hitStop.Step(Time.unscaledDeltaTime);
            Time.timeScale = hitStop.TimeScale;
        }

        private void UpdateVelocity()
        {
            if (Time.timeScale < 0.5f || Time.deltaTime <= 0f)
            {
                return;
            }

            velocity = (target.position - lastTargetPosition) / Time.deltaTime;
            lastTargetPosition = target.position;
        }

        private void UpdateSpeedFeel(float dt)
        {
            Vector3 flat = new Vector3(velocity.x, 0f, velocity.z);
            float targetSpeed01 = Mathf.Clamp01(flat.magnitude / feel.SpeedForMaxEffect);
            speed01 = MathUtil.ExpApproach(speed01, targetSpeed01, feel.SpeedSharpness, dt);
            Vector3 targetAhead = flat.normalized * feel.LookAheadDistance * targetSpeed01;
            lookAhead = Vector3.Lerp(lookAhead, targetAhead, Blend(feel.LookAheadSharpness, dt));
        }

        private void SnapToTarget()
        {
            if (target == null)
            {
                return;
            }

            lastTargetPosition = target.position;
            velocity = Vector3.zero;
            lookAhead = Vector3.zero;
            speed01 = 0f;
            smoothedPosition = DesiredPosition();
            ApplyPose();
        }

        private void ApplyPose()
        {
            Transform cam = controlledCamera.transform;
            Quaternion look = LookRotation(smoothedPosition);
            Vector2 offset = shake.Offset(Time.unscaledTime, feel.ShakeFrequency, feel.ShakeOffset);
            float roll = shake.Roll(Time.unscaledTime, feel.ShakeFrequency, feel.ShakeRollDegrees);
            cam.rotation = look * Quaternion.Euler(0f, 0f, roll);
            cam.position = smoothedPosition + cam.right * offset.x + cam.up * offset.y;
            controlledCamera.fieldOfView = Profile.FieldOfView + feel.FovKick * speed01 + fovPunch;
        }

        private Vector3 DesiredPosition()
        {
            Vector3 offset = Profile.Offset * (1f + feel.PullBack * speed01);

            if (Profile.RotatesWithCar)
            {
                return target.position + Quaternion.Euler(0f, target.eulerAngles.y, 0f) * offset;
            }

            return target.position + offset;
        }

        private Quaternion LookRotation(Vector3 from)
        {
            Vector3 lookPoint = target.position + Vector3.up * Profile.LookHeight + lookAhead;
            Vector3 up = Profile.RotatesWithCar ? Vector3.up : Vector3.forward;
            return Quaternion.LookRotation(lookPoint - from, up);
        }

        private static float Blend(float sharpness, float deltaTime)
        {
            return 1f - Mathf.Exp(-sharpness * deltaTime);
        }
    }
}
