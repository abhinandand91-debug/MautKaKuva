using MautKaKuva.Data;
using UnityEngine;

namespace MautKaKuva.Presentation
{
    public sealed class CameraRig : MonoBehaviour
    {
        [SerializeField] private Camera controlledCamera;
        [SerializeField] private CameraProfileData[] profiles;
        [SerializeField] private int startProfileIndex = 2;

        private Transform target;
        private int profileIndex;

        private CameraProfileData Profile => profiles[profileIndex];

        private void Awake()
        {
            profileIndex = Mathf.Clamp(startProfileIndex, 0, profiles.Length - 1);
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

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            float blend = 1f - Mathf.Exp(-Profile.FollowSharpness * Time.deltaTime);
            Vector3 desired = DesiredPosition();
            controlledCamera.transform.position = Vector3.Lerp(controlledCamera.transform.position, desired, blend);
            LookAtTarget();
        }

        private void SnapToTarget()
        {
            if (target == null)
            {
                return;
            }

            controlledCamera.fieldOfView = Profile.FieldOfView;
            controlledCamera.transform.position = DesiredPosition();
            LookAtTarget();
        }

        private Vector3 DesiredPosition()
        {
            if (Profile.RotatesWithCar)
            {
                return target.position + Quaternion.Euler(0f, target.eulerAngles.y, 0f) * Profile.Offset;
            }

            return target.position + Profile.Offset;
        }

        private void LookAtTarget()
        {
            Vector3 lookPoint = target.position + Vector3.up * Profile.LookHeight;
            Vector3 direction = lookPoint - controlledCamera.transform.position;
            Vector3 up = Profile.RotatesWithCar ? Vector3.up : Vector3.forward;
            controlledCamera.transform.rotation = Quaternion.LookRotation(direction, up);
        }
    }
}
