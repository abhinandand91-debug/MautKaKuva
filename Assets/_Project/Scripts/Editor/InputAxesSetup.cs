using UnityEditor;
using UnityEngine;

namespace MautKaKuva.EditorTools
{
    public static class InputAxesSetup
    {
        private const string ManagerPath = "ProjectSettings/InputManager.asset";
        private const int JoystickAxisType = 2;
        private const string StickX = "MKK_PadStickX";
        private const string StickY = "MKK_PadStickY";

        public static void Apply()
        {
            SerializedObject manager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath(ManagerPath)[0]);
            SerializedProperty axes = manager.FindProperty("m_Axes");

            if (!HasAxis(axes, StickX))
            {
                AddAxis(axes, StickX, 0, false);
            }

            if (!HasAxis(axes, StickY))
            {
                AddAxis(axes, StickY, 1, true);
            }

            manager.ApplyModifiedPropertiesWithoutUndo();
        }

        private static bool HasAxis(SerializedProperty axes, string axisName)
        {
            for (int i = 0; i < axes.arraySize; i++)
            {
                if (axes.GetArrayElementAtIndex(i).FindPropertyRelative("m_Name").stringValue == axisName)
                {
                    return true;
                }
            }

            return false;
        }

        private static void AddAxis(SerializedProperty axes, string axisName, int axisIndex, bool invert)
        {
            axes.arraySize++;
            SerializedProperty axis = axes.GetArrayElementAtIndex(axes.arraySize - 1);
            axis.FindPropertyRelative("m_Name").stringValue = axisName;
            axis.FindPropertyRelative("descriptiveName").stringValue = string.Empty;
            axis.FindPropertyRelative("descriptiveNegativeName").stringValue = string.Empty;
            axis.FindPropertyRelative("negativeButton").stringValue = string.Empty;
            axis.FindPropertyRelative("positiveButton").stringValue = string.Empty;
            axis.FindPropertyRelative("altNegativeButton").stringValue = string.Empty;
            axis.FindPropertyRelative("altPositiveButton").stringValue = string.Empty;
            axis.FindPropertyRelative("gravity").floatValue = 0f;
            axis.FindPropertyRelative("dead").floatValue = 0.05f;
            axis.FindPropertyRelative("sensitivity").floatValue = 1f;
            axis.FindPropertyRelative("snap").boolValue = false;
            axis.FindPropertyRelative("invert").boolValue = invert;
            axis.FindPropertyRelative("type").intValue = JoystickAxisType;
            axis.FindPropertyRelative("axis").intValue = axisIndex;
            axis.FindPropertyRelative("joyNum").intValue = 0;
        }
    }
}
