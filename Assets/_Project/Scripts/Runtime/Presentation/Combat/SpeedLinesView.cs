using UnityEngine;

namespace MautKaKuva.Presentation
{
    public sealed class SpeedLinesView : MonoBehaviour
    {
        private const float MaxRate = 70f;
        private const float SpawnDistance = 14f;

        private ParticleSystem lines;
        private ParticleSystem.EmissionModule emission;

        public bool Emitting => emission.rateOverTime.constant > 0.5f;

        public static SpeedLinesView Create(Transform cameraTransform, Material material)
        {
            GameObject go = new GameObject("SpeedLines");
            go.transform.SetParent(cameraTransform, false);
            SpeedLinesView view = go.AddComponent<SpeedLinesView>();
            view.Build(material);
            return view;
        }

        public void SetAmount(float amount)
        {
            emission.rateOverTime = Mathf.Clamp01(amount) * MaxRate;
        }

        private void Build(Material material)
        {
            lines = gameObject.AddComponent<ParticleSystem>();
            lines.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            transform.localPosition = new Vector3(0f, 0f, SpawnDistance);
            transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            ParticleSystem.MainModule main = lines.main;
            main.loop = true;
            main.playOnAwake = false;
            main.startLifetime = 0.32f;
            main.startSpeed = 55f;
            main.startSize = 0.07f;
            main.startColor = new Color(1f, 0.95f, 0.85f, 0.55f);
            main.maxParticles = 90;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            emission = lines.emission;
            emission.rateOverTime = 0f;
            ParticleSystem.ShapeModule shape = lines.shape;
            shape.shapeType = ParticleSystemShapeType.Donut;
            shape.radius = 7f;
            shape.donutRadius = 3f;
            shape.rotation = new Vector3(0f, 0f, 0f);
            ParticleSystem.ColorOverLifetimeModule colour = lines.colorOverLifetime;
            colour.enabled = true;
            Gradient fade = new Gradient();
            fade.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) }, new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(0f, 1f) });
            colour.color = fade;
            ParticleSystemRenderer renderer = lines.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Stretch;
            renderer.lengthScale = 14f;
            renderer.velocityScale = 0.06f;
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            lines.Play();
        }
    }
}
