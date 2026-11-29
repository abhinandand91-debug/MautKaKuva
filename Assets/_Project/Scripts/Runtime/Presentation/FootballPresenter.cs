using System.Collections.Generic;
using MautKaKuva.Simulation;
using UnityEngine;

namespace MautKaKuva.Presentation
{
    public sealed class FootballPresenter : MonoBehaviour
    {
        [SerializeField] private BallView ballPrefab;
        [SerializeField] private BoostPadView padPrefab;
        [SerializeField] private Transform viewRoot;

        private readonly List<BoostPadView> padViews = new List<BoostPadView>();
        private BallView ballView;
        private MatchContext context;

        public Transform BallTransform => ballView != null ? ballView.transform : null;

        public void Begin(MatchContext matchContext)
        {
            context = matchContext;
            ballView = Instantiate(ballPrefab, viewRoot);
            ballView.Bind(context.Football.Ball);

            for (int i = 0; i < context.Football.Pads.Count; i++)
            {
                BoostPadView view = Instantiate(padPrefab, viewRoot);
                view.Bind(context.Football.Pads[i]);
                padViews.Add(view);
            }
        }

        public void End()
        {
            if (ballView != null)
            {
                Destroy(ballView.gameObject);
            }

            for (int i = 0; i < padViews.Count; i++)
            {
                Destroy(padViews[i].gameObject);
            }

            padViews.Clear();
            ballView = null;
            context = null;
        }

        private void LateUpdate()
        {
            if (context == null)
            {
                return;
            }

            float alpha = Mathf.Clamp01((Time.time - Time.fixedTime) / Time.fixedDeltaTime);
            ballView.Render(alpha);

            for (int i = 0; i < padViews.Count; i++)
            {
                padViews[i].Refresh();
            }
        }
    }
}
