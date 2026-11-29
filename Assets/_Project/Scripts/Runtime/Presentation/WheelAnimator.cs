using UnityEngine;

namespace MautKaKuva.Presentation
{
    public sealed class WheelAnimator : MonoBehaviour
    {
        [SerializeField] private Transform[] spinners;
        [SerializeField] private float[] spinSigns;
        [SerializeField] private Transform[] steerers;
        [SerializeField] private float[] steerBaseYaw;
        [SerializeField] private float wheelRadius = 0.25f;
        [SerializeField] private float maxSteerDegrees = 26f;
        [SerializeField] private float steerSharpness = 14f;

        private float spin;
        private float steer;

        public void Animate(float forwardSpeed, float steerInput, float deltaTime)
        {
            spin += forwardSpeed / wheelRadius * Mathf.Rad2Deg * deltaTime;
            steer = Mathf.Lerp(steer, steerInput, 1f - Mathf.Exp(-steerSharpness * deltaTime));
            ApplySpin();
            ApplySteer();
        }

        private void ApplySpin()
        {
            for (int i = 0; i < spinners.Length; i++)
            {
                spinners[i].localRotation = Quaternion.Euler(spin * spinSigns[i], 0f, 0f);
            }
        }

        private void ApplySteer()
        {
            for (int i = 0; i < steerers.Length; i++)
            {
                steerers[i].localRotation = Quaternion.Euler(0f, steerBaseYaw[i] + steer * maxSteerDegrees, 0f);
            }
        }
    }
}
