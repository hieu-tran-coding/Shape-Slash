using UnityEngine;
using UnityEngine.SceneManagement;
using ShapeNSlash.Player;
using ShapeNSlash.Enemies;
using ShapeNSlash.Progression;
using ShapeNSlash.UI;

namespace ShapeNSlash.Core
{
    /// <summary>
    /// Ensures the Training Room (Tutorial.unity) has a CameraFollow2D, InfiniteGrid, Player, and Target Dummies
    /// when entering Play Mode, unless already manually placed in the scene.
    /// </summary>
    public static class TrainingRoomBootstrap
    {
        private static bool _sceneLoadedSubscribed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _sceneLoadedSubscribed = false;
        }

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
            if (scene.name != "Tutorial") return;

            if (Object.FindAnyObjectByType<SlingshotController>() != null)
                return;

            BuildTrainingRoom();
        }

        public static void BuildTrainingRoom()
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
            cam.orthographicSize = 7f;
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

            if (Object.FindAnyObjectByType<EnemyDummy>() == null)
            {
                SpawnDummy("PF_Dummy_Triangle", new Vector2(4.5f, 2.5f), 3, 3, new Color(1.00f, 0.478f, 0.102f, 1f)); // Orange
                SpawnDummy("PF_Dummy_Square", new Vector2(-4.5f, 2.5f), 4, 4, new Color(0.961f, 0.259f, 0.329f, 1f)); // Coral
                SpawnDummy("PF_Dummy_Pentagon", new Vector2(0f, 5.5f), 5, 5, new Color(0.608f, 0.318f, 1.00f, 1f));  // Purple
                SpawnDummy("PF_Dummy_Hexagon", new Vector2(0f, -4.5f), 6, 6, new Color(0.031f, 0.616f, 0.722f, 1f)); // AquaDeep
            }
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

            GameplayBootstrap.ApplyCharacterStats(character, slingshot, weapon, health);
            return player;
        }

        private static void SpawnDummy(string name, Vector2 pos, int hp, int sides, Color color)
        {
            GameObject dummyObj = new GameObject(name);
            dummyObj.transform.position = pos;

            CircleCollider2D col = dummyObj.AddComponent<CircleCollider2D>();
            col.radius = 0.55f;

            dummyObj.AddComponent<Rigidbody2D>();
            dummyObj.AddComponent<SpriteRenderer>();
            EnemyDummy dummy = dummyObj.AddComponent<EnemyDummy>();
            dummy.Configure(hp, sides, color);
        }
    }
}
