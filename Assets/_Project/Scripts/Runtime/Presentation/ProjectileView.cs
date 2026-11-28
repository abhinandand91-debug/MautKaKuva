using MautKaKuva.Simulation;
using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Presentation
{
    public sealed class ProjectileView : MonoBehaviour
    {
        private ProjectileState state;

        public void Bind(ProjectileState projectile)
        {
            state = projectile;
            Render(1f);
        }

        public void Render(float alpha)
        {
            Vector2 position = Vector2.Lerp(state.PreviousPosition, state.Position, alpha);
            transform.position = MathUtil.ToWorld(position) + Vector3.up * 0.6f;
        }
    }
}
