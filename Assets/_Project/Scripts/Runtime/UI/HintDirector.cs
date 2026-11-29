using MautKaKuva.Simulation;

namespace MautKaKuva.UI
{
    public sealed class HintDirector
    {
        public const string FrozenId = "frozen";
        public const string TowId = "tow";
        public const string EscapedId = "escaped";

        private const float HintSeconds = 4f;

        private readonly IHintDisplay display;
        private readonly IHintMemory memory;
        private MatchContext context;

        public HintDirector(IHintDisplay display, IHintMemory memory)
        {
            this.display = display;
            this.memory = memory;
        }

        public void Begin(MatchContext matchContext)
        {
            context = matchContext;
            context.Events.CarFrozen += OnCarFrozen;
            context.Events.TowStarted += OnTowStarted;
            context.Events.CarEscaped += OnCarEscaped;
        }

        public void End()
        {
            context.Events.CarFrozen -= OnCarFrozen;
            context.Events.TowStarted -= OnTowStarted;
            context.Events.CarEscaped -= OnCarEscaped;
            display.Hide();
        }

        private void OnCarFrozen(CarState car)
        {
            if (car.Team == CarTeam.Enemy)
            {
                ShowOnce(FrozenId, "FROZEN! RAM TO HOOK");
            }
        }

        private void OnTowStarted(CarState tower, CarState towed)
        {
            if (tower.Id == context.PlayerCarId)
            {
                ShowOnce(TowId, "TOW IT TO A PAD");
            }
        }

        private void OnCarEscaped(CarState car)
        {
            if (car.Team == CarTeam.Enemy)
            {
                ShowOnce(EscapedId, "IT WOKE UP! HIT IT AGAIN");
            }
        }

        private void ShowOnce(string id, string text)
        {
            if (memory.HasSeen(id))
            {
                return;
            }

            memory.MarkSeen(id);
            display.Show(text, HintSeconds);
        }
    }
}
