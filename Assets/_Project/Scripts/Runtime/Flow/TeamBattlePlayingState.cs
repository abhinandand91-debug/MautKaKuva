using MautKaKuva.Controls;
using MautKaKuva.Presentation;
using MautKaKuva.Simulation;
using UnityEngine;

namespace MautKaKuva.Flow
{
    public sealed class TeamBattlePlayingState : IGameState
    {
        private const float ResultDelaySeconds = 1.6f;
        private const float BotDifficulty = 0.6f;

        private readonly TeamBattleSession session;
        private readonly GameStateMachine machine;
        private readonly TeamBattleStates states;
        private TargetLock targetLock;
        private CombatFeedbackHub combatFeedback;
        private MatchHaptics matchHaptics;
        private CameraImpulses cameraImpulses;
        private int spectateId = -1;
        private bool finished;
        private float finishedTimer;

        public TeamBattlePlayingState(TeamBattleSession session, GameStateMachine machine, TeamBattleStates states)
        {
            this.session = session;
            this.machine = machine;
            this.states = states;
        }

        public void Enter()
        {
            PauseState.MatchActive = true;
            finished = false;
            finishedTimer = 0f;
            spectateId = -1;
            targetLock = new TargetLock();
            session.Presenter.TargetLock = targetLock;
            session.LockButton.gameObject.SetActive(true);
            session.LockButton.Clicked += OnLockClicked;
            ICarInputSource input = new PlayerInputSource(session.Controls, session.ControlPreferences, session.CameraRig, true, targetLock);
            TeamBattleMatchBuilder builder = new TeamBattleMatchBuilder(session.Database);
            MautKaKuva.Vehicles.ResolvedVehicle vehicle = MautKaKuva.Vehicles.VehicleLoadout.ResolveSelected(session.Database.Vehicles, session.Inventory);
            session.Match = builder.Build(input, Random.Range(0, int.MaxValue), BotDifficulty, vehicle);
            MatchContext context = session.Match.Context;
            context.Events.MatchEnded += OnMatchEnded;
            session.Presenter.Begin(context);
            matchHaptics = new MatchHaptics(session.Haptics);
            matchHaptics.Begin(context);
            cameraImpulses = new CameraImpulses(session.CameraRig, session.CameraRig.Feel);
            cameraImpulses.Begin(context);
            combatFeedback = CombatFeedbackHub.Create(context, session.Presenter, session.CameraRig);
            session.CameraRig.SetTarget(session.Presenter.PlayerView.transform);
            session.CameraRig.SetArenaLimit(session.Match.Context.Config.ArenaRadius);
            session.Hud.SetVisible(true);
        }

        public void Exit()
        {
            PauseState.MatchActive = false;
            session.Match.Context.Events.MatchEnded -= OnMatchEnded;
            session.LockButton.Clicked -= OnLockClicked;
            session.LockButton.SetLocked(false);
            session.Presenter.TargetLock = null;
            matchHaptics.End();
            cameraImpulses.End();
            combatFeedback.End();
            session.Presenter.End();
        }

        public void Tick()
        {
            MatchContext context = session.Match.Context;
            session.Hud.Refresh(context);
            targetLock.Validate(context.Player, context);
            targetLock.AutoAcquire(context.Player, context);
            targetLock.Refine(context.Player, context, Time.deltaTime);
            session.LockButton.SetLocked(targetLock.Active);
            combatFeedback.NotifyLock(targetLock.Active);
            session.Minimap.Render(context, session.CameraRig.Yaw);
            UpdateSpectate(context);

            if (!finished)
            {
                return;
            }

            finishedTimer += Time.unscaledDeltaTime;

            if (finishedTimer >= ResultDelaySeconds)
            {
                machine.Change(states.Result);
            }
        }

        public void FixedTick()
        {
            session.Match.Tick(Time.fixedDeltaTime);
        }

        private void UpdateSpectate(MatchContext context)
        {
            if (context.Player != null || finished)
            {
                return;
            }

            CarState current = spectateId >= 0 ? context.FindCar(spectateId) : null;

            if (current != null && current.IsAlive)
            {
                return;
            }

            CarState next = PickSpectateTarget(context);

            if (next == null)
            {
                return;
            }

            spectateId = next.Id;
            CarView view = session.Presenter.ViewOf(next.Id);

            if (view != null)
            {
                session.CameraRig.SetTarget(view.transform);
            }
        }

        private static CarState PickSpectateTarget(MatchContext context)
        {
            CarState any = null;

            for (int i = 0; i < context.Cars.Count; i++)
            {
                CarState car = context.Cars[i];

                if (!car.IsAlive)
                {
                    continue;
                }

                if (car.Team == CarTeam.Player)
                {
                    return car;
                }

                any = car;
            }

            return any;
        }

        private void OnLockClicked()
        {
            targetLock.Cycle(session.Match.Context.Player, session.Match.Context);
        }

        private void OnMatchEnded(MatchResult result)
        {
            finished = true;
        }
    }
}
