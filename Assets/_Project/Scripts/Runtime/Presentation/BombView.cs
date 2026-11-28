using MautKaKuva.Simulation;
using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Presentation
{
    public sealed class BombView : MonoBehaviour
    {
        public void Bind(BombState bomb)
        {
            transform.position = MathUtil.ToWorld(bomb.Position) + Vector3.up * 0.08f;
        }
    }
}
