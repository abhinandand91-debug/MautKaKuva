using UnityEngine;
using UnityEngine.EventSystems;

namespace MautKaKuva.UI
{
    public sealed class ClearUiSelection : MonoBehaviour
    {
        private void LateUpdate()
        {
            EventSystem system = EventSystem.current;

            if (system != null && system.currentSelectedGameObject != null)
            {
                system.SetSelectedGameObject(null);
            }
        }
    }
}
