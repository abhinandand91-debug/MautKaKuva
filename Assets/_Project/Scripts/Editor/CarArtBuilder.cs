using System.Collections.Generic;
using UnityEngine;

namespace MautKaKuva.EditorTools
{
    public static class CarArtBuilder
    {
        public static List<Renderer> AddBodyDetails(Transform root)
        {
            Material body = MaterialFactory.GetOrCreate("CarBody", Color.white);
            Material dark = MaterialFactory.GetOrCreate("DarkMetal", new Color(0.12f, 0.12f, 0.13f));
            Material glass = Glossy("CarGlass", new Color(0.08f, 0.13f, 0.18f), 0.85f);
            Material stripe = MaterialFactory.GetOrCreate("CarStripe", new Color(0.95f, 0.9f, 0.78f));
            Material headlight = Emissive("Headlight", new Color(1f, 0.95f, 0.6f));
            Material taillight = Emissive("Taillight", new Color(1f, 0.1f, 0.05f));
            List<Renderer> tinted = new List<Renderer>();

            AddGlass(root, glass);
            AddBumpers(root, dark);
            AddLights(root, headlight, taillight);
            AddStripes(root, stripe);
            AddExhausts(root, dark);
            tinted.Add(AddPart(root, PrimitiveType.Cube, "HoodScoop", new Vector3(0f, 0.92f, 1.0f), new Vector3(0.6f, 0.18f, 0.8f), body).GetComponent<Renderer>());
            tinted.AddRange(AddSpoiler(root, body, dark));
            return tinted;
        }

        public static void AddShadow(Transform root)
        {
            Material material = MaterialFactory.GetOrCreateWithShader("ShadowBlob", "Unlit/Transparent", ProjectPaths.ShadowTexture, Color.white);
            GameObject quad = AddPart(root, PrimitiveType.Quad, "Shadow", new Vector3(0f, 0.05f, 0f), new Vector3(4.6f, 5.2f, 1f), material);
            quad.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        }

        public static TrailRenderer[] AddSkids(Transform root, bool slim = false)
        {
            float x = slim ? 0.62f : 1.05f;
            float z = slim ? -1.0f : -1.1f;
            Material material = MaterialFactory.GetOrCreateWithShader("SkidMark", "Sprites/Default", ProjectPaths.SolidSprite, Color.white);
            return new[]
            {
                CreateSkid(root, "SkidLeft", new Vector3(-x, 0.06f, z), material),
                CreateSkid(root, "SkidRight", new Vector3(x, 0.06f, z), material)
            };
        }

        private static TrailRenderer CreateSkid(Transform root, string name, Vector3 position, Material material)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(root, false);
            go.transform.localPosition = position;
            go.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
            TrailRenderer trail = go.AddComponent<TrailRenderer>();
            trail.sharedMaterial = material;
            trail.alignment = LineAlignment.TransformZ;
            trail.time = 3f;
            trail.minVertexDistance = 0.2f;
            trail.widthMultiplier = 0.45f;
            trail.emitting = false;
            trail.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            trail.colorGradient = SkidGradient();
            return trail;
        }

        private static Gradient SkidGradient()
        {
            Gradient gradient = new Gradient();
            Color tone = new Color(0.22f, 0.15f, 0.09f);
            gradient.SetKeys(
                new[] { new GradientColorKey(tone, 0f), new GradientColorKey(tone, 1f) },
                new[] { new GradientAlphaKey(0.55f, 0f), new GradientAlphaKey(0f, 1f) });
            return gradient;
        }

