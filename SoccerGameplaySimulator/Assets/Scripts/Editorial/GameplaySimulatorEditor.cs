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
        GameplaySimulator script = (GameplaySimulator)target;
        EditorGUILayout.Space();
        
        EditorGUILayout.LabelField("Payback controls", EditorStyles.boldLabel);
        if (GUILayout.Button("Play"))
            script.PlaySimulation();
        if (GUILayout.Button("Resume"))
            script.ResumeSimulation();
        if (GUILayout.Button("Pause"))
            script.PauseSimulation();
        if (GUILayout.Button("Stop"))
            script.StopSimulation();
        if (GUILayout.Button("Rewind"))
            script.RewindSimulation();
        EditorGUILayout.Space();
        
        EditorGUILayout.LabelField("Skip forward", EditorStyles.boldLabel);
        if (GUILayout.Button("Skip 30s ahead"))
            script.Skip30SecondsForward();
        if (GUILayout.Button("Skip 10s ahead"))
            script.Skip10SecondsForward();
        if (GUILayout.Button("Skip 5s ahead"))
            script.Skip5SecondsForward();
        EditorGUILayout.Space();
        
        EditorGUILayout.LabelField("Skip backward", EditorStyles.boldLabel);
        if (GUILayout.Button("Skip 30s back"))
            script.Skip30SecondsBackward();
        if (GUILayout.Button("Skip 10s back"))
            script.Skip10SecondsBackward();
        if (GUILayout.Button("Skip 5s back"))
            script.Skip5SecondsBackward();
        EditorGUILayout.Space();
        
        EditorGUILayout.LabelField("Adjust playback", EditorStyles.boldLabel);
        if (GUILayout.Button("2x Speed"))
            script.DoubleSimulationSpeed();
        if (GUILayout.Button("1.5x Speed"))
            script.OneAndAHalfSimulationSpeed();
        if (GUILayout.Button("0.5x Speed"))
            script.HalfSimulationSpeed();
    }
}
#endif