using MautKaKuva.Simulation;
using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Presentation
{
    public sealed class TowGuide
    {
        private const float LineWidth = 0.12f;
        private const float LineHeight = 0.15f;

        private readonly Color color = new Color(1f, 0.9f, 0.2f, 0.8f);

        public TowLineView View { get; }

        public TowGuide(TowLineView view)
        {
            View = view;
            view.gameObject.SetActive(false);
        }

        public void Render(MatchContext context)
        {
            CarState player = context.Player;
            PadState pad = NearestPad(context, player);

            if (pad == null)
            {
                View.gameObject.SetActive(false);
                return;
            }

            Vector3 from = MathUtil.ToWorld(player.Position) + Vector3.up * LineHeight;
            Vector3 to = MathUtil.ToWorld(pad.Position) + Vector3.up * LineHeight;
            View.gameObject.SetActive(true);
            View.ShowBetween(from, to, color, LineWidth);
        }

        private PadState NearestPad(MatchContext context, CarState player)
        {
            if (player == null || !player.IsAlive || !player.IsTowing)
            {
                return null;
            }

            PadState best = null;
            float bestDistance = float.MaxValue;

            for (int i = 0; i < context.Pads.Count; i++)
            {
                float distance = (context.Pads[i].Position - player.Position).sqrMagnitude;

                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = context.Pads[i];
                }
            }

            return best;
        }
    }
}