        public static ParticleSystem AddDust(Transform root)
        {
            Material material = MaterialFactory.GetOrCreateWithShader("DustPuff", "Sprites/Default", ProjectPaths.PuffTexture, Color.white);
            ParticleSystem system = CreateSystem(root, "Dust", new Vector3(0f, 0.3f, -1.5f), Quaternion.Euler(-12f, 180f, 0f), material);
            ParticleSystem.MainModule main = system.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 0.95f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.3f, 1.4f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.9f, 1.9f);
            main.startColor = new Color(0.86f, 0.72f, 0.5f, 0.6f);
            main.gravityModifier = -0.05f;
            main.maxParticles = 90;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 28f;
            shape.radius = 0.5f;
            FadeOut(system, 0.8f);
            Grow(system, 0.5f, 1.8f);
            return system;
        }

        public static ParticleSystem AddSparks(Transform root)
        {
            Material material = MaterialFactory.GetOrCreateWithShader("SparkDot", "Sprites/Default", ProjectPaths.PuffTexture, Color.white);
            ParticleSystem system = CreateSystem(root, "Sparks", new Vector3(0f, 0.9f, 0.6f), Quaternion.identity, material);
            ParticleSystem.MainModule main = system.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.2f, 0.45f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(5f, 10f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.14f, 0.26f);
            main.startColor = new Color(1f, 0.78f, 0.25f, 1f);
            main.gravityModifier = 1.5f;
            main.maxParticles = 60;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.5f;
            FadeOut(system, 1f);
            StretchBillboard(system);
            return system;
        }

        private static GameObject AddPart(Transform root, PrimitiveType type, string name, Vector3 position, Vector3 scale, Material material)
        {
            return PrimitiveFactory.Create(type, root, name, position, scale, material);
        }

        private static void AddGlass(Transform root, Material glass)
        {
            AddPart(root, PrimitiveType.Cube, "Windshield", new Vector3(0f, 1.08f, 0.42f), new Vector3(1.3f, 0.42f, 0.1f), glass).transform.localRotation = Quaternion.Euler(28f, 0f, 0f);
            AddPart(root, PrimitiveType.Cube, "RearWindow", new Vector3(0f, 1.07f, -1.02f), new Vector3(1.3f, 0.4f, 0.08f), glass).transform.localRotation = Quaternion.Euler(-28f, 0f, 0f);
            AddPart(root, PrimitiveType.Cube, "SideWindowLeft", new Vector3(-0.72f, 1.08f, -0.3f), new Vector3(0.06f, 0.3f, 1.0f), glass);
            AddPart(root, PrimitiveType.Cube, "SideWindowRight", new Vector3(0.72f, 1.08f, -0.3f), new Vector3(0.06f, 0.3f, 1.0f), glass);
        }

        private static void AddBumpers(Transform root, Material dark)
        {
            AddPart(root, PrimitiveType.Cube, "FrontBumper", new Vector3(0f, 0.38f, 1.62f), new Vector3(2.0f, 0.3f, 0.22f), dark);
            AddPart(root, PrimitiveType.Cube, "RearBumper", new Vector3(0f, 0.38f, -1.65f), new Vector3(2.0f, 0.3f, 0.22f), dark);
        }

        private static void AddLights(Transform root, Material headlight, Material taillight)
        {
            float[] xs = { -0.6f, 0.6f };

            foreach (float x in xs)
            {
                AddPart(root, PrimitiveType.Cube, "Headlight", new Vector3(x, 0.66f, 1.62f), new Vector3(0.36f, 0.2f, 0.1f), headlight);
                AddPart(root, PrimitiveType.Cube, "Taillight", new Vector3(x, 0.66f, -1.62f), new Vector3(0.36f, 0.18f, 0.1f), taillight);
            }
        }

        private static void AddStripes(Transform root, Material stripe)
        {
            AddPart(root, PrimitiveType.Cube, "StripeLeft", new Vector3(-0.91f, 0.62f, 0f), new Vector3(0.03f, 0.14f, 2.6f), stripe);
            AddPart(root, PrimitiveType.Cube, "StripeRight", new Vector3(0.91f, 0.62f, 0f), new Vector3(0.03f, 0.14f, 2.6f), stripe);
        }

        private static void AddExhausts(Transform root, Material dark)
        {
            float[] xs = { -0.5f, 0.5f };

            foreach (float x in xs)
            {
                GameObject pipe = AddPart(root, PrimitiveType.Cylinder, "Exhaust", new Vector3(x, 0.5f, -1.8f), new Vector3(0.18f, 0.25f, 0.18f), dark);
                pipe.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            }
        }

        private static List<Renderer> AddSpoiler(Transform root, Material body, Material dark)
        {
            AddPart(root, PrimitiveType.Cube, "SpoilerPostLeft", new Vector3(-0.6f, 1.15f, -1.5f), new Vector3(0.08f, 0.5f, 0.08f), dark);
            AddPart(root, PrimitiveType.Cube, "SpoilerPostRight", new Vector3(0.6f, 1.15f, -1.5f), new Vector3(0.08f, 0.5f, 0.08f), dark);
            GameObject wing = AddPart(root, PrimitiveType.Cube, "SpoilerWing", new Vector3(0f, 1.4f, -1.55f), new Vector3(1.9f, 0.08f, 0.5f), body);
            return new List<Renderer> { wing.GetComponent<Renderer>() };
        }

        private static Material Glossy(string name, Color color, float glossiness)
        {
            Material material = MaterialFactory.GetOrCreate(name, color);
            material.SetFloat("_Smoothness", glossiness);
            return material;
        }

        private static Material Emissive(string name, Color color)
        {
            Material material = MaterialFactory.GetOrCreate(name, color);
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * 1.6f);
            material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            return material;
        }

        private static ParticleSystem CreateSystem(Transform root, string name, Vector3 position, Quaternion rotation, Material material)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(root, false);
            go.transform.localPosition = position;
            go.transform.localRotation = rotation;
            ParticleSystem system = go.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = system.main;
            main.loop = true;
            main.playOnAwake = true;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = 0f;
            go.GetComponent<ParticleSystemRenderer>().sharedMaterial = material;
            return system;
        }

        private static void FadeOut(ParticleSystem system, float startAlpha)
        {
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(startAlpha, 0f), new GradientAlphaKey(0f, 1f) });
            ParticleSystem.ColorOverLifetimeModule module = system.colorOverLifetime;
            module.enabled = true;
            module.color = gradient;
        }

        private static void Grow(ParticleSystem system, float from, float to)
        {
            ParticleSystem.SizeOverLifetimeModule module = system.sizeOverLifetime;
            module.enabled = true;
            module.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, from, 1f, to));
        }

        private static void StretchBillboard(ParticleSystem system)
        {
            ParticleSystemRenderer renderer = system.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Stretch;
            renderer.lengthScale = 3f;
            renderer.velocityScale = 0.04f;
        }
    }
}
