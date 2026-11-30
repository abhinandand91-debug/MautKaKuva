using MautKaKuva.Data;
using UnityEngine;

namespace MautKaKuva.UI
{
    public sealed class VehiclePreview : MonoBehaviour
    {
        [SerializeField] private Transform turntable;
        [SerializeField] private float spinDegreesPerSecond = 28f;

        private GameObject current;

        public void Show(VehicleData vehicle)
        {
            if (current != null)
            {
                Destroy(current);
                current = null;
            }

            if (vehicle == null || vehicle.PreviewPrefab == null)
            {
                return;
            }

            current = Instantiate(vehicle.PreviewPrefab, turntable);
            current.transform.localPosition = Vector3.zero;
            current.transform.localRotation = Quaternion.identity;
        }

        public void Tint(Color color)
        {
            if (current == null)
            {
                return;
            }

            foreach (Renderer renderer in current.GetComponentsInChildren<Renderer>())
            {
                Material[] materials = renderer.materials;

                for (int i = 0; i < materials.Length; i++)
                {
                    if (materials[i].name.StartsWith("DeathBody") || materials[i].name.StartsWith("Body"))
                    {
                        materials[i].color = color;

                        if (materials[i].HasProperty("_BaseColor"))
                        {
                            materials[i].SetColor("_BaseColor", color);
                        }
                    }
                }

                renderer.materials = materials;
            }
        }

        private void Update()
        {
            turntable.Rotate(0f, spinDegreesPerSecond * Time.unscaledDeltaTime, 0f);
        }
    }
}
