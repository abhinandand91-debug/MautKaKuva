using MautKaKuva.Controls;
using MautKaKuva.Data;
using MautKaKuva.Presentation;
using MautKaKuva.Simulation;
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
        private bool matchFinished;

        public PlayingState(GameSession session, GameStateMachine machine, GameStates states)
        {
            this.session = session;
            this.machine = machine;
            this.states = states;
        }

        public void Enter()
        {
            matchFinished = false;
            LevelData level = session.Database.Levels.GetLevel(session.SelectedLevel);
            ICarInputSource playerInput = new PlayerInputSource(session.Controls);
            session.Match = session.MatchBuilder.Build(level, session.Loadout, playerInput, Random.Range(0, int.MaxValue));
            session.Match.Context.Events.MatchEnded += OnMatchEnded;
            session.Presenter.Begin(session.Match.Context);
            matchHaptics = new MatchHaptics(session.Haptics);
            matchHaptics.Begin(session.Match.Context);
            cameraImpulses = new CameraImpulses(session.CameraRig, session.CameraRig.Feel);
            cameraImpulses.Begin(session.Match.Context);
            session.CameraRig.SetTarget(session.Presenter.PlayerView.transform);
            ShowHud(level);
        }

        public void Exit()
        {
            session.Match.Context.Events.MatchEnded -= OnMatchEnded;
            matchHaptics.End();
            cameraImpulses.End();
            session.Presenter.End();
        }

        public void Tick()
        {
            session.Hud.Refresh(session.Match.Context);

            if (matchFinished)
            {
                machine.Change(states.Result);
            }
        }

        public void FixedTick()
        {
            session.Match.Tick(Time.fixedDeltaTime);
        }

        private void ShowHud(LevelData level)
        {
            session.HudStatic.Setup(level, session.Loadout);
            session.HudStatic.SetVisible(true);
            session.Hud.SetVisible(true);
        }

        private void OnMatchEnded(MatchResult result)
        {
            matchFinished = true;
        }
    }
}
