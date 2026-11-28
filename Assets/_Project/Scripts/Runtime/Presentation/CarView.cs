using MautKaKuva.Simulation;
using MautKaKuva.Data;
using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Presentation
{
    public sealed class CarView : MonoBehaviour
    {
        [SerializeField] private Renderer[] tintRenderers;
        [SerializeField] private GameObject bladeVisual;
        [SerializeField] private GameObject gunVisual;
        [SerializeField] private GameObject boostVisual;
        [SerializeField] private GameObject flameVisual;
        [SerializeField] private GameObject shieldVisual;
        [SerializeField] private float rollPerLateralSpeed = 2.2f;
        [SerializeField] private float maxRoll = 9f;
        [SerializeField] private float pitchFromThrottle = 2.5f;
        [SerializeField] private float tiltSharpness = 12f;
        [SerializeField] private Color frozenColor = new Color(0.4f, 0.9f, 1f);
        [SerializeField] private Color doomedColor = new Color(1f, 0.25f, 0.2f);

        private MaterialPropertyBlock block;
        private CarState state;
        private Color teamColor;
        private Color shownColor;
        private float roll;
        private float pitch;

        private void Awake()
        {
            block = new MaterialPropertyBlock();
        }

        public CarState State => state;

        public void Bind(CarState car, Color color)
        {
            state = car;
            teamColor = color;
            shownColor = Color.clear;
            bladeVisual.SetActive(HasWeapon(car, WeaponKind.Melee));
            gunVisual.SetActive(HasWeapon(car, WeaponKind.Projectile));
            Render(1f);
        }

        public void Render(float alpha)
        {
            Vector2 position = Vector2.Lerp(state.PreviousPosition, state.Position, alpha);
            float heading = Mathf.LerpAngle(state.PreviousHeading, state.Heading, alpha);
            UpdateTilt();
            transform.SetPositionAndRotation(MathUtil.ToWorld(position), Quaternion.Euler(pitch, heading, roll));
            boostVisual.SetActive(state.IsBoosting());
            flameVisual.SetActive(state.IsFiring());
            shieldVisual.SetActive(state.IsShielded());
            ApplyColor(CurrentColor());
        }

        private void UpdateTilt()
        {
            float targetRoll = Mathf.Clamp(CarDynamics.LateralSpeed(state) * rollPerLateralSpeed, -maxRoll, maxRoll);
            float targetPitch = state.CanMove ? -state.Input.Throttle * pitchFromThrottle : 0f;
            roll = MathUtil.ExpApproach(roll, targetRoll, tiltSharpness, Time.deltaTime);
            pitch = MathUtil.ExpApproach(pitch, targetPitch, tiltSharpness, Time.deltaTime);
        }

        private bool HasWeapon(CarState car, WeaponKind kind)
        {
            for (int i = 0; i < car.Weapons.Count; i++)
            {
                if (car.Weapons[i].Data.Kind == kind)
                {
                    return true;
                }
            }

            return false;
        }

        private Color CurrentColor()
        {
            if (state.Phase == CarPhase.Frozen)
            {
                return frozenColor;
            }

            if (state.Phase == CarPhase.Doomed)
            {
                return doomedColor;
            }

            if (state.Invulnerable.IsRunning && Mathf.Repeat(Time.time * 8f, 1f) < 0.5f)
            {
                return Color.white;
            }

            return teamColor;
        }

        private void ApplyColor(Color color)
        {
            if (color == shownColor)
            {
                return;
            }

            shownColor = color;

            for (int i = 0; i < tintRenderers.Length; i++)
            {
                TintUtil.Apply(tintRenderers[i], block, color);
            }
        }
    }
}
