// AutoSave.cs - Editor-only helper (not included in game builds).
//
// Unity does not auto-save scenes by itself. This script:
//   1. Saves all open, already-named scenes and assets every few minutes.
//   2. Saves them right before you press Play.
// Scenes that were never saved (no file name yet) are skipped, so no pop-up appears.
// Toggle it from the menu: Tools > Auto Save > Enabled.

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace IndianCityBuilder.EditorTools
{
    // Editor tool state must survive entering Play mode, so opt out of
    // Unity 6.7's automatic static-field cleanup.
    [InitializeOnLoad]
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class AutoSave
    {
        private const string EnabledKey = "IndianCityBuilder.AutoSave.Enabled";
        private const string MenuPath = "Tools/Auto Save/Enabled";
        private const double IntervalSeconds = 5 * 60; // every 5 minutes

        private static double _nextSaveTime;

        static AutoSave()
        {
            _nextSaveTime = EditorApplication.timeSinceStartup + IntervalSeconds;
            EditorApplication.update += OnEditorUpdate;
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        }

        private static bool IsEnabled
        {
            get => EditorPrefs.GetBool(EnabledKey, true);
            set => EditorPrefs.SetBool(EnabledKey, value);
        }

        [MenuItem(MenuPath)]
        private static void ToggleEnabled()
        {
            IsEnabled = !IsEnabled;
            Debug.Log($"[AutoSave] {(IsEnabled ? "Enabled" : "Disabled")}");
        }

        [MenuItem(MenuPath, true)]
        private static bool ToggleEnabledValidate()
        {
            Menu.SetChecked(MenuPath, IsEnabled);
            return true;
        }

        private static void OnEditorUpdate()
        {
            if (EditorApplication.timeSinceStartup < _nextSaveTime)
                return;

            _nextSaveTime = EditorApplication.timeSinceStartup + IntervalSeconds;
            SaveNow("timer");
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange change)
        {
            if (change == PlayModeStateChange.ExitingEditMode)
                SaveNow("before Play");
        }

        private static void SaveNow(string reason)
        {
            if (!IsEnabled)
                return;
            if (EditorApplication.isPlaying || EditorApplication.isCompiling || EditorApplication.isUpdating)
                return;

            int savedScenes = 0;
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                if (scene.isDirty && !string.IsNullOrEmpty(scene.path))
                {
                    if (EditorSceneManager.SaveScene(scene))
                        savedScenes++;
                }
            }

            AssetDatabase.SaveAssets();

            if (savedScenes > 0)
                Debug.Log($"[AutoSave] Saved {savedScenes} scene(s) ({reason}).");
        }
    }
}
