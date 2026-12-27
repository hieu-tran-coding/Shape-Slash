using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using ShapeNSlash.Core;

namespace ShapeNSlash.UI
{
    /// <summary>
    /// Runtime UI bootstrap: initializes once, subscribes SceneManager.sceneLoaded safely (even with Domain Reload off),
    /// guarantees a single InputSystem-driven EventSystem, and mounts MainMenu (MainMenu) or the shared PauseMenu (Tutorial + Gameplay) UI for the active scene.
    /// </summary>
    public static class GameMenuBootstrap
    {
        private static bool _sceneLoadedSubscribed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _sceneLoadedSubscribed = false;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Initialize()
        {
            GameSettings.ApplyAll();

            if (!_sceneLoadedSubscribed)
            {
                SceneManager.sceneLoaded -= OnSceneLoaded;
                SceneManager.sceneLoaded += OnSceneLoaded;
                _sceneLoadedSubscribed = true;
            }

            SetupForScene(SceneManager.GetActiveScene());
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            SetupForScene(scene);
        }

        private static void SetupForScene(Scene scene)
        {
            // Never carry a paused timeScale across scene loads
            HitstopHelper.IsGamePaused = false;
            HitstopHelper.Cancel();
            Time.timeScale = 1f;

            GameSettings.ApplySceneSettings();

            if (scene.name == "MainMenu")
            {
                EnsureEventSystem();

                Camera cam = Camera.main;
                if (cam != null)
                    cam.backgroundColor = MenuTheme.NavyBg;

                if (Object.FindAnyObjectByType<MainMenuController>() == null)
                {
                    Canvas canvas = CreateUiCanvas("[MainMenuUI]", 10);
                    MainMenuController controller = canvas.gameObject.AddComponent<MainMenuController>();
                    controller.BuildUI(canvas.transform);
                }
            }
            else if (scene.name == "Tutorial" || scene.name == "Gameplay")
            {
                // One shared pause menu for both Training Room and full runs (found lazily: Level-Up / Run-End / Slingshot)
                EnsureEventSystem();

                if (Object.FindAnyObjectByType<PauseMenuController>() == null)
                {
                    Canvas canvas = CreateUiCanvas("[PauseMenuUI]", 100);
                    PauseMenuController controller = canvas.gameObject.AddComponent<PauseMenuController>();
                    controller.BuildUI(canvas.transform);
                }
            }
        }

        private static Canvas CreateUiCanvas(string name, int sortingOrder)
        {
            GameObject go = new GameObject(name);
            Canvas canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;
            canvas.pixelPerfect = false;

            UnityEngine.UI.CanvasScaler scaler = go.AddComponent<UnityEngine.UI.CanvasScaler>();
            MenuTheme.ConfigureCanvasScaler(scaler);

            go.AddComponent<UnityEngine.UI.GraphicRaycaster>();
            return canvas;
        }

        private static void EnsureEventSystem()
        {
            EventSystem[] existing = Object.FindObjectsByType<EventSystem>();
            EventSystem activeEs = null;

            for (int i = 0; i < existing.Length; i++)
            {
                if (existing[i] == null) continue;
                if (activeEs == null)
                {
                    activeEs = existing[i];
                }
                else
                {
                    // Remove only duplicate EventSystem and input modules so unrelated GameObjects are never deleted
                    BaseInputModule[] extraModules = existing[i].GetComponents<BaseInputModule>();
                    for (int m = 0; m < extraModules.Length; m++)
                        Object.Destroy(extraModules[m]);
                    Object.Destroy(existing[i]);
                }
            }

            if (activeEs == null)
            {
                GameObject esObj = new GameObject("[EventSystem]");
                activeEs = esObj.AddComponent<EventSystem>();
            }

            // Remove legacy StandaloneInputModule if present (activeInputHandler == 1 uses InputSystem only)
            StandaloneInputModule legacyModule = activeEs.GetComponent<StandaloneInputModule>();
            if (legacyModule != null)
                Object.Destroy(legacyModule);

            InputSystemUIInputModule uiModule = activeEs.GetComponent<InputSystemUIInputModule>();
            if (uiModule == null)
                uiModule = activeEs.gameObject.AddComponent<InputSystemUIInputModule>();

            if (uiModule.actionsAsset == null)
                uiModule.AssignDefaultActions();
        }
    }
}
