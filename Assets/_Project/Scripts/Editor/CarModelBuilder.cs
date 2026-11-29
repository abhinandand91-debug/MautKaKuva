using System.Collections.Generic;
using MautKaKuva.Presentation;
using UnityEditor;
using UnityEngine;

namespace MautKaKuva.EditorTools
{
    public sealed class CarModelParts
    {
        public Renderer Body;
        public int BodyMaterialIndex;
        public WheelAnimator Wheels;
    }

    public static class CarModelBuilder
    {
        public const string ModelPath = "Assets/SportCar/Prefabs/SportCar_1.prefab";
        public const string WheelPath = "Assets/SportCar/Prefabs/Wheels/Sport/Sport_Wheel_2.prefab";
        public const float Scale = 0.72f;

        private const float CenterX = 0.33f;
        private const float CenterZ = -0.04f;
        private const float GroundLift = 0.23f;
        private const string BodyMaterialName = "Body1";

        public static CarModelParts Build(Transform carRoot)
        {
            GameObject modelAsset = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
            GameObject wheelAsset = AssetDatabase.LoadAssetAtPath<GameObject>(WheelPath);

            if (modelAsset == null || wheelAsset == null)
            {
                return null;
            }

            GameObject holder = new GameObject("Model");
            holder.transform.SetParent(carRoot, false);
            holder.transform.localScale = Vector3.one * Scale;
            holder.transform.localPosition = new Vector3(-CenterX * Scale, GroundLift * Scale, -CenterZ * Scale);
            GameObject model = (GameObject)PrefabUtility.InstantiatePrefab(modelAsset, holder.transform);
            CarModelParts parts = new CarModelParts();
            FindBody(model, parts);
            parts.Wheels = AddWheels(model, wheelAsset);
            return parts;
        }

        private static void FindBody(GameObject model, CarModelParts parts)
        {
            Renderer body = model.GetComponent<Renderer>();
            Material[] materials = body.sharedMaterials;

            for (int i = 0; i < materials.Length; i++)
            {
                if (materials[i] != null && materials[i].name == BodyMaterialName)
                {
                    parts.BodyMaterialIndex = i;
                }
            }

            parts.Body = body;
        }

        private static WheelAnimator AddWheels(GameObject model, GameObject wheelAsset)
        {
            List<Transform> spinners = new List<Transform>();
            List<float> signs = new List<float>();
            List<Transform> steerers = new List<Transform>();
            List<float> baseYaws = new List<float>();
            string[] names = { "FL", "FR", "RL", "RR" };

            foreach (string name in names)
            {
                Transform mount = model.transform.Find(name);
                GameObject wheel = (GameObject)PrefabUtility.InstantiatePrefab(wheelAsset, mount);
                wheel.name = "Wheel";
                spinners.Add(wheel.transform);
                bool flipped = Mathf.Abs(Mathf.DeltaAngle(mount.localEulerAngles.y, 180f)) < 1f;
                signs.Add(flipped ? -1f : 1f);

                if (name.StartsWith("F"))
                {
                    steerers.Add(mount);
                    baseYaws.Add(mount.localEulerAngles.y);
                }
            }

            return CreateAnimator(model, spinners, signs, steerers, baseYaws);
        }

        private static WheelAnimator CreateAnimator(GameObject model, List<Transform> spinners, List<float> signs, List<Transform> steerers, List<float> baseYaws)
        {
            WheelAnimator animator = model.AddComponent<WheelAnimator>();
            SerializedObject so = SerializedUtil.Open(animator);
            SerializedUtil.SetReferences(so, "spinners", spinners.ToArray());
            SetFloats(so, "spinSigns", signs);
            SerializedUtil.SetReferences(so, "steerers", steerers.ToArray());
            SetFloats(so, "steerBaseYaw", baseYaws);
            SerializedUtil.SetFloat(so, "wheelRadius", 0.35f * Scale);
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
    }
}
