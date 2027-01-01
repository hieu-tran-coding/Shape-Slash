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
        private static bool _sceneLoadedSubscribed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _sceneLoadedSubscribed = false;
        }

        // AfterSceneLoad + explicit active-scene init works for both Play-from-Gameplay and Domain-Reload-off sessions;
        // the sceneLoaded hook handles every later MainMenu -> Gameplay / Retry transition.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void InitializeIfNeeded()
        {
            if (!_sceneLoadedSubscribed)
            {
                SceneManager.sceneLoaded -= OnSceneLoaded;
                SceneManager.sceneLoaded += OnSceneLoaded;
                _sceneLoadedSubscribed = true;
            }

            InitializeSceneIfNeeded(SceneManager.GetActiveScene());
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            InitializeSceneIfNeeded(scene);
        }

        private static void InitializeSceneIfNeeded(Scene scene)
        {
            if (scene.name != "Gameplay") return;
            if (Object.FindAnyObjectByType<SlingshotController>() != null) return;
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

            SaveData save = SaveSystem.Data;
            camFollow.EnableScreenShake = save.enableScreenShake;

            if (Object.FindAnyObjectByType<InfiniteGridBackground>() == null)
            {
                GameObject gridObj = new GameObject("InfiniteGridBackground");
                InfiniteGridBackground grid = gridObj.AddComponent<InfiniteGridBackground>();
                grid.SetCamera(cam.transform);
            }

            CharacterDefinition character = CharacterDefinition.FindById(save.selectedCharacterId);
            GameObject playerObj = CreatePlayer(character);
            camFollow.SetTarget(playerObj.transform);

            PlayerHealth health = playerObj.GetComponent<PlayerHealth>();
            ExpManager expManager = playerObj.GetComponent<ExpManager>();
            UpgradeManager upgradeManager = playerObj.GetComponent<UpgradeManager>();

            if (save.expBonusLevel > 0)
                expManager.AddExpGainMultiplier(save.expBonusLevel * 0.10f);
            if (save.extraRerollLevel > 0)
                upgradeManager.AddBonusRerolls(save.extraRerollLevel);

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

            // Pause menu is mounted by GameMenuBootstrap (PauseMenuController) for both Gameplay and Tutorial.
        }

        private static GameObject CreatePlayer(CharacterDefinition character)
        {
            GameObject player = new GameObject("PF_Player");
            player.transform.position = Vector3.zero;

            GameObject visual = new GameObject("Visual");
            visual.transform.SetParent(player.transform, false);
            SpriteRenderer sr = visual.AddComponent<SpriteRenderer>();
            float polyRot = character.shapeSides == 4 ? 45f : 0f;
            sr.sprite = character.shapeSides >= 3
                ? GeometricSpriteFactory.GetStyledPolygon(character.shapeSides, character.bodyColor, 512, polyRot)
                : GeometricSpriteFactory.GetStyledCircle(character.bodyColor, 512);
            sr.color = Color.white;
            sr.sortingOrder = 4;

            CombatVfxSpawner.AttachDropShadow(player.transform, character.shapeSides, polyRot, 0.08f);
            CombatVfxSpawner.AttachArcadeEyes(visual.transform, new Vector2(0.06f, 0.04f), 0.52f);

            CircleCollider2D col = player.AddComponent<CircleCollider2D>();
            col.radius = 0.45f;

            player.AddComponent<Rigidbody2D>();
            SlingshotController slingshot = player.AddComponent<SlingshotController>();
            BladeSlashWeapon weapon = player.AddComponent<BladeSlashWeapon>();
            PlayerHealth health = player.AddComponent<PlayerHealth>();
            player.AddComponent<ExpManager>();
            player.AddComponent<UpgradeManager>();

            ApplyCharacterStats(character, slingshot, weapon, health);
            return player;
        }

        public static void ApplyCharacterStats(CharacterDefinition c, SlingshotController slingshot, BladeSlashWeapon weapon, PlayerHealth health)
        {
            if (slingshot != null && slingshot.RuntimeConfig != null)
            {
                slingshot.RuntimeConfig.minDashDistance = c.minDashDistance;
                slingshot.RuntimeConfig.maxDashDistance = c.maxDashDistance;
                slingshot.RuntimeConfig.dashDuration = c.dashDuration;
                slingshot.SetTrailColor(c.bodyColor);
            }
            if (weapon != null && weapon.RuntimeConfig != null)
            {
                weapon.RuntimeConfig.damage = c.damage;
                weapon.RuntimeConfig.swingRange = c.swingRange;
                weapon.RuntimeConfig.swingAngle = c.swingAngle;
                weapon.RuntimeConfig.knockbackForce = c.knockbackForce;
                weapon.SetSlashColor(c.slashColor);
            }
            if (health != null)
            {
                health.SetMaxHp(c.maxHp);
            }
        }
    }
}
