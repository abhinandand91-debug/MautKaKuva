using UnityEngine;

namespace MautKaKuva.Presentation
{
    public sealed class LockMarker : MonoBehaviour
    {
        private const float SpinDegreesPerSecond = 90f;

        private Camera viewCamera;
        private float spin;

        public void SetVisible(bool visible)
        {
            if (gameObject.activeSelf != visible)
            {
                gameObject.SetActive(visible);
            }
        }

        private void LateUpdate()
        {
            if (viewCamera == null)
            {
                viewCamera = Camera.main;
            }

            spin += SpinDegreesPerSecond * Time.unscaledDeltaTime;
            transform.rotation = viewCamera.transform.rotation * Quaternion.Euler(0f, 0f, spin);
        }
    }
}
