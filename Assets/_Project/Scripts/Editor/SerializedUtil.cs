using UnityEditor;
using UnityEngine;

namespace MautKaKuva.EditorTools
{
    public static class SerializedUtil
    {
        public static SerializedObject Open(Object target)
        {
            return new SerializedObject(target);
        }

        public static void SetFloat(SerializedObject so, string field, float value)
        {
            so.FindProperty(field).floatValue = value;
        }

        public static void SetInt(SerializedObject so, string field, int value)
        {
            so.FindProperty(field).intValue = value;
        }

        public static void SetBool(SerializedObject so, string field, bool value)
        {
            so.FindProperty(field).boolValue = value;
        }

        public static void SetString(SerializedObject so, string field, string value)
        {
            so.FindProperty(field).stringValue = value;
        }

        public static void SetEnum(SerializedObject so, string field, int value)
        {
            so.FindProperty(field).enumValueIndex = value;
        }

        public static void SetColor(SerializedObject so, string field, Color value)
        {
            so.FindProperty(field).colorValue = value;
        }

        public static void SetVector3(SerializedObject so, string field, Vector3 value)
        {
            so.FindProperty(field).vector3Value = value;
        }

        public static void SetReference(SerializedObject so, string field, Object value)
        {
            so.FindProperty(field).objectReferenceValue = value;
        }

        public static void SetReferences(SerializedObject so, string field, Object[] values)
        {
            SerializedProperty array = so.FindProperty(field);
            array.arraySize = values.Length;

            for (int i = 0; i < values.Length; i++)
            {
                array.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            }
        }

        public static void Apply(SerializedObject so)
        {
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
