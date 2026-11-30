using System.Collections.Generic;
using MautKaKuva.Presentation;
using UnityEditor;
using UnityEngine;

namespace MautKaKuva.EditorTools
{
    public static class DeathCarModelBuilder
    {
        private const float WheelGrowth = 1.8f;
        private const float SunkenWheelGrowth = 1.3f;
        private const float WheelOutset = 0.02f;
        private static readonly string[] BodyPrefixes = { "Body", "Fender", "Hood" };

        public static VehicleModelParts Build(Transform root, GameObject asset, float targetLength, Color bodyTint, bool monsterStance)
        {
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(asset, root);
            PrefabUtility.UnpackPrefabInstance(instance, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            instance.name = "Model";
            instance.transform.localPosition = Vector3.zero;
            instance.transform.localRotation = FacesBackward(instance) ? Quaternion.Euler(0f, 180f, 0f) : Quaternion.identity;
            Place(instance, targetLength);

            if (monsterStance)
            {
                RaiseOnBigWheels(instance, WheelGrowth);
            }
            else
            {
                RevealSunkenWheels(instance);
            }

            VehicleModelParts parts = new VehicleModelParts { FrontZ = targetLength * 0.5f, UsesPackAddOns = true };
            Bounds bounds = BoundsOf(instance);
            parts.GunHeight = bounds.max.y + 0.15f;
            parts.Wheels = AddWheels(root, instance);
            CollectBody(instance, parts, bodyTint);
            return parts;
        }

        private static void Place(GameObject instance, float targetLength)
        {
            Bounds bounds = BoundsOf(instance);
            float scale = bounds.size.z > 0.01f ? targetLength / bounds.size.z : 1f;
            instance.transform.localScale = Vector3.one * scale;
            bounds = BoundsOf(instance);
            instance.transform.position += new Vector3(-bounds.center.x, -bounds.min.y, -bounds.center.z);
        }

        private static void RaiseOnBigWheels(GameObject instance, float growth)
        {
            List<Transform> wheels = FindWheels(instance);

            if (wheels.Count == 0)
            {
                return;
            }

            float oldRadius = 0f;

            foreach (Transform wheel in wheels)
            {
                oldRadius += wheel.GetComponent<MeshRenderer>().bounds.extents.y;
            }

            oldRadius /= wheels.Count;
            float newRadius = oldRadius * growth;
            float lift = newRadius - oldRadius;

            foreach (Transform child in instance.transform)
            {
                if (!wheels.Contains(child))
                {
                    child.position += Vector3.up * lift;
                }
            }

            foreach (Transform wheel in wheels)
            {
                wheel.localScale *= growth;
                wheel.position = new Vector3(wheel.position.x, newRadius, wheel.position.z);
            }
        }

        private static void RevealSunkenWheels(GameObject instance)
        {
            List<Transform> wheels = FindWheels(instance);

            if (wheels.Count == 0)
            {
                return;
            }

            float bodyHalfWidth = BodyHalfWidth(instance, wheels);
            float worstGap = 0f;

            foreach (Transform wheel in wheels)
            {
                Bounds b = wheel.GetComponent<MeshRenderer>().bounds;
                worstGap = Mathf.Max(worstGap, bodyHalfWidth - (Mathf.Abs(b.center.x) + b.extents.x));
            }

            if (worstGap < 0.02f)
            {
                return;
            }

            RaiseOnBigWheels(instance, SunkenWheelGrowth);

            foreach (Transform wheel in wheels)
            {
                Bounds b = wheel.GetComponent<MeshRenderer>().bounds;
                float outer = Mathf.Abs(b.center.x) + b.extents.x;
                float push = bodyHalfWidth - outer + WheelOutset;
                wheel.position += new Vector3(Mathf.Sign(b.center.x) * push, 0f, 0f);
            }
        }

        private static float BodyHalfWidth(GameObject instance, List<Transform> wheels)
        {
            float half = 0f;

            foreach (Renderer renderer in instance.GetComponentsInChildren<Renderer>())
            {
                if (!wheels.Contains(renderer.transform))
                {
                    half = Mathf.Max(half, Mathf.Max(Mathf.Abs(renderer.bounds.min.x), Mathf.Abs(renderer.bounds.max.x)));
                }
            }

            return half;
        }

        private static List<Transform> FindWheels(GameObject instance)
        {
            List<Transform> wheels = new List<Transform>();

            foreach (Transform child in instance.GetComponentsInChildren<Transform>())
            {
                string lower = child.name.ToLowerInvariant();

                if ((lower.StartsWith("frontwheel") || lower.StartsWith("backwheel")) && child.GetComponent<MeshRenderer>() != null)
                {
                    wheels.Add(child);
                }
            }

            return wheels;
        }

        private static bool FacesBackward(GameObject instance)
        {
            Bounds all = BoundsOf(instance);

            foreach (Renderer renderer in instance.GetComponentsInChildren<Renderer>())
            {
                if (renderer.name.StartsWith("FrontLight") || renderer.name.StartsWith("FrontBumper"))
                {
                    return renderer.bounds.center.z < all.center.z;
                }
            }

            return false;
        }

        private static void CollectBody(GameObject instance, VehicleModelParts parts, Color bodyTint)
        {
            foreach (Renderer renderer in instance.GetComponentsInChildren<Renderer>())
            {
                foreach (string prefix in BodyPrefixes)
                {
                    if (renderer.name.StartsWith(prefix))
                    {
                        parts.Tinted.Add(renderer);
                        TintMaterial(renderer, bodyTint);
                        break;
                    }
                }
            }
        }

        private static void TintMaterial(Renderer renderer, Color tint)
        {
            if (tint == Color.white)
            {
                return;
            }

            Material[] materials = renderer.sharedMaterials;

            for (int i = 0; i < materials.Length; i++)
            {
                if (materials[i] == null || materials[i].name.ToLowerInvariant().Contains("window") || materials[i].name.ToLowerInvariant().Contains("glass"))
                {
                    continue;
                }

                materials[i] = MaterialFactory.GetOrCreate("DeathBody_" + ColorUtility.ToHtmlStringRGB(tint), tint);
            }

            renderer.sharedMaterials = materials;
        }

        private static WheelAnimator AddWheels(Transform root, GameObject instance)
        {
            List<Transform> wheels = FindWheels(instance);

            List<Transform> spinners = new List<Transform>();
            List<float> signs = new List<float>();
            List<Transform> steerers = new List<Transform>();
            float radius = 0f;
            float centerZ = AverageZ(root, wheels);

            foreach (Transform wheel in wheels)
            {
                Bounds bounds = wheel.GetComponent<MeshRenderer>().bounds;
                radius += bounds.extents.y;
                Transform mount = new GameObject("WheelMount").transform;
                mount.SetParent(wheel.parent, false);
                mount.position = wheel.position;
                mount.rotation = wheel.parent.rotation;
                wheel.SetParent(mount, true);
                spinners.Add(wheel);
                signs.Add(Vector3.Dot(wheel.right, root.right) >= 0f ? 1f : -1f);

                if (root.InverseTransformPoint(mount.position).z > centerZ)
                {
                    steerers.Add(mount);
                }
            }

            return CreateAnimator(root.gameObject, spinners, signs, steerers, wheels.Count > 0 ? radius / wheels.Count : 0.4f);
        }

        private static float AverageZ(Transform root, List<Transform> wheels)
        {
            float total = 0f;

            foreach (Transform wheel in wheels)
            {
                total += root.InverseTransformPoint(wheel.position).z;
            }

            return wheels.Count > 0 ? total / wheels.Count : 0f;
        }

        private static WheelAnimator CreateAnimator(GameObject host, List<Transform> spinners, List<float> signs, List<Transform> steerers, float radius)
        {
            WheelAnimator animator = host.AddComponent<WheelAnimator>();
            SerializedObject so = SerializedUtil.Open(animator);
            SerializedUtil.SetReferences(so, "spinners", spinners.ToArray());
            SetFloats(so, "spinSigns", signs);
            SerializedUtil.SetReferences(so, "steerers", steerers.ToArray());
            SetFloats(so, "steerBaseYaw", new List<float>(new float[steerers.Count]));
            SerializedUtil.SetFloat(so, "wheelRadius", Mathf.Max(0.1f, radius));
            SerializedUtil.Apply(so);
            return animator;
        }

        private static void SetFloats(SerializedObject so, string field, List<float> values)
        {
            SerializedProperty array = so.FindProperty(field);
            array.arraySize = values.Count;

            for (int i = 0; i < values.Count; i++)
            {
                array.GetArrayElementAtIndex(i).floatValue = values[i];
            }
        }

        private static Bounds BoundsOf(GameObject instance)
        {
            Bounds bounds = new Bounds(instance.transform.position, Vector3.zero);
            bool first = true;

            foreach (Renderer renderer in instance.GetComponentsInChildren<Renderer>())
            {
                if (first)
                {
                    bounds = renderer.bounds;
                    first = false;
                }
                else
                {
                    bounds.Encapsulate(renderer.bounds);
                }
            }

            return bounds;
        }
    }
}
