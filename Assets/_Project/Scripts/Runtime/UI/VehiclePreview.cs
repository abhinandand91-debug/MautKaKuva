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

        private void Update()
        {
            turntable.Rotate(0f, spinDegreesPerSecond * Time.unscaledDeltaTime, 0f);
        }
    }
}
