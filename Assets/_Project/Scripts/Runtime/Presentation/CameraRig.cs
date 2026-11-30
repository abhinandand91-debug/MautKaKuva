using MautKaKuva.Controls;
using MautKaKuva.Data;
using MautKaKuva.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.Presentation
{
    [DefaultExecutionOrder(200)]
    public sealed class CameraRig : MonoBehaviour, ICameraYaw, ICameraImpact, ICameraBoost
    {
        [SerializeField] private Camera controlledCamera;
        [SerializeField] private CameraProfileData[] profiles;
        [SerializeField] private CameraFeelData feel;
        [SerializeField] private int startProfileIndex = 2;
        [SerializeField] private Text profileLabel;

        private const string LockedProfileName = "Chase Close";
        private const float PlayerScreenBias = 2.2f;
        private const float FirstPersonTurnSharpness = 14f;

        private readonly CameraShake shake = new CameraShake();
        private readonly HitStop hitStop = new HitStop();
        private readonly CameraTracker tracker = new CameraTracker();

        private Transform target;
        private Transform focus;
        private int profileIndex;
        private Vector3 smoothedPosition;
        private Vector3 velocity;
        private Vector3 lookAhead;
        private float speed01;
        private float boostTarget;
        private float boost01;
        private float fovPunch;

        private CameraProfileData Profile => profiles[profileIndex];

        public CameraFeelData Feel => feel;

        public float Yaw => UsesCarFrame ? target.eulerAngles.y : controlledCamera.transform.eulerAngles.y;

        private bool UsesCarFrame => target != null && (Profile.RotatesWithCar || Profile.BallCam || Profile.FirstPerson);

        private void Awake()
        {
            if (feel == null)
            {
                Debug.LogWarning("CameraRig has no CameraFeelData assigned. Using defaults. Run MautKaKuva > Build Everything.", this);
                feel = ScriptableObject.CreateInstance<CameraFeelData>();
            }

            profileIndex = Mathf.Clamp(startProfileIndex, 0, profiles.Length - 1);
            LockToChaseCamera();
            ShowProfileName();
        }

        public bool IsLocked { get; private set; }

        private void LockToChaseCamera()
        {
            for (int i = 0; i < profiles.Length; i++)
            {
                if (profiles[i] != null && profiles[i].DisplayName == LockedProfileName)
                {
                    profileIndex = i;
                    IsLocked = true;
                    return;
                }
            }
        }

        private void OnDisable()
        {
            Time.timeScale = 1f;
        }

        public float BoostAmount => boost01;

        public void SetBoost(float amount)
        {
            boostTarget = Mathf.Clamp01(amount);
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
            if (IsLocked)
            {
                return;
            }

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
            shake.Add(Mathf.Min(trauma, Mathf.Max(0f, feel.MaxTrauma - shake.Trauma)));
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
            tracker.Step(target.position, target.eulerAngles.y, dt, feel.FollowPositionSharpness, feel.FollowYawSharpness, feel.TeleportDistance);
            velocity = tracker.Velocity;
            UpdateSpeedFeel(dt);
            smoothedPosition = Vector3.Lerp(smoothedPosition, DesiredPosition(), Blend(Profile.FollowSharpness, Time.deltaTime));
            shake.Step(dt, feel.TraumaDecayPerSecond);
            fovPunch = MathUtil.ExpApproach(fovPunch, 0f, feel.PunchSharpness, dt);
            ApplyPose();
        }

        private void StepHitStop()
        {
            hitStop.Step(Time.unscaledDeltaTime);
            Time.timeScale = MautKaKuva.Flow.PauseState.IsPaused ? 0f : hitStop.TimeScale;
        }

        private void UpdateSpeedFeel(float dt)
        {
            Vector3 flat = new Vector3(velocity.x, 0f, velocity.z);
            float targetSpeed01 = Mathf.Clamp01(flat.magnitude / feel.SpeedForMaxEffect);
            speed01 = MathUtil.ExpApproach(speed01, targetSpeed01, feel.SpeedSharpness, dt);
            boost01 = MathUtil.ExpApproach(boost01, boostTarget, feel.BoostSharpness, dt);
            Vector3 targetAhead = flat.normalized * feel.LookAheadDistance * targetSpeed01;
            lookAhead = Vector3.Lerp(lookAhead, targetAhead, Blend(feel.LookAheadSharpness, dt));
        }

        private void SnapToTarget()
        {
            if (target == null)
            {
                return;
            }

            tracker.Snap(target.position, target.eulerAngles.y);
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
            float roll = shake.Roll(Time.unscaledTime, feel.ShakeFrequency, feel.ShakeRollDegrees) + BankRoll();
            cam.rotation = look * Quaternion.Euler(0f, 0f, roll);
            cam.position = smoothedPosition + cam.right * offset.x + cam.up * offset.y;
            controlledCamera.fieldOfView = Profile.FieldOfView + feel.FovKick * speed01 + feel.BoostFovKick * boost01 + fovPunch;
        }

        private float BankRoll()
        {
            if (!Profile.RotatesWithCar || Profile.FirstPerson)
            {
                return 0f;
            }

            return Mathf.Clamp(-tracker.YawRate * 0.025f, -1f, 1f) * feel.BankDegrees;
        }

        private Quaternion FirstPersonRotation(Transform cam)
        {
            Quaternion wanted = target.rotation * Quaternion.Euler(Profile.LookHeight, 0f, 0f);
            return Quaternion.Slerp(cam.rotation, wanted, Blend(FirstPersonTurnSharpness, Time.unscaledDeltaTime));
        }

        private const float ArenaCameraMargin = 2.5f;
        private const float ArenaCameraLift = 0.6f;
        private float arenaLimit;

        private bool UsesBallCam => Profile.BallCam && focus != null;

        private Vector3 BallCamDirection()
        {
            Vector3 toBall = focus.position - tracker.Position;
            toBall.y = 0f;

            if (toBall.sqrMagnitude < 0.25f)
            {
                return Vector3.forward;
            }

            return toBall.normalized;
        }

        public void SetArenaLimit(float radius)
        {
            arenaLimit = radius;
        }

        private Vector3 DesiredPosition()
        {
            Vector3 wanted = UnclampedDesiredPosition();
            return Profile.FirstPerson ? wanted : InsideArena(wanted);
        }

        private Vector3 InsideArena(Vector3 point)
        {
            if (arenaLimit <= 0f)
            {
                return point;
            }

            float allowed = arenaLimit - ArenaCameraMargin;
            Vector2 flat = new Vector2(point.x, point.z);
            float excess = flat.magnitude - allowed;

            if (excess <= 0f)
            {
                return point;
            }

            flat = flat.normalized * allowed;
            return new Vector3(flat.x, point.y + excess * ArenaCameraLift, flat.y);
        }

        private Vector3 UnclampedDesiredPosition()
        {
            Vector3 offset = Profile.Offset * (1f + feel.PullBack * speed01 + feel.BoostPullBack * boost01);

            if (UsesBallCam)
            {
                Vector3 back = -BallCamDirection() * Mathf.Abs(offset.z);
                return tracker.Position + back + Vector3.up * offset.y;
            }

            if (Profile.FirstPerson)
            {
                return target.TransformPoint(Profile.Offset);
            }

            if (Profile.RotatesWithCar)
            {
                return tracker.Position + Quaternion.Euler(0f, tracker.Yaw, 0f) * offset;
            }

            return tracker.Position + offset;
        }

        private Quaternion LookRotation(Vector3 from)
        {
            Vector3 lookPoint = tracker.Position + Vector3.up * Profile.LookHeight + lookAhead;

            if (UsesBallCam)
            {
                lookPoint = Vector3.Lerp(tracker.Position, focus.position, 0.6f) + Vector3.up * Profile.LookHeight;
                return Quaternion.LookRotation(lookPoint - from, Vector3.up);
            }

            Vector3 up = Profile.RotatesWithCar ? Vector3.up : Vector3.forward;
            Vector3 flat = tracker.Position - from;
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
