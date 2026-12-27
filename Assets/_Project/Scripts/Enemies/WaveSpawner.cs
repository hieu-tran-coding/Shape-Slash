using System;
using System.Collections.Generic;
using UnityEngine;

namespace ShapeNSlash.Enemies
{
    /// <summary>
    /// Escalating wave director spawning all 6 GDD geometric enemy types from all 4 off-screen sides,
    /// culminating in the Giant Decagon Boss at the end of the run timer.
    /// </summary>
    public class WaveSpawner : MonoBehaviour
    {
        [Header("Run Pacing")]
        [SerializeField] private float runDurationSeconds = 600f; // 10 minutes (MVP locked decision)
        [SerializeField] private bool useFastDebugTimer = false;
        [SerializeField] private float debugRunDurationSeconds = 60f;
        [SerializeField] private int bossHp = 60;

        [Header("Enemy Roster (auto-populated if empty)")]
        [SerializeField] private List<EnemyDefinition> enemyRoster = new List<EnemyDefinition>();

        [Header("References")]
        [SerializeField] private Transform playerTransform;

        public event Action<PolygonBoss> OnBossSpawned;

        public float ElapsedTime { get; private set; }
        public float TargetDuration => useFastDebugTimer ? debugRunDurationSeconds : runDurationSeconds;
        public bool BossSpawned { get; private set; }

        private float _spawnTimer;
        private Camera _mainCam;

        public void Bind(Transform player)
        {
            playerTransform = player;
        }

        private void Awake()
        {
            _mainCam = Camera.main;
            if (enemyRoster == null || enemyRoster.Count == 0)
                enemyRoster = EnemyDefinition.CreateDefaultRoster();
        }

        private void Start()
        {
            if (playerTransform == null)
            {
                ShapeNSlash.Player.SlingshotController player = FindAnyObjectByType<ShapeNSlash.Player.SlingshotController>();
                if (player != null) playerTransform = player.transform;
            }
            _spawnTimer = 0.6f;
        }

        private void Update()
        {
            if (Time.timeScale <= 0f || playerTransform == null) return;

            ElapsedTime += Time.deltaTime;

            if (!BossSpawned && ElapsedTime >= TargetDuration)
            {
                SpawnBossNow();
                return;
            }

            if (BossSpawned) return;

            _spawnTimer -= Time.deltaTime;
            if (_spawnTimer <= 0f)
            {
                float progress = Mathf.Clamp01(ElapsedTime / Mathf.Max(1f, TargetDuration));
                SpawnWaveBatch(progress);
                // Tighten spawn interval as run progresses (2.6s -> 1.05s)
                _spawnTimer = Mathf.Lerp(2.6f, 1.05f, progress);
            }
        }

        [ContextMenu("Spawn Boss Now")]
        public void SpawnBossNow()
        {
            if (BossSpawned || playerTransform == null) return;
            BossSpawned = true;

            Vector2 spawnPos = GetOffscreenSpawnPoint(2.5f);
            EnemyDefinition circleDef = FindByBehavior(EnemyBehaviorType.FastSwarm);
            EnemyDefinition triDef = FindByBehavior(EnemyBehaviorType.RangedShooter);
            PolygonBoss boss = PolygonBoss.Spawn(spawnPos, playerTransform, circleDef, triDef, bossHp);
            OnBossSpawned?.Invoke(boss);
        }

        private void SpawnWaveBatch(float progress)
        {
            int tier = 1;
            if (progress >= 0.75f) tier = 5;      // Hexagon (6 HP)
            else if (progress >= 0.55f) tier = 4; // Pentagon (5 HP)
            else if (progress >= 0.35f) tier = 3; // Square (4 HP)
            else if (progress >= 0.15f) tier = 2; // Triangle (3 HP)

            int pick = UnityEngine.Random.Range(0, tier + 1);
            EnemyDefinition def = enemyRoster[Mathf.Clamp(pick, 0, enemyRoster.Count - 1)];

            Vector2 basePos = GetOffscreenSpawnPoint(1.8f);
            int groupCount = def.behaviorType switch
            {
                EnemyBehaviorType.FastSwarm => 4,  // GDD §4.5: group of 4
                EnemyBehaviorType.MediumPair => 2, // GDD §4.5: pair of 2
                EnemyBehaviorType.RangedShooter => progress > 0.5f ? 2 : 1,
                EnemyBehaviorType.Bruiser => progress > 0.65f ? 2 : 1,
                _ => 1
            };

            for (int i = 0; i < groupCount; i++)
            {
                Vector2 offset = groupCount > 1 ? UnityEngine.Random.insideUnitCircle * 1.1f : Vector2.zero;
                EnemyController.Spawn(def, basePos + offset, playerTransform);
            }
        }

        private Vector2 GetOffscreenSpawnPoint(float padding)
        {
            if (_mainCam == null) _mainCam = Camera.main;
            float halfH = _mainCam != null ? _mainCam.orthographicSize : 7f;
            float halfW = halfH * (_mainCam != null ? _mainCam.aspect : 1.77f);
            Vector2 center = playerTransform != null ? (Vector2)playerTransform.position : Vector2.zero;

            int side = UnityEngine.Random.Range(0, 4);
            return side switch
            {
                0 => new Vector2(center.x + UnityEngine.Random.Range(-halfW, halfW), center.y + halfH + padding), // Top
                1 => new Vector2(center.x + UnityEngine.Random.Range(-halfW, halfW), center.y - halfH - padding), // Bottom
                2 => new Vector2(center.x - halfW - padding, center.y + UnityEngine.Random.Range(-halfH, halfH)), // Left
                _ => new Vector2(center.x + halfW + padding, center.y + UnityEngine.Random.Range(-halfH, halfH))  // Right
            };
        }

        private EnemyDefinition FindByBehavior(EnemyBehaviorType behavior)
        {
            foreach (EnemyDefinition def in enemyRoster)
            {
                if (def != null && def.behaviorType == behavior)
                    return def;
            }
            return enemyRoster.Count > 0 ? enemyRoster[0] : null;
        }
    }
}
