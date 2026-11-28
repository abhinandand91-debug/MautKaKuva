using MautKaKuva.Flow;
using UnityEditor;
using UnityEngine;

namespace MautKaKuva.EditorTools
{
    [CustomEditor(typeof(GameBootstrap))]
    public sealed class GameBootstrapEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            EditorGUILayout.Space();

            if (GUILayout.Button("Auto Assign Scene References"))
            {
                ReferenceWiring.WireBootstrap((GameBootstrap)target);
            }
        }
    }
}
