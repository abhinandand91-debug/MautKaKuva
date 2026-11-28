using MautKaKuva.Simulation;
using MautKaKuva.Utils;
using UnityEngine;

namespace MautKaKuva.Presentation
{
    public sealed class PadView : MonoBehaviour
    {
        [SerializeField] private Renderer indicator;
        [SerializeField] private Transform indicatorRoot;
        [SerializeField] private float pulseSpeed = 14f;

        private MaterialPropertyBlock block;
        private CountdownTimer killTimer;

        private void Awake()
        {
            block = new MaterialPropertyBlock();
        }

        public void Bind(PadState pad)
        {
            transform.position = MathUtil.ToWorld(pad.Position) + Vector3.up * 0.02f;
            float diameter = pad.Radius * 2f;
            transform.localScale = new Vector3(diameter, 1f, diameter);
            TintUtil.Apply(indicator, block, pad.Hazard != null ? pad.Hazard.Color : Color.red);
            ResetPulse();
        }

        public void StartKill(float delay)
        {
            killTimer.Start(delay);
            enabled = true;
        }

        private void Update()
        {
            if (killTimer.Tick(Time.deltaTime))
            {
                ResetPulse();
                return;
            }

            float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * 0.15f;
            indicatorRoot.localScale = new Vector3(pulse, 1f, pulse);
        }

        private void ResetPulse()
        {
            indicatorRoot.localScale = Vector3.one;
            enabled = false;
        }
    }
}
