using UnityEngine;

namespace MautKaKuva.Controls
{
    public static class LegacyInput
    {
        public static bool AnyHeld(KeyCode[] keys)
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            for (int i = 0; i < keys.Length; i++)
            {
                if (Input.GetKey(keys[i]))
                {
                    return true;
                }
            }
#endif
            return false;
        }

        public static float Axis(string axisName)
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetAxisRaw(axisName);
#else
            return 0f;
#endif
        }

        public static bool HasGamepad()
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            string[] names = Input.GetJoystickNames();

            for (int i = 0; i < names.Length; i++)
            {
                if (!string.IsNullOrEmpty(names[i]))
                {
                    return true;
                }
            }
#endif
            return false;
        }
    }
}
