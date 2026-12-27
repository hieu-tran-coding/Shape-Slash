using UnityEngine;
using UnityEngine.SceneManagement;
using ShapeNSlash.Enemies;
using ShapeNSlash.Player;
using ShapeNSlash.Progression;
using ShapeNSlash.UI;

namespace ShapeNSlash.Core
{
    /// <summary>
    /// Bootstraps the full 10-minute Gameplay.unity run scene with player, infinite white grid,
    /// wave spawner, Boss encounter, HUD, level-up UI, and run-end UI.
    /// </summary>
    public static class GameplayBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void InitializeIfNeeded()
        {
            Scene active = SceneManager.GetActiveScene();
            if (active.name != "Gameplay") return;

            if (Object.FindAnyObjectByType<SlingshotController>() != null)
                return;

            BuildGameplayScene();
        }

        public static void BuildGameplayScene()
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

            CameraFollow2D camFollow = cam.GetComponent<CameraFollow2D>();
            if (camFollow == null)
                camFollow = cam.gameObject.AddComponent<CameraFollow2D>();

            if (Object.FindAnyObjectByType<InfiniteGridBackground>() == null)
            {
                GameObject gridObj = new GameObject("InfiniteGridBackground");
                InfiniteGridBackground grid = gridObj.AddComponent<InfiniteGridBackground>();
                grid.SetCamera(cam.transform);
            }

            GameObject playerObj = CreatePlayer();
            camFollow.SetTarget(playerObj.transform);

            PlayerHealth health = playerObj.GetComponent<PlayerHealth>();
            ExpManager expManager = playerObj.GetComponent<ExpManager>();
            UpgradeManager upgradeManager = playerObj.GetComponent<UpgradeManager>();

            WaveSpawner spawner = Object.FindAnyObjectByType<WaveSpawner>();
            if (spawner == null)
            {
                GameObject spawnerObj = new GameObject("WaveSpawner");
                spawner = spawnerObj.AddComponent<WaveSpawner>();
            }
            spawner.Bind(playerObj.transform);

            if (Object.FindAnyObjectByType<HudController>() == null)
            {
                GameObject hudObj = new GameObject("HUD_Canvas");
                HudController hud = hudObj.AddComponent<HudController>();
                hud.Bind(health, expManager);
            }

            if (Object.FindAnyObjectByType<LevelUpUI>() == null)
            {
                GameObject lvlObj = new GameObject("LevelUp_Canvas");
                LevelUpUI lvlUi = lvlObj.AddComponent<LevelUpUI>();
                lvlUi.Bind(upgradeManager);
            }

            if (Object.FindAnyObjectByType<RunEndUI>() == null)
            {
                GameObject endObj = new GameObject("RunEnd_Canvas");
                RunEndUI endUi = endObj.AddComponent<RunEndUI>();
                endUi.Bind(health, expManager, spawner);
            }
        }

        private static GameObject CreatePlayer()
        {
            GameObject player = new GameObject("PF_Player");
            player.transform.position = Vector3.zero;

            GameObject visual = new GameObject("Visual");
            visual.transform.SetParent(player.transform, false);
            SpriteRenderer sr = visual.AddComponent<SpriteRenderer>();
            sr.sprite = GeometricSpriteFactory.GetCircle(512);
            sr.color = new Color(0.08f, 0.58f, 0.95f, 1f);
            sr.sortingOrder = 4;

            CircleCollider2D col = player.AddComponent<CircleCollider2D>();
            col.radius = 0.45f;

            player.AddComponent<Rigidbody2D>();
            player.AddComponent<SlingshotController>();
            player.AddComponent<BladeSlashWeapon>();
            player.AddComponent<PlayerHealth>();
            player.AddComponent<ExpManager>();
            player.AddComponent<UpgradeManager>();

            return player;
        }
    }
}
