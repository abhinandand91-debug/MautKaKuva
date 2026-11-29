using MautKaKuva.Simulation;
using UnityEngine;

namespace MautKaKuva.Controls
{
    public sealed class PlayerInputSource : ICarInputSource
    {
        private readonly IPlayerControls controls;
        private readonly IControlPreferences preferences;
        private readonly ICameraYaw cameraYaw;
        private readonly bool allowAimAssist;
        private readonly TargetLock targetLock;

        public PlayerInputSource(IPlayerControls controls, IControlPreferences preferences, ICameraYaw cameraYaw, bool allowAimAssist = true, TargetLock targetLock = null)
        {
            this.targetLock = targetLock;
            this.allowAimAssist = allowAimAssist;
            this.controls = controls;
            this.preferences = preferences;
            this.cameraYaw = cameraYaw;
        }

        public CarInput Read(CarState car, MatchContext context, float deltaTime)
        {
            Vector2 drive = Drive(car);
            CarInput input = new CarInput();
            input.Steer = AssistedSteer(car, context, drive.x);
            input.Throttle = drive.y;
            input.Slot0 = controls.Slot0Held;
            input.Slot1 = controls.Slot1Held;
            return input;
        }

        private Vector2 Drive(CarState car)
        {
            Vector2 stick = controls.Move;
            float lateral = CarDynamics.LateralSpeed(car);
            float assist = preferences.AssistStrength;

            if (preferences.Mode == SteeringMode.Direction)
            {
                Vector2 pointed = SteeringAssist.Direction(stick, car.Heading, cameraYaw.Yaw, lateral, assist);
                return WithSpinCatch(car, pointed, assist);
            }

            stick.x *= car.Tuning.StickSensitivity;
            float speed01 = Mathf.Clamp01(Mathf.Abs(car.Speed) / car.Tuning.MaxSpeed);
            return WithSpinCatch(car, SteeringAssist.Tank(stick, lateral, speed01, assist), assist);
        }

        private static Vector2 WithSpinCatch(CarState car, Vector2 drive, float assist)
        {
            float catchSteer = SteeringAssist.SpinCatch(car.YawRate, drive.x, assist);
            return new Vector2(Mathf.Clamp(drive.x + catchSteer, -1f, 1f), drive.y);
        }

        private float AssistedSteer(CarState car, MatchContext context, float steer)
        {
            if (targetLock != null && targetLock.Active && targetLock.TryGetAngle(car, context, out float lockAngle))
            {
                return AimAssist.LockNudge(steer, lockAngle);
            }

            bool firing = controls.Slot0Held || controls.Slot1Held;

            if (!allowAimAssist || !preferences.AimAssist || !firing)
            {
                return steer;
            }

            return AimAssist.Apply(car, context, steer);
        }
    }
}
