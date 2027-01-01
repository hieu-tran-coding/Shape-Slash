using System.Collections;
using UnityEngine;

namespace ShapeNSlash.Core
{
    /// <summary>
    /// Lightweight procedural arcade VFX spawner: 4-point yellow/orange hit sparks,
    /// flying polygon death shards, and hard offset drop shadow helper.
    /// </summary>
    public class CombatVfxSpawner : MonoBehaviour
    {
        private static CombatVfxSpawner _instance;

        private static readonly Color SparkYellow = new Color(1f, 0.78f, 0.08f, 1f);
        private static readonly Color SparkOrange = new Color(1f, 0.48f, 0.10f, 1f);
        private static readonly Color ShadowColor = new Color(0.043f, 0.075f, 0.157f, 0.18f);

        private static CombatVfxSpawner Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject go = new GameObject("[CombatVfxSpawner]");
                    DontDestroyOnLoad(go);
                    _instance = go.AddComponent<CombatVfxSpawner>();
                }
                return _instance;
            }
        }

        public static void SpawnHitSparks(Vector2 position, Vector2 direction, int count = 5)
        {
            Sprite sparkSprite = GeometricSpriteFactory.GetSpark4Point(128);
            Vector2 baseDir = direction.sqrMagnitude > 0.001f ? direction.normalized : Vector2.right;

            for (int i = 0; i < count; i++)
            {
                GameObject s = new GameObject("VFX_Spark");
                s.transform.position = new Vector3(position.x, position.y, -0.05f);
                s.transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 90f));

                SpriteRenderer sr = s.AddComponent<SpriteRenderer>();
                sr.sprite = sparkSprite;
                sr.color = i % 2 == 0 ? SparkYellow : SparkOrange;
                sr.sortingOrder = 18;

                float spread = Random.Range(-58f, 58f) * Mathf.Deg2Rad;
                Vector2 vel = Rotate(baseDir, spread) * Random.Range(4.5f, 8.5f);
                float startScale = Random.Range(0.28f, 0.48f);
                Instance.StartCoroutine(FadeBurstRoutine(s, sr, vel, startScale, Random.Range(0.16f, 0.24f), Random.Range(-220f, 220f)));
            }
        }

        public static void SpawnDeathShards(Vector2 position, Color color, int sides, int count = 5)
        {
            Sprite shardSprite = sides >= 3
                ? GeometricSpriteFactory.GetStyledPolygon(sides, color, 128, 0f)
                : GeometricSpriteFactory.GetStyledCircle(color, 128);

            for (int i = 0; i < count; i++)
            {
                GameObject shard = new GameObject("VFX_Shard");
                shard.transform.position = new Vector3(position.x, position.y, 0f);
                shard.transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));

                SpriteRenderer sr = shard.AddComponent<SpriteRenderer>();
                sr.sprite = shardSprite;
                sr.sortingOrder = 8;

                float angle = (i / (float)count) * Mathf.PI * 2f + Random.Range(-0.35f, 0.35f);
                Vector2 vel = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * Random.Range(3.2f, 6.8f);
                float startScale = Random.Range(0.20f, 0.34f);
                Instance.StartCoroutine(FadeBurstRoutine(shard, sr, vel, startScale, Random.Range(0.28f, 0.42f), Random.Range(-420f, 420f)));
            }
        }

        /// <summary>
        /// Attaches a subtle hard offset drop shadow behind a shape (stays crisp on the white grid).
        /// </summary>
        public static SpriteRenderer AttachDropShadow(Transform parent, int shapeSides, float rotationDegrees = 0f, float offsetScale = 0.09f)
        {
            Transform existing = parent.Find("DropShadow");
            if (existing != null) Object.Destroy(existing.gameObject);

            GameObject shadow = new GameObject("DropShadow");
            shadow.transform.SetParent(parent, false);
            shadow.transform.localPosition = new Vector3(offsetScale, -offsetScale * 1.1f, 0.05f);
            shadow.transform.localScale = Vector3.one * 1.02f;

            SpriteRenderer sr = shadow.AddComponent<SpriteRenderer>();
            sr.sprite = shapeSides >= 3
                ? GeometricSpriteFactory.GetPolygon(shapeSides, 256, rotationDegrees)
                : GeometricSpriteFactory.GetCircle(256);
            sr.color = ShadowColor;
            sr.sortingOrder = 0;
            return sr;
        }

        /// <summary>
        /// Attaches fierce arcade eyes (used ONLY on the Player and Decagon Boss per design spec).
        /// </summary>
        public static SpriteRenderer AttachArcadeEyes(Transform parent, Vector2 localOffset, float scale = 0.56f)
        {
            Transform existing = parent.Find("ArcadeEyes");
            if (existing != null) Object.Destroy(existing.gameObject);

            GameObject eyes = new GameObject("ArcadeEyes");
            eyes.transform.SetParent(parent, false);
            eyes.transform.localPosition = new Vector3(localOffset.x, localOffset.y, -0.08f);
            eyes.transform.localScale = new Vector3(scale, scale, 1f);

            SpriteRenderer sr = eyes.AddComponent<SpriteRenderer>();
            sr.sprite = GeometricSpriteFactory.GetArcadeEyes(256, 140);
            sr.sortingOrder = 7;
            return sr;
        }

        private static IEnumerator FadeBurstRoutine(GameObject obj, SpriteRenderer sr, Vector2 velocity, float startScale, float duration, float spinSpeed)
        {
            float elapsed = 0f;
            Color baseColor = sr.color;
            while (elapsed < duration && obj != null)
            {
                float dt = Time.deltaTime;
                elapsed += dt;
                float t = Mathf.Clamp01(elapsed / duration);

                obj.transform.position += (Vector3)(velocity * dt);
                velocity *= Mathf.Pow(0.08f, dt); // snappy deceleration
                obj.transform.Rotate(0f, 0f, spinSpeed * dt);
                obj.transform.localScale = Vector3.one * Mathf.Lerp(startScale, startScale * 0.15f, t);

                sr.color = new Color(baseColor.r, baseColor.g, baseColor.b, 1f - t);
                yield return null;
            }

            if (obj != null) Destroy(obj);
        }

        private static Vector2 Rotate(Vector2 v, float rad)
        {
            float c = Mathf.Cos(rad);
            float s = Mathf.Sin(rad);
            return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c);
        }
    }
}
