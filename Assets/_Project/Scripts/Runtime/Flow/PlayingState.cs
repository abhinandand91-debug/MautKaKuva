using MautKaKuva.Controls;
using MautKaKuva.Data;
using MautKaKuva.Presentation;
using MautKaKuva.Simulation;
using MautKaKuva.UI;
using UnityEngine;

namespace MautKaKuva.Flow
{
    public sealed class PlayingState : IGameState
    {
        private readonly GameSession session;
        private readonly GameStateMachine machine;
        private readonly GameStates states;
        private MatchHaptics matchHaptics;
        private CameraImpulses cameraImpulses;
        private HintDirector hintDirector;
        private CombatFeedbackHub combatFeedback;
        private TargetLock targetLock;
        private bool matchFinished;

        public PlayingState(GameSession session, GameStateMachine machine, GameStates states)
        {
            this.session = session;
            this.machine = machine;
            this.states = states;
        }

        public void Enter()
        {
            PauseState.MatchActive = true;
            matchFinished = false;
            session.MatchSeconds = 0f;
            LevelData level = session.Database.Levels.GetLevel(session.SelectedLevel);
            targetLock = new TargetLock();
            session.Presenter.TargetLock = targetLock;
            session.LockButton.Clicked += OnLockClicked;
            ICarInputSource playerInput = new PlayerInputSource(session.Controls, session.Preferences, session.CameraRig, true, targetLock);
            MautKaKuva.Vehicles.ResolvedVehicle vehicle = MautKaKuva.Vehicles.VehicleLoadout.ResolveSelected(session.Database.Vehicles, session.Inventory);
            session.Match = session.MatchBuilder.Build(level, session.Loadout, playerInput, Random.Range(0, int.MaxValue), vehicle);
            session.Match.Context.Events.MatchEnded += OnMatchEnded;
            session.Presenter.Begin(session.Match.Context);
            matchHaptics = new MatchHaptics(session.Haptics);
            matchHaptics.Begin(session.Match.Context);
            cameraImpulses = new CameraImpulses(session.CameraRig, session.CameraRig.Feel);
            cameraImpulses.Begin(session.Match.Context);
            hintDirector = new HintDirector(session.HintView, session.HintMemory);
            hintDirector.Begin(session.Match.Context);
            combatFeedback = CombatFeedbackHub.Create(session.Match.Context, session.Presenter, session.CameraRig);
            session.CameraRig.SetTarget(session.Presenter.PlayerView.transform);
            session.CameraRig.SetArenaLimit(session.Match.Context.Config.ArenaRadius);
            ShowHud(level);
        }

        public void Exit()
        {
            PauseState.MatchActive = false;
            session.Match.Context.Events.MatchEnded -= OnMatchEnded;
            session.LockButton.Clicked -= OnLockClicked;
            session.Presenter.TargetLock = null;
            session.LockButton.SetLocked(false);
            matchHaptics.End();
            cameraImpulses.End();
            hintDirector.End();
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

            if (matchFinished)
            {
                machine.Change(states.Result);
            }
        }

        public void FixedTick()
        {
            session.MatchSeconds += Time.fixedDeltaTime;
            session.Match.Tick(Time.fixedDeltaTime);
        }

        private void ShowHud(LevelData level)
        {
            session.HudStatic.Setup(level, session.Loadout);
            session.HudStatic.SetVisible(true);
            session.Hud.SetVisible(true);
        }

        private void OnLockClicked()
        {
            targetLock.Cycle(session.Match.Context.Player, session.Match.Context);
        }

        private void OnMatchEnded(MatchResult result)
        {
            matchFinished = true;
        }
    }
}
