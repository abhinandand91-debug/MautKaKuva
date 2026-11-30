using MautKaKuva.Controls;
using UnityEngine;

namespace MautKaKuva.Presentation
{
    public sealed class TurretMount : MonoBehaviour
    {
        [SerializeField] private Transform pivot;
        [SerializeField] private Transform muzzle;
        [SerializeField] private float maxRotationSpeed = 420f;
        [SerializeField] private float smoothingTime = 0.08f;
        [SerializeField] private Vector3 localYawAxis = Vector3.up;
        [SerializeField] private Vector3 localAimForward = Vector3.forward;
        [SerializeField] private float maxRotationAngle = 55f;
        [SerializeField] private float minElevation;
        [SerializeField] private float maxElevation;

        [SerializeField] private float recoilDistance = 0.18f;
        [SerializeField] private float recoilRecovery = 14f;
        private Vector3 idlePosition;
        private float recoil;
        private Quaternion idleRotation;
        private bool idleCaptured;
        private float yaw;
        private float elevation;

        public Transform Pivot => pivot != null ? pivot : transform;

        public Transform Muzzle => muzzle;

        public float Yaw => yaw;

        public float Elevation => elevation;

        public float MaxRotationSpeed => maxRotationSpeed;

        public Vector3 AimDirection => Pivot.TransformDirection(localAimForward).normalized;

        public void Configure(Transform pivotTransform, Transform muzzleTransform, float speed, float smoothing, float maxAngle)
        {
            pivot = pivotTransform;
            muzzle = muzzleTransform;
            maxRotationSpeed = speed;
            smoothingTime = smoothing;
            maxRotationAngle = maxAngle;
            idleCaptured = false;
        }

        public void Step(float goalYaw, float deltaTime)
        {
            Step(goalYaw, 0f, deltaTime);
        }

        public void Step(float goalYaw, float goalElevation, float deltaTime)
        {
            CaptureIdle();
            float clampedYaw = TurretAimMath.ClampYaw(goalYaw, maxRotationAngle);
            float clampedElevation = Mathf.Clamp(goalElevation, minElevation, Mathf.Max(minElevation, maxElevation));
            yaw = TurretAimMath.StepYaw(yaw, clampedYaw, maxRotationSpeed, smoothingTime, deltaTime);
            elevation = TurretAimMath.StepYaw(elevation, clampedElevation, maxRotationSpeed, smoothingTime, deltaTime);
            Apply();
        }

        public float Recoil => recoil;

        public void Kick()
        {
            recoil = 1f;
        }

        public void SetYaw(float simulatedYaw)
        {
            CaptureIdle();
            yaw = Mathf.DeltaAngle(0f, simulatedYaw);
            recoil = Mathf.MoveTowards(recoil, 0f, recoilRecovery * Time.deltaTime);
            Apply();
        }

        public void ResetToIdle()
        {
            CaptureIdle();
            yaw = 0f;
            elevation = 0f;
            Apply();
        }

        private void CaptureIdle()
        {
            if (idleCaptured)
            {
                return;
            }

            idleRotation = Pivot.localRotation;
            idlePosition = Pivot.localPosition;
            idleCaptured = true;
        }

        private void Apply()
        {
            Quaternion aimed = Quaternion.AngleAxis(yaw, localYawAxis) * Quaternion.AngleAxis(-elevation, Vector3.right);
            Pivot.localRotation = idleRotation * aimed;
            Pivot.localPosition = idlePosition - (Pivot.localRotation * localAimForward) * (recoilDistance * recoil);
        }
    }
}
