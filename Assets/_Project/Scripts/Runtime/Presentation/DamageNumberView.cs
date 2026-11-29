using System;
using UnityEngine;

namespace MautKaKuva.Presentation
{
    public sealed class DamageNumberView : MonoBehaviour
    {
        private const float PopSeconds = 0.12f;

        [SerializeField] private TextMesh text;
        [SerializeField] private TextMesh shadow;
        [SerializeField] private float riseSpeed = 2.4f;
        [SerializeField] private float lifetime = 0.9f;

        private Action<DamageNumberView> finished;
        private Camera viewCamera;
        private Color color;
        private float age;
        private float size;

        public void Play(Vector3 position, string content, Color textColor, float scale, Action<DamageNumberView> onFinished)
        {
            transform.position = position;
            text.text = content;
            shadow.text = content;
            color = textColor;
            size = scale;
            finished = onFinished;
            age = 0f;
            viewCamera = Camera.main;
            Apply();
        }

        private void Update()
        {
            age += Time.unscaledDeltaTime;

            if (age >= lifetime)
            {
                finished(this);
                return;
            }

            transform.position += Vector3.up * riseSpeed * Time.unscaledDeltaTime;
            Apply();
        }

        private void Apply()
        {
            float t = age / lifetime;
            float pop = Mathf.Lerp(1.5f, 1f, Mathf.Clamp01(age / PopSeconds));
            transform.localScale = Vector3.one * size * pop;
            transform.rotation = viewCamera.transform.rotation;
            float alpha = 1f - Mathf.Clamp01((t - 0.55f) / 0.45f);
            text.color = new Color(color.r, color.g, color.b, alpha);
            shadow.color = new Color(0f, 0f, 0f, alpha * 0.8f);
        }
    }
}
