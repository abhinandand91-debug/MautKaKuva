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
        private readonly StuckRecovery stuckRecovery = new StuckRecovery();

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
            Vector2 drive = RecoverIfStuck(car, context, Drive(car), deltaTime);
            CarInput input = new CarInput();
            input.Steer = AssistedSteer(car, context, drive.x);
            input.Throttle = drive.y;
            input.Slot0 = controls.Slot0Held;
            input.Slot1 = controls.Slot1Held;
            input.HasAim = targetLock != null && targetLock.Active;
            input.AimTargetId = input.HasAim ? targetLock.TargetId : -1;
            return input;
        }

        private Vector2 RecoverIfStuck(CarState car, MatchContext context, Vector2 drive, float deltaTime)
        {
            if (context.InputGated || !car.CanMove)
            {
                stuckRecovery.Reset();
                return drive;
            }

            return stuckRecovery.Apply(drive, car.Position, deltaTime);
        }

        private Vector2 Drive(CarState car)
        {
            Vector2 stick = controls.Move;
            float lateral = CarDynamics.LateralSpeed(car);
            float assist = preferences.AssistStrength;

            if (preferences.Mode == SteeringMode.Direction)
            {
                Vector2 pointed = SteeringAssist.Direction(stick, car.Heading, cameraYaw.Yaw, lateral, assist, car.YawRate, car.Speed);
                return WithSpinCatch(car, pointed, assist);
            }

            stick = StickShaper.ToSquare(stick);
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
            bool firing = controls.Slot0Held || controls.Slot1Held;

            if (firing && allowAimAssist && preferences.AimAssist && targetLock != null && targetLock.Active && targetLock.TryGetAngle(car, context, out float lockAngle))
            {
                return AimAssist.LockNudge(steer, lockAngle);
            }

            if (!allowAimAssist || !preferences.AimAssist || !firing)
            {
                return steer;
            }

            return AimAssist.Apply(car, context, steer);
        }
    }
}
