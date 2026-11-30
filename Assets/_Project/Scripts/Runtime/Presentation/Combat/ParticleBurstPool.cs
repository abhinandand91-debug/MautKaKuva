using UnityEngine;

namespace MautKaKuva.Presentation
{
    public readonly struct BurstStyle
    {
        public readonly Color Color;
        public readonly int Count;
        public readonly float Speed;
        public readonly float Size;
        public readonly float Lifetime;
        public readonly float Angle;

        public BurstStyle(Color color, int count, float speed, float size, float lifetime, float angle)
        {
            Color = color;
            Count = count;
            Speed = speed;
            Size = size;
            Lifetime = lifetime;
            Angle = angle;
        }
    }

    public sealed class ParticleBurstPool
    {
        private readonly ParticleSystem[] systems;
        private int next;

        public ParticleBurstPool(Transform parent, string name, BurstStyle style, int size, Material material)
        {
            systems = new ParticleSystem[size];

            for (int i = 0; i < size; i++)
            {
                systems[i] = Create(parent, name + i, style, material);
            }
        }

        public int Capacity => systems.Length;

        public int ActiveCount
        {
            get
            {
                int active = 0;

                for (int i = 0; i < systems.Length; i++)
                {
                    if (systems[i].isPlaying)
                    {
                        active++;
                    }
                }

                return active;
            }
        }

        public void Play(Vector3 position, Vector3 forward)
        {
            ParticleSystem system = systems[next];
            next = (next + 1) % systems.Length;
            Transform t = system.transform;
            t.position = position;
            t.rotation = forward.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(forward) : Quaternion.identity;
            system.Clear();
            system.Play();
        }

        public void StopAll()
        {
            for (int i = 0; i < systems.Length; i++)
            {
                systems[i].Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
        }

        private static ParticleSystem Create(Transform parent, string name, BurstStyle style, Material material)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            ParticleSystem system = go.AddComponent<ParticleSystem>();
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ParticleSystem.MainModule main = system.main;
            main.loop = false;
            main.playOnAwake = false;
            main.duration = style.Lifetime;
            main.startLifetime = style.Lifetime;
            main.startSpeed = style.Speed;
            main.startSize = style.Size;
            main.startColor = style.Color;
            main.maxParticles = Mathf.Max(8, style.Count);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)style.Count) });
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = style.Angle;
            shape.radius = 0.05f;
            ParticleSystem.ColorOverLifetimeModule colour = system.colorOverLifetime;
            colour.enabled = true;
            Gradient fade = new Gradient();
            fade.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) }, new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
            colour.color = fade;
            ParticleSystem.SizeOverLifetimeModule size = system.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.2f));
            ParticleSystemRenderer renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return system;
        }
    }
}
