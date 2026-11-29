using MautKaKuva.Simulation;
using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Presentation
{
    public sealed class TowLineView : MonoBehaviour
    {
        private const float HitchHeight = 0.6f;
        private const float HitchOffset = 1.7f;

        [SerializeField] private LineRenderer line;
        [SerializeField] private Color calmColor = new Color(0.4f, 0.9f, 1f);
        [SerializeField] private Color urgentColor = new Color(1f, 0.2f, 0.15f);
        [SerializeField] private float width = 0.22f;

        private float stressMax;
        private CarState tower;
        private CarState towed;

        public LineRenderer Line => line;

        public void SetStressMax(float max)
        {
            stressMax = max;
        }

        public void Bind(CarState towerCar, CarState towedCar)
        {
            tower = towerCar;
            towed = towedCar;
            line.positionCount = 2;
            line.startWidth = width;
            line.endWidth = width;
            Render(1f);
        }

        public void Render(float alpha)
        {
            if (tower == null || towed == null)
            {
                return;
            }

            line.SetPosition(0, TowerHitch(alpha));
            line.SetPosition(1, TowedHitch(alpha));
            SetColor(Color.Lerp(calmColor, urgentColor, Urgency()));
        }

        public void ShowBetween(Vector3 from, Vector3 to, Color color, float lineWidth)
        {
            line.positionCount = 2;
            line.startWidth = lineWidth;
            line.endWidth = lineWidth;
            line.SetPosition(0, from);
            line.SetPosition(1, to);
            SetColor(color);
        }

        private Vector3 TowerHitch(float alpha)
        {
            Vector2 behind = -AngleUtil.Forward(Heading(tower, alpha)) * HitchOffset;
            return MathUtil.ToWorld(Position(tower, alpha) + behind) + Vector3.up * HitchHeight;
        }

        private Vector3 TowedHitch(float alpha)
        {
            Vector2 front = AngleUtil.Forward(Heading(towed, alpha)) * HitchOffset;
            return MathUtil.ToWorld(Position(towed, alpha) + front) + Vector3.up * HitchHeight;
        }

        private static Vector2 Position(CarState car, float alpha)
        {
            return Vector2.Lerp(car.PreviousPosition, car.Position, alpha);
        }

        private static float Heading(CarState car, float alpha)
        {
            return Mathf.LerpAngle(car.PreviousHeading, car.Heading, alpha);
        }

        private float Urgency()
        {
            float left = MathUtil.Fraction(towed.FreezeTimer.Remaining, towed.FreezeLength);
            float used = 1f - left;
            float stress = stressMax > 0f ? Mathf.Clamp01(tower.TetherStress / stressMax) : 0f;
            return Mathf.Max(used * used, stress);
        }

        private void SetColor(Color color)
        {
            line.startColor = color;
            line.endColor = color;
        }
    }
}
