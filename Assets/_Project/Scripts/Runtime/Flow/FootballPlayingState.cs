using MautKaKuva.Controls;
using MautKaKuva.Presentation;
using MautKaKuva.Simulation;
using UnityEngine;

namespace MautKaKuva.Flow
{
    public sealed class FootballPlayingState : IGameState
    {
        private const float ResultDelaySeconds = 0.8f;

        private readonly FootballSession session;
        private readonly GameStateMachine machine;
        private readonly FootballStates states;
        private FootballFeedback feedback;
        private bool finished;
        private float finishedTimer;

        public FootballPlayingState(FootballSession session, GameStateMachine machine, FootballStates states)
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
            ICarInputSource input = new PlayerInputSource(session.Controls, session.ControlPreferences, session.CameraRig, false);
            FootballMatchBuilder builder = new FootballMatchBuilder(session.Database);
            session.Match = builder.Build(session.Preferences.ToOptions(), input, Random.Range(0, int.MaxValue));
            MatchContext context = session.Match.Context;
            context.Events.MatchEnded += OnMatchEnded;
            session.Presenter.Begin(context);
            session.BallPresenter.Begin(context);
            session.CameraRig.SetTarget(session.Presenter.PlayerView.transform);
            session.CameraRig.SetArenaLimit(session.Match.Context.Config.ArenaRadius);
            session.CameraRig.SetFocus(session.BallPresenter.BallTransform);
            feedback = new FootballFeedback(session.CameraRig, session.Haptics);
            feedback.Begin(context);
            session.Hud.SetVisible(true);
        }

        public void Exit()
        {
            PauseState.MatchActive = false;
            session.Match.Context.Events.MatchEnded -= OnMatchEnded;
            feedback.End();
            session.BallPresenter.End();
            session.Presenter.End();
            session.CameraRig.SetFocus(null);
        }

        public void Tick()
        {
            session.Hud.Refresh(session.Match.Context);
            session.Minimap.Render(session.Match.Context, session.CameraRig.Yaw);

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

        private void OnMatchEnded(MatchResult result)
        {
            finished = true;
        }
    }
}
