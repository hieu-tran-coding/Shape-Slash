using UnityEngine;
using UnityEngine.SceneManagement;
using ShapeNSlash.UI;

namespace ShapeNSlash.Core
{
    /// <summary>
    /// Auto-bootstraps the MainMenu.unity scene with the clean white grid background and MainMenuUI.
    /// </summary>
    public static class MainMenuBootstrap
    {
        private static bool _subscribed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void RegisterSceneHook()
        {
            if (_subscribed) return;
            _subscribed = true;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != "MainMenu") return;
            if (Object.FindAnyObjectByType<MainMenuUI>() != null) return;
            BuildMainMenu();
        }

        private static void BuildMainMenu()
        {

            Camera cam = Camera.main;
            if (cam == null)
            {
                GameObject camObj = new GameObject("Main Camera");
                camObj.tag = "MainCamera";
                cam = camObj.AddComponent<Camera>();
                camObj.AddComponent<AudioListener>();
            }
            cam.orthographic = true;
            cam.orthographicSize = 7.5f;
            cam.backgroundColor = Color.white;
            cam.transform.position = new Vector3(0f, 0f, -10f);

            if (Object.FindAnyObjectByType<InfiniteGridBackground>() == null)
            {
                GameObject gridObj = new GameObject("InfiniteGridBackground");
                gridObj.AddComponent<InfiniteGridBackground>().SetCamera(cam.transform);
            }

            GameObject menuObj = new GameObject("MainMenu_Canvas");
            menuObj.AddComponent<MainMenuUI>();
        }
    }
}
