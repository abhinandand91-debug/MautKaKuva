using System.Collections.Generic;
using MautKaKuva.Simulation;
using MautKaKuva.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace MautKaKuva.UI
{
    public sealed class MinimapView : MonoBehaviour
    {
        private static readonly Color PlayerColor = new Color(0.3f, 0.6f, 1f);
        private static readonly Color EnemyColor = new Color(1f, 0.3f, 0.25f);
        private static readonly Color FrozenColor = new Color(0.4f, 0.95f, 1f);
        private static readonly Color PadColor = new Color(1f, 0.82f, 0.15f, 0.9f);
        private static readonly Color BallColor = Color.white;

        [SerializeField] private RectTransform dotRoot;
        [SerializeField] private Image dotTemplate;
        [SerializeField] private float mapRadius = 105f;

        private readonly List<Image> dots = new List<Image>();
        private int used;

        public void Render(MatchContext context, float cameraYaw)
        {
            used = 0;
            float arena = context.Config.ArenaRadius;
            DrawPads(context, cameraYaw, arena);
            DrawBall(context, cameraYaw, arena);
            DrawCars(context, cameraYaw, arena);
            HideUnused();
        }

        private void DrawPads(MatchContext context, float yaw, float arena)
        {
            for (int i = 0; i < context.Pads.Count; i++)
            {
                Place(context.Pads[i].Position, yaw, arena, PadColor, 22f);
            }

            if (context.Football == null)
            {
                return;
            }

            for (int i = 0; i < context.Football.Pads.Count; i++)
            {
                BoostPadState pad = context.Football.Pads[i];
                Place(pad.Position, yaw, arena, pad.IsAvailable ? PadColor : new Color(PadColor.r, PadColor.g, PadColor.b, 0.25f), pad.IsBig ? 14f : 9f);
            }
        }

        private void DrawBall(MatchContext context, float yaw, float arena)
        {
            if (context.Football != null)
            {
                Place(context.Football.Ball.Position, yaw, arena, BallColor, 16f);
            }
        }

        private void DrawCars(MatchContext context, float yaw, float arena)
        {
            for (int i = 0; i < context.Cars.Count; i++)
            {
                CarState car = context.Cars[i];

                if (!car.IsAlive)
                {
                    continue;
                }

                bool isPlayer = car.Id == context.PlayerCarId;
                Place(car.Position, yaw, arena, ColorFor(car, isPlayer, context), isPlayer ? 20f : 15f);
            }
        }

        private static Color ColorFor(CarState car, bool isPlayer, MatchContext context)
        {
            if (isPlayer)
            {
                return PlayerColor;
            }

            if (car.Phase == CarPhase.Frozen)
            {
                return FrozenColor;
            }

            return context.AreHostile(car.Team, CarTeam.Player) ? EnemyColor : PlayerColor;
        }

        private void Place(Vector2 world, float yaw, float arena, Color color, float size)
        {
            Image dot = NextDot();
            Vector2 map = MinimapProjector.ToMap(world, yaw, arena, mapRadius);
            dot.rectTransform.anchoredPosition = map;
            dot.rectTransform.sizeDelta = new Vector2(size, size);
            dot.color = color;
        }

        private Image NextDot()
        {
            if (used >= dots.Count)
            {
                Image created = Instantiate(dotTemplate, dotRoot);
                dots.Add(created);
            }

            Image dot = dots[used];
            used++;

            if (!dot.gameObject.activeSelf)
            {
                dot.gameObject.SetActive(true);
            }

            return dot;
        }

        private void HideUnused()
        {
            for (int i = used; i < dots.Count; i++)
            {
                if (dots[i].gameObject.activeSelf)
                {
                    dots[i].gameObject.SetActive(false);
                }
            }
        }
    }
}
