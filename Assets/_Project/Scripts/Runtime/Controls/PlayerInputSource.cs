using MautKaKuva.Simulation;

namespace MautKaKuva.Controls
{
    public sealed class PlayerInputSource : ICarInputSource
    {
        private readonly IPlayerControls controls;

        public PlayerInputSource(IPlayerControls controls)
        {
            this.controls = controls;
        }

        public CarInput Read(CarState car, MatchContext context, float deltaTime)
        {
            CarInput input = new CarInput();
            input.Steer = controls.Move.x;
            input.Throttle = controls.Move.y;
            input.Slot0 = controls.Slot0Held;
            input.Slot1 = controls.Slot1Held;
            return input;
        }
    }
}
