using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace MautKaKuva.Tests
{
    public sealed class UiSelectionTests
    {
        [UnityTest]
        public IEnumerator SelectedButtonIsClearedSoSpaceCannotPressIt()
        {
            SceneManager.LoadScene("Gameplay");
            yield return null;
            yield return null;
            Button camera = null;

            foreach (Button button in Object.FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (button.name == "CameraButton")
                {
                    camera = button;
                }
            }

            Assert.IsNotNull(camera);
            EventSystem.current.SetSelectedGameObject(camera.gameObject);
            yield return null;
            yield return null;

            Assert.IsNull(EventSystem.current.currentSelectedGameObject);
        }
    }
}
