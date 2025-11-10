using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(TimerManager))]
public class TimerManagerEditor : Editor
{
    private string filterID = "";

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        TimerManager manager = (TimerManager)target;

        // Button to create a new TimerDefinition asset
        if (GUILayout.Button("Create New TimerDefinition"))
        {
            string folderPath = "Assets/TimerManager/Resources";
            if (!System.IO.Directory.Exists(folderPath))
            {
                System.IO.Directory.CreateDirectory(folderPath);
            }

            string assetPath = AssetDatabase.GenerateUniqueAssetPath(folderPath + "/NewTimerDefinition.asset");
            var newDef = ScriptableObject.CreateInstance<TimerDefinition>();
            AssetDatabase.CreateAsset(newDef, assetPath);
            AssetDatabase.SaveAssets();
            EditorUtility.FocusProjectWindow();
            Selection.activeObject = newDef;
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Timer Definitions", EditorStyles.boldLabel);

        var timerDefs = Resources.LoadAll<TimerDefinition>("TimerManager");
        foreach (var def in timerDefs)
        {
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField("ID", def.ID);
            EditorGUILayout.LabelField("Duration", def.Duration.ToString("F2") + "s");
            EditorGUILayout.LabelField("Looping", def.IsLooping ? "Yes" : "No");

            SerializedObject defSO = new SerializedObject(def);
            SerializedProperty eventProp = defSO.FindProperty("OnTimerComplete");
            EditorGUILayout.PropertyField(eventProp);
            defSO.ApplyModifiedProperties();

            EditorGUILayout.EndVertical();
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Active Timers", EditorStyles.boldLabel);

        if (Application.isPlaying)
        {
            filterID = EditorGUILayout.TextField("Filter by ID", filterID);

            foreach (var kvp in manager.GetAllTimers())
            {
                var timer = kvp.Value;

                if (!string.IsNullOrEmpty(filterID) && !timer.ID.Contains(filterID))
                    continue;

                EditorGUILayout.BeginVertical("box");
                EditorGUILayout.LabelField("ID", timer.ID);
                EditorGUILayout.LabelField("Duration", timer.Duration.ToString("F2") + "s");
                EditorGUILayout.LabelField("Elapsed", timer.Elapsed.ToString("F2") + "s");
                EditorGUILayout.LabelField("Looping", timer.IsLooping ? "Yes" : "No");
                EditorGUILayout.LabelField("Running", timer.IsRunning ? "Yes" : "No");

                float progress = timer.Elapsed / timer.Duration;
                EditorGUI.ProgressBar(EditorGUILayout.GetControlRect(), progress, "Progress");

                if (GUILayout.Button("Stop Timer"))
                    manager.StopTimer(timer.ID);

                if (GUILayout.Button("Reset Timer"))
                    timer.Stop();

                EditorGUILayout.EndVertical();
            }
        }
        else
        {
            EditorGUILayout.HelpBox("Timers will be visible during Play Mode.", MessageType.Info);
        }
    }
}