using MautKaKuva.Controls;
using MautKaKuva.Data;
using MautKaKuva.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.Presentation
{
    public sealed class CameraRig : MonoBehaviour, ICameraYaw
    {
        [SerializeField] private Camera controlledCamera;
        [SerializeField] private CameraProfileData[] profiles;
        [SerializeField] private CameraFeelData feel;
        [SerializeField] private int startProfileIndex = 2;
        [SerializeField] private Text profileLabel;

        private const float PlayerScreenBias = 2.2f;
        private const float FirstPersonTurnSharpness = 14f;

        private readonly CameraShake shake = new CameraShake();
        private readonly HitStop hitStop = new HitStop();

        private Transform target;
        private Transform focus;
        private int profileIndex;
        private Vector3 smoothedPosition;
        private Vector3 lastTargetPosition;
        private Vector3 velocity;
        private Vector3 lookAhead;
        private float speed01;
        private float fovPunch;

        private CameraProfileData Profile => profiles[profileIndex];

        public CameraFeelData Feel => feel;

        public float Yaw => controlledCamera.transform.eulerAngles.y;

        private void Awake()
        {
            if (feel == null)
            {
                Debug.LogWarning("CameraRig has no CameraFeelData assigned. Using defaults. Run MautKaKuva > Build Everything.", this);
                feel = ScriptableObject.CreateInstance<CameraFeelData>();
            }

            profileIndex = Mathf.Clamp(startProfileIndex, 0, profiles.Length - 1);
            ShowProfileName();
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

        public void SetFocus(Transform newFocus)
        {
            focus = newFocus;
        }

        public void CycleProfile()
        {
            profileIndex = (profileIndex + 1) % profiles.Length;
            ShowProfileName();
            SnapToTarget();
        }

        private void ShowProfileName()
        {
            if (profileLabel != null)
            {
                string profileName = Profile.DisplayName;
                profileLabel.text = string.IsNullOrEmpty(profileName) ? "CAMERA" : profileName.ToUpperInvariant();
            }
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
            Quaternion look = Profile.FirstPerson ? FirstPersonRotation(cam) : LookRotation(smoothedPosition);
            Vector2 offset = shake.Offset(Time.unscaledTime, feel.ShakeFrequency, feel.ShakeOffset);
            float roll = shake.Roll(Time.unscaledTime, feel.ShakeFrequency, feel.ShakeRollDegrees);
            cam.rotation = look * Quaternion.Euler(0f, 0f, roll);
            cam.position = smoothedPosition + cam.right * offset.x + cam.up * offset.y;
            controlledCamera.fieldOfView = Profile.FieldOfView + feel.FovKick * speed01 + fovPunch;
        }

        private Quaternion FirstPersonRotation(Transform cam)
        {
            Quaternion wanted = target.rotation * Quaternion.Euler(Profile.LookHeight, 0f, 0f);
            return Quaternion.Slerp(cam.rotation, wanted, Blend(FirstPersonTurnSharpness, Time.unscaledDeltaTime));
        }

        private bool UsesBallCam => Profile.BallCam && focus != null;

        private Vector3 BallCamDirection()
        {
            Vector3 toBall = focus.position - target.position;
            toBall.y = 0f;

            if (toBall.sqrMagnitude < 0.25f)
            {
                return Vector3.forward;
            }

            return toBall.normalized;
        }

        private Vector3 DesiredPosition()
        {
            Vector3 offset = Profile.Offset * (1f + feel.PullBack * speed01);

            if (UsesBallCam)
            {
                Vector3 back = -BallCamDirection() * Mathf.Abs(offset.z);
                return target.position + back + Vector3.up * offset.y;
            }

            if (Profile.FirstPerson)
            {
                return target.TransformPoint(Profile.Offset);
            }

            if (Profile.RotatesWithCar)
            {
                return target.position + Quaternion.Euler(0f, target.eulerAngles.y, 0f) * offset;
            }

            return target.position + offset;
        }

        private Quaternion LookRotation(Vector3 from)
        {
            Vector3 lookPoint = target.position + Vector3.up * Profile.LookHeight + lookAhead;

            if (UsesBallCam)
            {
                lookPoint = Vector3.Lerp(target.position, focus.position, 0.6f) + Vector3.up * Profile.LookHeight;
                return Quaternion.LookRotation(lookPoint - from, Vector3.up);
            }

            Vector3 up = Profile.RotatesWithCar ? Vector3.up : Vector3.forward;
            Vector3 flat = target.position - from;
            flat.y = 0f;

            if (!UsesBallCam && flat.sqrMagnitude > 0.01f)
            {
                lookPoint += flat.normalized * PlayerScreenBias;
            }

            return Quaternion.LookRotation(lookPoint - from, up);
        }

        private static float Blend(float sharpness, float deltaTime)
        {
            return 1f - Mathf.Exp(-sharpness * deltaTime);
        }
    }
}
