#if UNITY_EDITOR
using Simulation;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(GameplaySimulator))]
public class GameplaySimulatorEditor : global::UnityEditor.Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        EditorGUILayout.Space();
        GameplaySimulator script = (GameplaySimulator)target;
        if (GUILayout.Button("Initialize Simulation!"))
            script.InitializeSimulation();
    }
}
#endif