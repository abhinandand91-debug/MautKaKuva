using MautKaKuva.Simulation;
using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Presentation
{
    public sealed class BoostPadView : MonoBehaviour
    {
        [SerializeField] private Renderer glow;
        [SerializeField] private Transform glowRoot;
        [SerializeField] private Color smallColor = new Color(1f, 0.85f, 0.2f);
        [SerializeField] private Color bigColor = new Color(1f, 0.45f, 0.1f);
        [SerializeField] private Color spentColor = new Color(0.25f, 0.22f, 0.2f);
        [SerializeField] private float pulseSpeed = 3f;

        private MaterialPropertyBlock block;
        private BoostPadState pad;
        private int shown = -1;

        private void Awake()
        {
            block = new MaterialPropertyBlock();
        }

        public void Bind(BoostPadState state)
        {
            pad = state;
            transform.position = MathUtil.ToWorld(pad.Position) + Vector3.up * 0.03f;
            float diameter = pad.Radius * 2f;
            transform.localScale = new Vector3(diameter, 1f, diameter);
            shown = -1;
            Refresh();
        }

        public void Refresh()
        {
            int available = pad.IsAvailable ? 1 : 0;

            if (available != shown)
            {
                shown = available;
                TintUtil.Apply(glow, block, Current());
            }

            float pulse = pad.IsAvailable ? 1f + Mathf.Sin(Time.time * pulseSpeed) * 0.06f : 0.85f;
            glowRoot.localScale = new Vector3(pulse, 1f, pulse);
        }

        private Color Current()
        {
            if (!pad.IsAvailable)
            {
                return spentColor;
            }

            return pad.IsBig ? bigColor : smallColor;
        }
    }
}
