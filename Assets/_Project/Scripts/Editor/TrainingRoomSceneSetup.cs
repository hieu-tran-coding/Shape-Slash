#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using ShapeNSlash.Core;

namespace ShapeNSlash.Editor
{
    public static class TrainingRoomSceneSetup
    {
        [MenuItem("Tools/Shape'n'Slash/Populate Training Room Scene")]
        public static void PopulateCurrentScene()
        {
            Scene active = SceneManager.GetActiveScene();
            if (active.name != "Tutorial")
            {
                if (!EditorUtility.DisplayDialog(
                    "Setup Training Room",
                    $"Current scene is '{active.name}'. Populate Training Room objects here anyway?",
                    "Populate",
                    "Cancel"))
                {
                    return;
                }
            }

            TrainingRoomBootstrap.BuildTrainingRoom();
            EditorSceneManager.MarkSceneDirty(active);
            Debug.Log("[Shape'n'Slash] Training Room objects populated. Save the scene (Ctrl+S).");
        }
    }
}
#endif
